using System.Collections.Immutable;

namespace Akka.WordCounter2.App.Messages.Events
{
    public sealed record CountsTabulatedForDocuments(
        IReadOnlyList<AbsoluteUri> Documents,
        IImmutableDictionary<string, int> WordFrequencies);
}
