using Akka.Hosting;
using Akka.Routing;
using Akka.WordCounter2.App.Actors;

namespace Akka.WordCounter2.App.Extensions
{
    public static class AkkaConfigurationBuilderExtensions
    {
        public static AkkaConfigurationBuilder AddApplicationActors(this AkkaConfigurationBuilder builder)
        {
            return builder
                .AddParsingActors()
                .AddWordCountsManagementActor()
                .AddWordCountsJobActor();
        }

        public static AkkaConfigurationBuilder AddParsingActors(this AkkaConfigurationBuilder builder)
        {
            return builder.WithActors((system, registry, resolver) =>
            {
                var props = resolver.Props<ParsingActor>()
                    .WithRouter(new RoundRobinPool(5));

                var actor = system.ActorOf(props, "parsers");
                registry.Register<ParsingActor>(actor);
            });
        }

        public static AkkaConfigurationBuilder AddWordCountsManagementActor(this AkkaConfigurationBuilder builder)
        {
            return builder.WithActors((system, registry, _) =>
            {
                var props = Props.Create(() => new WordCountsManagementActor());
                var actor = system.ActorOf(props, "wordcounts");
                registry.Register<WordCountsManagementActor>(actor);
            });
        }

        public static AkkaConfigurationBuilder AddWordCountsJobActor(this AkkaConfigurationBuilder builder)
        {
            return builder.WithActors((system, registry, resolver) =>
            {
                var props = resolver.Props<WordCountJobActor>();
                var actor = system.ActorOf(props, "job");
                registry.Register<WordCountJobActor>(actor);
            });
        }
    }
}
