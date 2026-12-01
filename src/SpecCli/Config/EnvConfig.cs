namespace SpecCli.Config;

public sealed class CliException : Exception
{
    public int ExitCode { get; }

    public CliException(string message, int exitCode = 1, Exception? innerException = null)
        : base(message, innerException)
    {
        ExitCode = exitCode;
    }
}

public sealed record EnvConfig
{
    private static readonly HashSet<string> AllowedEnvs = new(StringComparer.OrdinalIgnoreCase)
    {
        "development",
        "staging",
        "production",
    };

    private static readonly HashSet<string> AllowedLogLevels = new(StringComparer.OrdinalIgnoreCase)
    {
        "debug",
        "info",
        "warn",
        "error",
    };

    public string AppEnv { get; init; } = "development";
    public string LogLevel { get; init; } = "info";
    public string ApiBaseUrl { get; init; } = "http://localhost:3000/api";
    public bool NoColor { get; init; }
    public bool IsCi { get; init; }

    public void Validate()
    {
        if (!AllowedEnvs.Contains(AppEnv))
        {
            throw new CliException(
                $"Invalid APP_ENV '{AppEnv}'. Expected one of: development, staging, production.",
                exitCode: 2
            );
        }

        if (!AllowedLogLevels.Contains(LogLevel))
        {
            throw new CliException(
                $"Invalid LOG_LEVEL '{LogLevel}'. Expected one of: debug, info, warn, error.",
                exitCode: 2
            );
        }

        if (
            !Uri.TryCreate(ApiBaseUrl, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
        )
        {
            throw new CliException(
                $"Invalid API_BASE_URL '{ApiBaseUrl}'. Expected a valid http:// or https:// URL.",
                exitCode: 2
            );
        }
    }
}
