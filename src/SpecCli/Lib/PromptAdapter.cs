using Spectre.Console;

namespace SpecCli.Lib;

public sealed class PromptAdapter
{
    private readonly IAnsiConsole _console;

    public PromptAdapter(StderrConsole console)
    {
        _console = console.Value;
    }

    public bool Confirm(string prompt, bool defaultValue = true, bool skipPrompts = false)
    {
        if (skipPrompts || IsNonInteractive())
        {
            return defaultValue;
        }

        return _console.Confirm(prompt, defaultValue);
    }

    public string Ask(string prompt, string? defaultValue = null, bool skipPrompts = false)
    {
        if (skipPrompts || IsNonInteractive())
        {
            return defaultValue ?? string.Empty;
        }

        var textPrompt = new TextPrompt<string>(prompt);
        if (defaultValue is not null)
        {
            textPrompt.DefaultValue(defaultValue);
        }

        return _console.Prompt(textPrompt);
    }

    private static bool IsNonInteractive()
    {
        var ci = Environment.GetEnvironmentVariable("CI");
        var isCi =
            !string.IsNullOrWhiteSpace(ci)
            && (
                ci.Equals("true", StringComparison.OrdinalIgnoreCase)
                || ci.Equals("1", StringComparison.OrdinalIgnoreCase)
            );

        return isCi || Console.IsInputRedirected;
    }
}
