using Akka.Actor;

namespace Akka.WordCounter.Messages
{
    internal static class CounterQueries
    {
        internal sealed record FetchCounts(IActorRef Subscriber);
    }
}