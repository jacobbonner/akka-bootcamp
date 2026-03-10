using Akka.Actor;
using Akka.WordCounter2.App.Actors;
using Akka.WordCounter2.App.Messages;
using Akka.WordCounter2.App.Messages.Events;
using Akka.WordCounter2.App.Messages.Queries;
using Xunit.Abstractions;

namespace Akka.WordCounter2.App.Tests
{
    public sealed class DocumentWordCounterSpecs(ITestOutputHelper output)
        : TestKit.Xunit2.TestKit(output: output, config: Config)
    {
        public static readonly Configuration.Config Config = "akka.loglevel=DEBUG";

        public static readonly AbsoluteUri TestDocumentUri = new(new Uri("http://example.com/test"));

        [Fact]
        public async Task ShouldProcessWordCountsCorrectly()
        {
            var props = Props.Create(() => new DocumentWordCountsActor(TestDocumentUri));
            var actor = Sys.ActorOf(props);
            IReadOnlyList<IWithDocumentId> messages = [
                new WordsFound(TestDocumentUri, ["hello", "world"]),
                new WordsFound(TestDocumentUri, ["bar", "foo"]),
                new WordsFound(TestDocumentUri, ["HeLlo", "wOrld"]),
                new EndOfDocumentReached(TestDocumentUri)
            ];

            actor.Tell(new FetchCounts(TestDocumentUri, TestActor));
            foreach (var message in messages)
            {
                actor.Tell(message);
            }

            var response = await ExpectMsgAsync<CountsTabulatedForDocument>();
            Assert.Equal(6, response.WordFrequencies.Count);
        }
    }
}
