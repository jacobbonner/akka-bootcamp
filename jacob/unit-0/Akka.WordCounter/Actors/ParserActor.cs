using Akka.Actor;
using Akka.Event;
using static Akka.WordCounter.Messages.DocumentCommands;

namespace Akka.WordCounter.Actors
{
    internal sealed class ParserActor(IActorRef counterActor) : UntypedActor
    {
        /// <summary>
        /// The quantity of tokens to send to the CounterActor in each batch.
        /// </summary>
        private const int TokenBatchSize = 10;

        private readonly ILoggingAdapter _log = Context.GetLogger();

        protected override void OnReceive(object message)
        {
            switch (message)
            {
                case ProcessDocument processDocument:
                {
                    _log.Info("Received ProcessDocument: Counting tokens with batch size [{0}]", TokenBatchSize);
                    foreach (var tokenBatch in processDocument.RawText.Split(" ").Chunk(TokenBatchSize))
                    {
                        counterActor.Tell(new CountTokens(tokenBatch));
                    }
                    counterActor.Tell(new ExpectNoMoreTokens());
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
