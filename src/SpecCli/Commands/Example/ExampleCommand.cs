using SpecCli.Lib;
using Spectre.Console;
using Spectre.Console.Cli;

namespace SpecCli.Commands.Example;

public sealed class ExampleCommand : AsyncCommand<ExampleSettings>
{
    private readonly IAnsiConsole _console;
    private readonly ExampleService _service;
    private readonly ConfigLoader _configLoader;
    private readonly PromptAdapter _prompt;
    private readonly Printer _printer;

    public ExampleCommand(
        StderrConsole console,
        ExampleService service,
        ConfigLoader configLoader,
        PromptAdapter prompt,
        Printer printer
    )
    {
        _console = console.Value;
        _service = service;
        _configLoader = configLoader;
        _prompt = prompt;
        _printer = printer;
    }

    public override async Task<int> ExecuteAsync(
        CommandContext context,
        ExampleSettings settings,
        CancellationToken cancellationToken
    )
    {
        var config = _configLoader.Load(
            new CliConfigOverrides(
                AppEnv: settings.AppEnv,
                LogLevel: settings.LogLevel,
                ApiBaseUrl: settings.ApiBaseUrl,
                NoColor: settings.NoColor
            )
        );

        var skipPrompts = settings.Yes || settings.NoInput || settings.Json || config.IsCi;
        var confirmed = _prompt.Confirm(
            $"Run example task for [cyan]{Markup.Escape(settings.Target)}[/]?",
            defaultValue: true,
            skipPrompts: skipPrompts
        );

        var input = ExampleSchemas.ToInput(settings, confirmed);

        ExampleResult result;
        if (!settings.Json && !config.IsCi && _console.Profile.Capabilities.Interactive)
        {
            result = await _console
                .Status()
                .Spinner(Spinner.Known.Dots)
                .StartAsync(
                    $"Processing {Markup.Escape(input.Target)}...",
                    _ => _service.ExecuteAsync(input, config, cancellationToken)
                );
        }
        else
        {
            result = await _service.ExecuteAsync(input, config, cancellationToken);
        }

        if (settings.Json)
        {
            _printer.WriteJson(result);
            return 0;
        }

        var table = new Table()
            .Border(TableBorder.Rounded)
            .AddColumn("Key")
            .AddColumn("Value")
            .AddRow("Status", result.Status)
            .AddRow("Target", result.Target)
            .AddRow("Message", result.Message)
            .AddRow("Environment", result.Environment)
            .AddRow("LogLevel", result.LogLevel)
            .AddRow("ApiBaseUrl", result.ApiBaseUrl)
            .AddRow("NoColor", result.NoColor.ToString());

        _console.Write(table);
        return 0;
    }
}
