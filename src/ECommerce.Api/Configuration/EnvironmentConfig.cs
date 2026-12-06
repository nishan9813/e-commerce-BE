using Microsoft.Extensions.Configuration.Ini;
using Microsoft.Extensions.Configuration.Memory;

namespace ECommerce.Api.Configuration;

internal static class EnvironmentConfig
{
    private const string DefaultDevelopmentUrl = "http://localhost:5080";

    public static void Load(WebApplicationBuilder builder)
    {
        if (!builder.Environment.IsDevelopment())
        {
            return;
        }

        var repository = new DirectoryInfo(builder.Environment.ContentRootPath);
        while (repository is not null && !File.Exists(Path.Combine(repository.FullName, "ECommerce.sln")))
        {
            repository = repository.Parent;
        }

        if (repository is null)
        {
            return;
        }

        var configuration = builder.Configuration;
        var path = Path.Combine(repository.FullName, ".env");
        var localSettings = ReadLocalSettings(path);
        if (localSettings is not null)
        {
            // Keep ASP.NET Core's standard configuration sources above local defaults.
            configuration.Sources.Insert(0, new MemoryConfigurationSource { InitialData = localSettings });
        }

        if (configuration[WebHostDefaults.ServerUrlsKey] is null &&
            string.IsNullOrEmpty(configuration[WebHostDefaults.HttpPortsKey]) &&
            string.IsNullOrEmpty(configuration[WebHostDefaults.HttpsPortsKey]))
        {
            configuration.Sources.Insert(0, new MemoryConfigurationSource
            {
                InitialData = [new(WebHostDefaults.ServerUrlsKey, DefaultDevelopmentUrl)]
            });
        }
    }

    private static IDictionary<string, string?>? ReadLocalSettings(string path)
    {
        try
        {
            using var stream = File.OpenRead(path);
            return IniStreamConfigurationProvider.Read(stream);
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch (FormatException)
        {
            // The parser's exception can contain the original line, including its value.
            throw new InvalidOperationException(
                $"Invalid configuration in '{path}'. Use KEY=value entries with unique keys.");
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new InvalidOperationException($"Could not read local configuration from '{path}'.", exception);
        }
    }
}
