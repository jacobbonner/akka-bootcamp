using Akka.WordCounter2.App.Messages.Commands;
using Akka.WordCounter2.App.Messages.Events;
using HtmlAgilityPack;
using System.Collections.Immutable;
using Akka.WordCounter2.App.Extensions;

namespace Akka.WordCounter2.App.Actors
{
    public sealed class ParsingActor(IHttpClientFactory httpClientFactory) : UntypedActor
    {
        public const int ChunkSize = 20;

        private readonly ILoggingAdapter _log = Context.GetLogger();
        private readonly CancellationTokenSource _shutdownCts = new();

        protected override void OnReceive(object message)
        {
            switch (message)
            {
                case ScanDocument scanDocument:
                {
                    RunTask(async () =>
                    {
                        try
                        {
                            var chunks = await ReadDocumentAsync(scanDocument.DocumentId);
                            foreach (var chunk in chunks)
                            {
                                Sender.Tell(new WordsFound(scanDocument.DocumentId, chunk.ToImmutableHashSet()));
                            }
                            Sender.Tell(new EndOfDocumentReached(scanDocument.DocumentId));
                        }
                        catch (Exception ex)
                        {
                            _log.Error(ex, "Failed to process document {0}", scanDocument.DocumentId);
                            Sender.Tell(new DocumentScanFailed(scanDocument.DocumentId, ex.Message));
                        }
                    });
                    break;
                }
            }
        }

        protected override void PostStop()
        {
            _shutdownCts.Cancel();
        }

        private async Task<IEnumerable<string[]>> ReadDocumentAsync(AbsoluteUri uri)
        {
            using var requestToken = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            using var linkedToken = CancellationTokenSource.CreateLinkedTokenSource(requestToken.Token, _shutdownCts.Token);
            using var client = httpClientFactory.CreateClient();

            var response = await client.GetAsync(uri.Value, linkedToken.Token);
            var content = await response.Content.ReadAsStringAsync(linkedToken.Token);
            var html = new HtmlDocument();
            html.LoadHtml(content);
            return html.ExtractText().SelectMany(s => s.ExtractTokens()).Chunk(ChunkSize);
        }
    }
}
