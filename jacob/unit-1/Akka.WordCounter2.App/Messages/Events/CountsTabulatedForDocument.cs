using System.Collections.Immutable;

namespace Akka.WordCounter2.App.Messages.Events
{
    public sealed record CountsTabulatedForDocument(AbsoluteUri DocumentId, IImmutableDictionary<string, int> WordFrequencies) : IDocumentEvent;
}
