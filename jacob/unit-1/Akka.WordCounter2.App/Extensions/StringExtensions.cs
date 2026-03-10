namespace Akka.WordCounter2.App.Extensions
{
    internal static class StringExtensions
    {
        internal static IEnumerable<string> ExtractTokens(this string text)
        {
            var tokens = text.Split([' ', '\n', '\r', '\t'], StringSplitOptions.RemoveEmptyEntries);
            foreach (var token in tokens)
            {
                yield return token.Trim();
            }
        }
    }
}
