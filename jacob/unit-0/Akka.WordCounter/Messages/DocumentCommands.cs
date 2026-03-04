namespace Akka.WordCounter.Messages
{
    internal static class DocumentCommands
    {
        internal sealed record ProcessDocument(string RawText);
    }
}
