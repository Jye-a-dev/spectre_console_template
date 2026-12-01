using Microsoft.Extensions.DependencyInjection;
using SpecCli.Commands.Completion;
using SpecCli.Commands.Example;
using SpecCli.Config;
using SpecCli.Lib;
using Spectre.Console;
using Spectre.Console.Cli;

namespace SpecCli;

public static class Program
{
    public static async Task<int> Main(string[] args)
    {
        using var cts = new CancellationTokenSource();
        var cancelled = false;

        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cancelled = true;
            cts.Cancel();
            Environment.ExitCode = 130;
        };

        var noColor =
            !string.IsNullOrEmpty(Environment.GetEnvironmentVariable("NO_COLOR"))
            || args.Any(a => a.Equals("--no-color", StringComparison.OrdinalIgnoreCase));

        var stderrConsole = CreateStderrConsole(noColor);
        var services = ConfigureServices(stderrConsole);
        var registrar = new TypeRegistrar(services);

        var app = new CommandApp(registrar);
        app.Configure(config =>
        {
            config.SetApplicationName("speccli");
            config.SetApplicationVersion("1.0.0");
            config.PropagateExceptions();

            config
                .AddCommand<ExampleCommand>("example")
                .WithDescription("Run the example workflow with optional JSON output.")
                .WithExample("example", "world", "--json");

            config
                .AddCommand<CompletionCommand>("completion")
                .WithDescription("Generate shell completion script (bash, zsh, fish, powershell).")
                .WithExample("completion", "powershell");
        });

        try
        {
            var exitCode = await app.RunAsync(args, cts.Token);
            return cancelled ? 130 : exitCode;
        }
        catch (OperationCanceledException)
        {
            return 130;
        }
        catch (CommandParseException ex)
        {
            stderrConsole.MarkupLine($"[red]error[/] {Markup.Escape(ex.Message)}");
            return 2;
        }
        catch (CommandRuntimeException ex)
        {
            if (ex.InnerException is CliException cliEx)
            {
                stderrConsole.MarkupLine($"[red]error[/] {Markup.Escape(cliEx.Message)}");
                return cliEx.ExitCode;
            }

            stderrConsole.MarkupLine($"[red]error[/] {Markup.Escape(ex.Message)}");
            return 2;
        }
        catch (CliException ex)
        {
            stderrConsole.MarkupLine($"[red]error[/] {Markup.Escape(ex.Message)}");
            return ex.ExitCode;
        }
        catch (Exception ex)
        {
            stderrConsole.MarkupLine($"[red]error[/] {Markup.Escape(ex.Message)}");
            return 1;
        }
    }

    public static IAnsiConsole CreateStderrConsole(bool noColor)
    {
        var settings = new AnsiConsoleSettings
        {
            Ansi = noColor ? AnsiSupport.No : AnsiSupport.Detect,
            ColorSystem = noColor ? ColorSystemSupport.NoColors : ColorSystemSupport.Detect,
            Out = new AnsiConsoleOutput(Console.Error),
        };

        return AnsiConsole.Create(settings);
    }

    public static IServiceCollection ConfigureServices(IAnsiConsole stderrConsole)
    {
        var services = new ServiceCollection();
        services.AddSingleton(new StderrConsole(stderrConsole));
        services.AddSingleton<IFsAdapter, FsAdapter>();
        services.AddSingleton<ConfigLoader>();
        services.AddSingleton<Printer>();
        services.AddSingleton<PromptAdapter>();
        services.AddSingleton<ExampleService>();
        return services;
    }
}
