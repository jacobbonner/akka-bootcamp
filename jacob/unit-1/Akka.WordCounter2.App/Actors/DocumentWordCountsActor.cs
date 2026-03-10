using System.Collections.Immutable;
using Akka.WordCounter2.App.Messages;
using Akka.WordCounter2.App.Messages.Events;
using Akka.WordCounter2.App.Messages.Queries;

namespace Akka.WordCounter2.App.Actors
{
    public sealed class DocumentWordCountsActor(AbsoluteUri documentId) : UntypedActor
    {
        private readonly ILoggingAdapter _log = Context.GetLogger();
        private readonly Dictionary<string, int> _wordCounts = new();
        private readonly HashSet<IActorRef> _subscribers = [];

        protected override void OnReceive(object message)
        {
            switch (message)
            {
                case IWithDocumentId withDocumentId when withDocumentId.DocumentId != documentId:
                    LogWrongDocument(withDocumentId);
                    break;
                case IWithDocumentId withDocumentId:
                    ProcessCorrectDocument(withDocumentId);
                    break;
                case ReceiveTimeout:
                    Context.Stop(Self);
                    break;
                default:
                    Unhandled(message);
                    break;
            }
        }

        protected override void PreStart()
        {
            SetReceiveTimeout(TimeSpan.FromMinutes(2));
        }

        private void ProcessCorrectDocument(IWithDocumentId withDocumentId)
        {
            switch (withDocumentId)
            {
                case WordsFound wordsFound:
                {
                    _log.Debug("Found {0} words in document {1}", wordsFound.Tokens.Count, documentId);
                    foreach (var token in wordsFound.Tokens)
                    {
                        if (!_wordCounts.TryAdd(token, 1))
                        {
                            _wordCounts[token]++;
                        }
                    }
                    break;
                }
                case EndOfDocumentReached:
                {
                    var result = new CountsTabulatedForDocument(documentId, _wordCounts.ToImmutableDictionary());
                    foreach (var subscriber in _subscribers)
                    {
                        subscriber.Tell(result);
                    }
                    _subscribers.Clear();
                    Become(Complete);
                    break;
                }
                case FetchCounts:
                {
                    _subscribers.Add(Sender);
                    break;
                }
            }
        }

        private void Complete(object message)
        {
            switch (message)
            {
                case FetchCounts:
                    Sender.Tell(new CountsTabulatedForDocument(documentId, _wordCounts.ToImmutableDictionary()));
                    break;
                case IWithDocumentId withDocumentId when withDocumentId.DocumentId != documentId:
                    LogWrongDocument(withDocumentId);
                    break;
                case IWithDocumentId withDocumentId:
                    _log.Warning("Received message for document {0} but I have already completed processing", withDocumentId.DocumentId);
                    break;
                case ReceiveTimeout:
                    Context.Stop(Self);
                    break;
                default:
                    Unhandled(message);
                    break;
            }
        }

        private void LogWrongDocument(IWithDocumentId wrongDocument)
        {
            _log.Warning("Received message for document {0} but I am responsible for document {1}", wrongDocument.DocumentId, documentId);
        }
    }
}
