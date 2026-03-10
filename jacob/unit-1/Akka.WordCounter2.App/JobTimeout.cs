namespace Akka.WordCounter2.App
{
    public sealed class JobTimeout
    {
        public static readonly JobTimeout Instance = new();
        private JobTimeout() { }
    }
}