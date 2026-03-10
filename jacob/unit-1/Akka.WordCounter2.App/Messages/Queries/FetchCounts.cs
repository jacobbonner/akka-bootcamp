namespace Akka.WordCounter2.App.Messages.Queries
{
    public sealed record FetchCounts(AbsoluteUri DocumentId) : IDocumentQuery;
}