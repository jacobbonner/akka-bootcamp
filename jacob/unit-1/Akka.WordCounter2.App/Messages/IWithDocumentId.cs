namespace Akka.WordCounter2.App.Messages
{
    public interface IWithDocumentId
    {
        AbsoluteUri DocumentId { get; }
    }
}