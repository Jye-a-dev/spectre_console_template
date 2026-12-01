using System.ComponentModel;
using SpecCli.Config;
using SpecCli.Lib;
using Spectre.Console;
using Spectre.Console.Cli;

namespace SpecCli.Commands.Completion;

public sealed class CompletionSettings : CommandSettings
{
    [CommandArgument(0, "<SHELL>")]
    [Description("Target shell: bash, zsh, fish, or powershell.")]
    public string Shell { get; init; } = string.Empty;

    public override ValidationResult Validate()
    {
        var normalized = Shell.Trim().ToLowerInvariant();
        return normalized is "bash" or "zsh" or "fish" or "powershell"
            ? ValidationResult.Success()
            : ValidationResult.Error(
                $"Unsupported shell '{Shell}'. Expected one of: bash, zsh, fish, powershell."
            );
    }
}

public sealed class CompletionCommand : Command<CompletionSettings>
{
    private readonly Printer _printer;

    public CompletionCommand(Printer printer)
    {
        _printer = printer;
    }

    public override int Execute(
        CommandContext context,
        CompletionSettings settings,
        CancellationToken cancellationToken
    )
    {
        var script = settings.Shell.Trim().ToLowerInvariant() switch
        {
            "bash" => GenerateBash(),
            "zsh" => GenerateZsh(),
            "fish" => GenerateFish(),
            "powershell" => GeneratePowerShell(),
            _ => throw new CliException($"Unsupported shell '{settings.Shell}'.", exitCode: 2),
        };

        _printer.WriteText(script);
        return 0;
    }

    private static string GenerateBash() =>
        """
        # bash completion for speccli
        _speccli_completions() {
            local cur="${COMP_WORDS[COMP_CWORD]}"
            local commands="example completion"
            if [[ ${COMP_CWORD} -eq 1 ]]; then
                COMPREPLY=( $(compgen -W "${commands} --help --version" -- "${cur}") )
                return 0
            fi
            case "${COMP_WORDS[1]}" in
                example)
                    COMPREPLY=( $(compgen -W "--json --yes --no-input --no-color --env --log-level --api-url --help" -- "${cur}") )
                    ;;
                completion)
                    COMPREPLY=( $(compgen -W "bash zsh fish powershell --help" -- "${cur}") )
                    ;;
            esac
        }
        complete -F _speccli_completions speccli
        """;

    private static string GenerateZsh() =>
        """
        #compdef speccli
        _speccli() {
            local -a commands
            commands=(
                'example:Run the example command'
                'completion:Generate shell completion script'
            )
            _arguments '1: :->cmds' '*::arg:->args'
            case $state in
                cmds)
                    _describe 'command' commands
                    ;;
                args)
                    case $line[1] in
                        example)
                            _arguments '--json[Emit JSON]' '--yes[Skip prompts]' '--no-input[Disable prompts]' '--no-color[Disable colors]'
                            ;;
                        completion)
                            _arguments '1:shell:(bash zsh fish powershell)'
                            ;;
                    esac
                    ;;
            esac
        }
        compdef _speccli speccli
        """;

    private static string GenerateFish() =>
        """
        # fish completion for speccli
        complete -c speccli -f
        complete -c speccli -n "__fish_use_subcommand" -a "example" -d "Run the example command"
        complete -c speccli -n "__fish_use_subcommand" -a "completion" -d "Generate shell completion script"
        complete -c speccli -n "__fish_seen_subcommand_from example" -l json -d "Emit JSON to stdout"
        complete -c speccli -n "__fish_seen_subcommand_from example" -s y -l yes -d "Skip confirmation prompts"
        complete -c speccli -n "__fish_seen_subcommand_from example" -l no-input -d "Disable interactive prompts"
        complete -c speccli -n "__fish_seen_subcommand_from example" -l no-color -d "Disable ANSI colors"
        complete -c speccli -n "__fish_seen_subcommand_from completion" -a "bash zsh fish powershell"
        """;

    private static string GeneratePowerShell() =>
        """
        # PowerShell completion for speccli
        Register-ArgumentCompleter -Native -CommandName speccli -ScriptBlock {
            param($wordToComplete, $commandAst, $cursorPosition)
            $tokens = $commandAst.ToString() -split '\s+'
            if ($tokens.Count -le 2) {
                @('example', 'completion', '--help', '--version') |
                    Where-Object { $_ -like "$wordToComplete*" } |
                    ForEach-Object { [System.Management.Automation.CompletionResult]::new($_, $_, 'ParameterValue', $_) }
                return
            }
            if ($tokens[1] -eq 'completion') {
                @('bash', 'zsh', 'fish', 'powershell') |
                    Where-Object { $_ -like "$wordToComplete*" } |
                    ForEach-Object { [System.Management.Automation.CompletionResult]::new($_, $_, 'ParameterValue', $_) }
                return
            }
            if ($tokens[1] -eq 'example') {
                @('--json', '--yes', '--no-input', '--no-color', '--env', '--log-level', '--api-url', '--help') |
                    Where-Object { $_ -like "$wordToComplete*" } |
                    ForEach-Object { [System.Management.Automation.CompletionResult]::new($_, $_, 'ParameterName', $_) }
            }
        }
        """;
}
