using System.ComponentModel;
using SpecCli.Config;
using Spectre.Console;
using Spectre.Console.Cli;

namespace SpecCli.Commands.Example;

public sealed class ExampleSettings : CommandSettings
{
    [CommandArgument(0, "[TARGET]")]
    [Description("Target name to greet or inspect (default: world).")]
    [DefaultValue("world")]
    public string Target { get; init; } = "world";

    [CommandOption("--json")]
    [Description("Emit machine-readable JSON to stdout.")]
    public bool Json { get; init; }

    [CommandOption("-y|--yes")]
    [Description("Skip confirmation prompts and accept defaults.")]
    public bool Yes { get; init; }

    [CommandOption("--no-input")]
    [Description("Disable interactive prompts (for CI/automation).")]
    public bool NoInput { get; init; }

    [CommandOption("--no-color")]
    [Description("Disable ANSI color output.")]
    public bool NoColor { get; init; }

    [CommandOption("--env <ENV>")]
    [Description("Override APP_ENV (development|staging|production).")]
    public string? AppEnv { get; init; }

    [CommandOption("--log-level <LEVEL>")]
    [Description("Override LOG_LEVEL (debug|info|warn|error).")]
    public string? LogLevel { get; init; }

    [CommandOption("--api-url <URL>")]
    [Description("Override API_BASE_URL.")]
    public string? ApiBaseUrl { get; init; }

    public override ValidationResult Validate() => ExampleSchemas.Validate(this);
}

public sealed record ExampleInput(string Target, bool Confirmed);

public sealed record ExampleResult(
    string Status,
    string Target,
    string Message,
    string Environment,
    string LogLevel,
    string ApiBaseUrl,
    bool NoColor,
    bool IsCi,
    DateTimeOffset TimestampUtc
);

public static class ExampleSchemas
{
    public static ValidationResult Validate(ExampleSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.Target))
        {
            return ValidationResult.Error("TARGET must not be empty or whitespace.");
        }

        if (settings.Target.Length > 100)
        {
            return ValidationResult.Error("TARGET must not exceed 100 characters.");
        }

        return ValidationResult.Success();
    }

    public static ExampleInput ToInput(ExampleSettings settings, bool confirmed)
    {
        var trimmed = settings.Target.Trim();
        if (string.IsNullOrEmpty(trimmed))
        {
            throw new CliException("TARGET must not be empty.", exitCode: 2);
        }

        return new ExampleInput(trimmed, confirmed);
    }
}
