namespace Akka.WordCounter2.App.Messages.Events
{
    public sealed record EndOfDocumentReached(AbsoluteUri DocumentId) : IDocumentEvent, IWithDocumentId;
}
