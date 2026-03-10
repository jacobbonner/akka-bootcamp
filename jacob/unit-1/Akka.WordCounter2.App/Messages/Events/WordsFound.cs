using System.Collections.Immutable;

namespace Akka.WordCounter2.App.Messages.Events
{
    public sealed record WordsFound(AbsoluteUri DocumentId, IImmutableSet<string> Tokens) : IDocumentEvent, IWithDocumentId;
}