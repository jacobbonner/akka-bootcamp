using Akka.Hosting;
using Akka.WordCounter2.App;
using Akka.WordCounter2.App.Actors;
using Akka.WordCounter2.App.Config;
using Akka.WordCounter2.App.Extensions;
using Akka.WordCounter2.App.Messages.Commands;
using Akka.WordCounter2.App.Messages.Events;
using Akka.WordCounter2.App.Messages.Queries;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

var hostBuilder = new HostBuilder();


hostBuilder
    .ConfigureAppConfiguration((context, builder) =>
    {
        builder
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json",
                optional: true)
            .AddEnvironmentVariables();
    })
    .ConfigureServices((context, services) =>
    {
        services
            .AddWordCounterSettings()
            .AddHttpClient()
            .AddAkka("MyActorSystem", (builder, sp) =>
            {
                builder
                    .ConfigureLoggers(logConfigBuilder =>
                    {
                        logConfigBuilder.AddLoggerFactory();
                    })
                    .AddApplicationActors()
                    .AddStartup(async (system, registry) =>
                    {
                        var settings = sp.GetRequiredService<IOptions<WordCounterSettings>>();
                        var jobActor = await registry.GetAsync<WordCountJobActor>();
                        var absoluteUris = settings.Value.DocumentUris
                            .Select(uri => new AbsoluteUri(new Uri(uri)))
                            .ToArray();
                        jobActor.Tell(new ScanDocuments(absoluteUris));

                        var counts = await jobActor.Ask<CountsTabulatedForDocuments>(
                            SubscribeToAllCounts.Instance, TimeSpan.FromMinutes(1));
                        foreach (var (word, count) in counts.WordFrequencies)
                        {
                            Console.WriteLine($"{word}: {count} times");
                        }
                    });
            });
    });

var host = hostBuilder.Build();

await host.RunAsync();