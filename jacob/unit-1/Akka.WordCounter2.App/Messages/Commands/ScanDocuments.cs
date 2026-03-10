namespace Akka.WordCounter2.App.Messages.Commands
{
    public sealed record ScanDocuments(IReadOnlyList<AbsoluteUri> DocumentIds);
}