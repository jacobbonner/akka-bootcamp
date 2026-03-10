using Akka.WordCounter2.App.Config;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Akka.WordCounter2.App.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddWordCounterSettings(this IServiceCollection services)
        {
            services.AddSingleton<IValidateOptions<WordCounterSettings>, WordCounterSettingsValidator>();
            services.AddOptionsWithValidateOnStart<WordCounterSettings>()
                .BindConfiguration("WordCounter");

            return services;
        }
    }
}
