using Akka.Hosting;
using System.Collections.Immutable;
using Akka.WordCounter2.App.Extensions;
using Akka.WordCounter2.App.Messages.Commands;
using Akka.WordCounter2.App.Messages.Events;
using Akka.WordCounter2.App.Messages.Queries;

namespace Akka.WordCounter2.App.Actors
{
    public sealed class WordCountJobActor(
        IRequiredActor<ParsingActor> parsingActor,
        IRequiredActor<WordCountsManagementActor> managementActor) : UntypedActor, IWithStash, IWithTimers
    {
        private readonly ILoggingAdapter _log = Context.GetLogger();
        private readonly HashSet<IActorRef> _subscribers = [];
        private readonly Dictionary<AbsoluteUri, ProcessingStatus> _statusByDocument = new();
        private readonly Dictionary<AbsoluteUri, IImmutableDictionary<string, int>> _wordCountsByDocument = new();

        protected override void OnReceive(object message)
        {
            switch (message)
            {
                case ScanDocuments scan:
                {
                    _log.Info("Received scan request for {0} documents", scan.DocumentIds.Count);
                    foreach (var documentId in scan.DocumentIds)
                    {
                        _statusByDocument[documentId] = ProcessingStatus.Processing;
                        parsingActor.ActorRef.Tell(new ScanDocument(documentId));
                        managementActor.ActorRef.Tell(new FetchCounts(documentId));
                    }
                    Become(Running);
                    Timers.StartSingleTimer("job-timeout", JobTimeout.Instance, TimeSpan.FromSeconds(30));
                    Stash.UnstashAll(); // move all stashed messages to the front of the mailbox
                    break;
                }
                default:
                {
                    // buffer any other messages until the job starts
                    Stash.Stash();
                    break;
                }
            }
        }

        public IStash Stash { get; set; } = null!;

        public ITimerScheduler Timers { get; set; } = null!;

        private void Running(object message)
        {
            switch (message)
            {
                case WordsFound wordsFound:
                {
                    managementActor.ActorRef.Forward(wordsFound);
                    break;
                }
                case EndOfDocumentReached endOfDoc:
                {
                    managementActor.ActorRef.Forward(endOfDoc);
                    break;
                }
                case CountsTabulatedForDocument counts:
                {
                    _log.Info("Received word counts for {0}", counts.DocumentId);
                    _wordCountsByDocument[counts.DocumentId] = counts.WordFrequencies;
                    _statusByDocument[counts.DocumentId] = ProcessingStatus.Completed;
                    HandlePotentialJobCompletion(false);
                    break;
                }
                case DocumentScanFailed failed:
                {
                    _log.Error("Document scan failed for {0}: {1}", failed.DocumentId, failed.Reason);
                    _statusByDocument[failed.DocumentId] = ProcessingStatus.FailedError;
                    HandlePotentialJobCompletion(false);
                    break;
                }
                case JobTimeout:
                {
                    _log.Error("Job timed out.");
                    foreach (var (document, status) in _statusByDocument)
                    {
                        if (status == ProcessingStatus.Processing)
                        {
                            _statusByDocument[document] = ProcessingStatus.FailedTimeout;
                        }
                    }
                    HandlePotentialJobCompletion(true);
                    break;
                }
                case SubscribeToAllCounts:
                {
                    _subscribers.Add(Context.Sender);
                    break;
                }
                default:
                {
                    Unhandled(message);
                    break;
                }
            }
        }


        private void HandlePotentialJobCompletion(bool force)
        {
            if (!JobCompleted() && !force)
            {
                return;
            }

            foreach (var (document, status) in _statusByDocument)
            {
                _log.Info("Document {0} - Status: {1} | Total Words: {2}", document, status,
                    _wordCountsByDocument[document].Values.Sum());
            }

            var finalCounts = new CountsTabulatedForDocuments(_statusByDocument.Keys.ToList(),
                _wordCountsByDocument.Values.ToList().Merge());

            foreach (var subscriber in _subscribers)
            {
                subscriber.Tell(finalCounts);
            }

            Context.Stop(Self);
        }

        private bool JobCompleted() => _statusByDocument.Values.All(status => status > ProcessingStatus.Processing);
    }
}
