using System.Web;
using Akka.WordCounter2.App.Messages;

namespace Akka.WordCounter2.App.Actors
{
    public sealed class WordCountsManagementActor : ReceiveActor
    {
        public WordCountsManagementActor()
        {
            Receive<IWithDocumentId>(withDocId =>
            {
                var childName = $"word-counter-{HttpUtility.UrlEncode(withDocId.DocumentId.ToString())}";
                var child = Context.Child(childName).GetOrElse(() =>
                {
                    var props = Props.Create(() => new DocumentWordCountsActor(withDocId.DocumentId));
                    return Context.ActorOf(props, childName);
                });
                child.Forward(withDocId);
            });
        }
    }
}
