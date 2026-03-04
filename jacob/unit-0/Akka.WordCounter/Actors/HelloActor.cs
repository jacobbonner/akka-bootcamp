using Akka.Actor;
using Akka.Event;

namespace Akka.WordCounter.Actors
{
    /// <summary>
    /// Basic actor that simply logs the messages it receives, then replies.
    /// </summary>
    internal sealed class HelloActor : UntypedActor
    {
        private readonly ILoggingAdapter _log = Context.GetLogger();

        protected override void OnReceive(object message)
        {
            switch (message)
            {
                case string msg:
                    _log.Info("Received message: {0}", msg);
                    Sender.Tell($"'{msg}' reply");
                    break;
                default:
                    Unhandled(message);
                    break;
            }
        }
    }
}
