using System.Collections.Immutable;
using Akka.Actor;
using Akka.Event;

namespace Akka.WordCounter.Actors
{
    internal sealed class CounterActor : UntypedActor
    {
        private readonly ILoggingAdapter _log = Context.GetLogger();
        private readonly Dictionary<string, int> _wordCounts = new();
        private readonly HashSet<IActorRef> _subscribers = [];
        private bool _doneCounting;

        protected override void OnReceive(object message)
        {
            switch (message)
            {
                case CountTokens countTokens:
                {
                    foreach (var token in countTokens.Tokens)
                    {
                        if (!_wordCounts.TryAdd(token, 1))
                        {
                            _wordCounts[token] += 1;
                        }
                    }

                    break;
                }
                case ExpectNoMoreTokens:
                {
                    _log.Info("Received ExpectNoMoreTokens: Finished counting [{0}] unique tokens.", _wordCounts.Count);
                    _doneCounting = true;

                    var wordCountTotals = _wordCounts.ToImmutableDictionary();
                    foreach (var subscriber in _subscribers)
                    {
                        subscriber.Tell(wordCountTotals);
                    }

                    _subscribers.Clear();

                    break;
                }
                case FetchCounts fetchCounts:
                {
                    if (_doneCounting)
                    {
                        _log.Info("Received FetchCounts: Sending [{0}] counts to [{1}].", _wordCounts.Count, fetchCounts.Subscriber);
                        fetchCounts.Subscriber.Tell(_wordCounts.ToImmutableDictionary());
                    }
                    else
                    {
                        _log.Info("Received FetchCounts: Storing [{0}] for later.", fetchCounts.Subscriber);
                        _subscribers.Add(fetchCounts.Subscriber);
                    }

                    break;
                }
                default:
                {
                    Unhandled(message);
                    break;
                }
            }
        }
    }
}
