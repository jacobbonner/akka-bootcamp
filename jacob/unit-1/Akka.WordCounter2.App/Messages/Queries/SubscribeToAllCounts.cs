namespace Akka.WordCounter2.App.Messages.Queries
{
    public sealed class SubscribeToAllCounts
    {
        public static readonly SubscribeToAllCounts Instance = new();

        private SubscribeToAllCounts() { }
    }
}
