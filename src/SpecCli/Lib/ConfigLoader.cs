using System.Text.Json;
using SpecCli.Config;

namespace SpecCli.Lib;

public sealed record CliConfigOverrides(
    string? AppEnv = null,
    string? LogLevel = null,
    string? ApiBaseUrl = null,
    bool NoColor = false
);

public sealed class ConfigLoader
{
    private readonly IFsAdapter _fs;

    public ConfigLoader(IFsAdapter fs)
    {
        _fs = fs;
    }

    /// <summary>
    /// Loads configuration with precedence:
    /// CLI Flags &gt; OS Env / .env &gt; local config (.specclirc / appsettings.local.json) &gt; defaults.
    /// </summary>
    public EnvConfig Load(CliConfigOverrides? cliOverrides = null, string? workingDirectory = null)
    {
        var cwd = workingDirectory ?? Directory.GetCurrentDirectory();
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // 1. Local config (.specclirc, then appsettings.local.json)
        LoadJsonOrKeyValueConfig(_fs.FindFileUpwards(cwd, "appsettings.local.json"), values);
        LoadJsonOrKeyValueConfig(_fs.FindFileUpwards(cwd, ".specclirc"), values);

        // 2. .env file
        LoadDotEnv(_fs.FindFileUpwards(cwd, ".env"), values);

        // 3. OS Environment Variables (override .env & local config)
        ApplyOsEnv(values, "APP_ENV");
        ApplyOsEnv(values, "LOG_LEVEL");
        ApplyOsEnv(values, "API_BASE_URL");
        ApplyOsEnv(values, "NO_COLOR");
        ApplyOsEnv(values, "CI");

        // 4. CLI Flags (highest precedence)
        if (!string.IsNullOrWhiteSpace(cliOverrides?.AppEnv))
        {
            values["APP_ENV"] = cliOverrides.AppEnv.Trim();
        }

        if (!string.IsNullOrWhiteSpace(cliOverrides?.LogLevel))
        {
            values["LOG_LEVEL"] = cliOverrides.LogLevel.Trim();
        }

        if (!string.IsNullOrWhiteSpace(cliOverrides?.ApiBaseUrl))
        {
            values["API_BASE_URL"] = cliOverrides.ApiBaseUrl.Trim();
        }

        var noColor =
            cliOverrides?.NoColor == true
            || !string.IsNullOrEmpty(values.GetValueOrDefault("NO_COLOR"));

        var isCi = IsTruthy(values.GetValueOrDefault("CI"));

        var config = new EnvConfig
        {
            AppEnv = values.GetValueOrDefault("APP_ENV") ?? "development",
            LogLevel = values.GetValueOrDefault("LOG_LEVEL") ?? "info",
            ApiBaseUrl = values.GetValueOrDefault("API_BASE_URL") ?? "http://localhost:3000/api",
            NoColor = noColor,
            IsCi = isCi,
        };

        config.Validate();
        return config;
    }

    private void LoadJsonOrKeyValueConfig(string? path, IDictionary<string, string> target)
    {
        if (path is null || !_fs.FileExists(path))
        {
            return;
        }

        var raw = _fs.ReadAllText(path).Trim();
        if (string.IsNullOrEmpty(raw))
        {
            return;
        }

        if (raw.StartsWith('{'))
        {
            try
            {
                using var doc = JsonDocument.Parse(raw);
                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    if (prop.Value.ValueKind == JsonValueKind.String)
                    {
                        target[prop.Name] = prop.Value.GetString() ?? string.Empty;
                    }
                    else if (
                        prop.Value.ValueKind is JsonValueKind.True or JsonValueKind.False
                        || prop.Value.ValueKind == JsonValueKind.Number
                    )
                    {
                        target[prop.Name] = prop.Value.ToString();
                    }
                }
            }
            catch (JsonException ex)
            {
                throw new CliException($"Invalid JSON in config file '{path}': {ex.Message}", 2, ex);
            }

            return;
        }

        ParseKeyValueLines(raw, target);
    }

    private void LoadDotEnv(string? path, IDictionary<string, string> target)
    {
        if (path is null || !_fs.FileExists(path))
        {
            return;
        }

        var raw = _fs.ReadAllText(path);
        ParseKeyValueLines(raw, target);
    }

    private static void ParseKeyValueLines(string raw, IDictionary<string, string> target)
    {
        foreach (var rawLine in raw.Split('\n'))
        {
            var line = rawLine.Trim();
            if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
            {
                continue;
            }

            if (line.StartsWith("export ", StringComparison.Ordinal))
            {
                line = line[7..].Trim();
            }

            var eqIndex = line.IndexOf('=');
            if (eqIndex <= 0)
            {
                continue;
            }

            var key = line[..eqIndex].Trim();
            var value = line[(eqIndex + 1)..].Trim();

            if (
                value.Length >= 2
                && (
                    (value.StartsWith('"') && value.EndsWith('"'))
                    || (value.StartsWith('\'') && value.EndsWith('\''))
                )
            )
            {
                value = value[1..^1];
            }

            target[key] = value;
        }
    }

    private static void ApplyOsEnv(IDictionary<string, string> target, string key)
    {
        var value = Environment.GetEnvironmentVariable(key);
        if (value is not null)
        {
            target[key] = value;
        }
    }

    private static bool IsTruthy(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return value.Equals("true", StringComparison.OrdinalIgnoreCase)
            || value.Equals("1", StringComparison.OrdinalIgnoreCase)
            || value.Equals("yes", StringComparison.OrdinalIgnoreCase);
    }
}
