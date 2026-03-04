namespace Akka.WordCounter.Messages
{
    internal static class CounterCommands
    {
        internal sealed record CountTokens(IReadOnlyList<string> Tokens);

        internal sealed record ExpectNoMoreTokens;
    }
}