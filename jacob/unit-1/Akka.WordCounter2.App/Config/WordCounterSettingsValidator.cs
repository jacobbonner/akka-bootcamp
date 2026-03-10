using Microsoft.Extensions.Options;

namespace Akka.WordCounter2.App.Config
{
    public sealed class WordCounterSettingsValidator : IValidateOptions<WordCounterSettings>
    {
        public ValidateOptionsResult Validate(string? name, WordCounterSettings options)
        {
            var errors = new List<string>();

            if (options.DocumentUris.Length == 0)
            {
                errors.Add("DocumentUris must contain at least one URI");
            }

            if (options.DocumentUris.Any(uri => !Uri.IsWellFormedUriString(uri, UriKind.Absolute)))
            {
                errors.Add("DocumentUris must contain only absolute URIs");
            }

            foreach (var uri in options.DocumentUris)
            {
                if (!Uri.IsWellFormedUriString(uri, UriKind.Absolute))
                {
                    errors.Add($"DocumentUris contains an invalid URI: {uri}");
                }
            }

            return errors.Count == 0
                ? ValidateOptionsResult.Success
                : ValidateOptionsResult.Fail(errors);
        }
    }
}
