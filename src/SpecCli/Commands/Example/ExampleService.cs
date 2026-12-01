using SpecCli.Config;

namespace SpecCli.Commands.Example;

public sealed class ExampleService
{
    public Task<ExampleResult> ExecuteAsync(
        ExampleInput input,
        EnvConfig config,
        CancellationToken cancellationToken = default
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        var message = input.Confirmed
            ? $"Hello, {input.Target}! Template execution succeeded."
            : $"Skipped execution for {input.Target}.";

        var result = new ExampleResult(
            Status: input.Confirmed ? "ok" : "skipped",
            Target: input.Target,
            Message: message,
            Environment: config.AppEnv,
            LogLevel: config.LogLevel,
            ApiBaseUrl: config.ApiBaseUrl,
            NoColor: config.NoColor,
            IsCi: config.IsCi,
            TimestampUtc: DateTimeOffset.UtcNow
        );

        return Task.FromResult(result);
    }
}
