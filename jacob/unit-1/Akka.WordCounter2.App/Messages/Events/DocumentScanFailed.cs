namespace Akka.WordCounter2.App.Messages.Events
{
    public sealed record DocumentScanFailed(AbsoluteUri DocumentId, string Reason) : IDocumentEvent;
}
