namespace Akka.WordCounter2.App.Messages.Commands
{
    public sealed record ScanDocument(AbsoluteUri DocumentId) : IDocumentCommand;
}