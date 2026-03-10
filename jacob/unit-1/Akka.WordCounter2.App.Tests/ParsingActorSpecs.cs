using Akka.Hosting;
using Akka.WordCounter2.App.Actors;
using Akka.WordCounter2.App.Extensions;
using Akka.WordCounter2.App.Messages.Commands;
using Akka.WordCounter2.App.Messages.Events;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit.Abstractions;

namespace Akka.WordCounter2.App.Tests
{
    public sealed class ParsingActorSpecs(ITestOutputHelper output) : Hosting.TestKit.TestKit(output: output)
    {
        protected override void ConfigureAkka(AkkaConfigurationBuilder builder, IServiceProvider provider)
        {
            builder
                .ConfigureLoggers(configBuilder =>
                {
                    configBuilder.LogLevel = Event.LogLevel.DebugLevel;
                })
                .AddParsingActors();
        }

        protected override void ConfigureServices(HostBuilderContext context, IServiceCollection services)
        {
            services.AddHttpClient();
            base.ConfigureServices(context, services);
        }

        public static readonly AbsoluteUri ParserActorUri = new(new Uri("https://getakka.net/"));

        [Fact]
        public async Task ShouldParseWords()
        {
            var parsingActor = await ActorRegistry.GetAsync<ParsingActor>();
            var expectResultsProbe = CreateTestProbe();

            parsingActor.Tell(new ScanDocument(ParserActorUri), expectResultsProbe);

            await expectResultsProbe.ExpectMsgAsync<WordsFound>();
            await expectResultsProbe.FishForMessageAsync(m => m is EndOfDocumentReached);
        }
    }
}
