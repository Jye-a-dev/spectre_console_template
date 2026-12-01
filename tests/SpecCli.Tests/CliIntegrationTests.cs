using System.Diagnostics;
using System.Text.Json;

namespace SpecCli.Tests;

public sealed class CliIntegrationTests
{
    private static string GetCliDllPath()
    {
        var dllPath = Path.Combine(AppContext.BaseDirectory, "SpecCli.dll");
        if (!File.Exists(dllPath))
        {
            throw new FileNotFoundException($"Could not locate SpecCli.dll at {dllPath}");
        }

        return dllPath;
    }

    private static async Task<(int ExitCode, string Stdout, string Stderr)> RunCliAsync(
        string arguments,
        IDictionary<string, string?>? envVars = null
    )
    {
        var psi = new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = $"\"{GetCliDllPath()}\" {arguments}",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        if (envVars is not null)
        {
            foreach (var (key, value) in envVars)
            {
                if (value is null)
                {
                    psi.Environment.Remove(key);
                }
                else
                {
                    psi.Environment[key] = value;
                }
            }
        }

        using var process = Process.Start(psi)
            ?? throw new InvalidOperationException("Failed to start dotnet process.");

        var stdoutTask = process.StandardOutput.ReadToEndAsync();
        var stderrTask = process.StandardError.ReadToEndAsync();

        await process.WaitForExitAsync();

        return (process.ExitCode, await stdoutTask, await stderrTask);
    }

    [Fact]
    public async Task HelpFlag_ExitsZero_AndPrintsCommandsToStdout()
    {
        var (exitCode, stdout, _) = await RunCliAsync("--help");

        Assert.Equal(0, exitCode);
        Assert.Contains("example", stdout);
        Assert.Contains("completion", stdout);
    }

    [Fact]
    public async Task VersionFlag_ExitsZero_AndPrintsVersionToStdout()
    {
        var (exitCode, stdout, _) = await RunCliAsync("--version");

        Assert.Equal(0, exitCode);
        Assert.Contains("1.0.0", stdout);
    }

    [Fact]
    public async Task ExampleJson_ExitsZero_AndWritesValidJsonToStdout()
    {
        var (exitCode, stdout, _) = await RunCliAsync("example tester --json");

        Assert.Equal(0, exitCode);
        using var doc = JsonDocument.Parse(stdout);
        Assert.Equal("ok", doc.RootElement.GetProperty("status").GetString());
        Assert.Equal("tester", doc.RootElement.GetProperty("target").GetString());
    }

    [Fact]
    public async Task NoColorEnv_ExitsZero_AndOmitsAnsiEscapeCodes()
    {
        var env = new Dictionary<string, string?>
        {
            ["NO_COLOR"] = "1",
            ["CI"] = "true",
        };

        var (exitCode, stdout, stderr) = await RunCliAsync("example", env);

        Assert.Equal(0, exitCode);
        Assert.DoesNotContain("\x1b[", stdout);
        Assert.DoesNotContain("\x1b[", stderr);
        Assert.Contains("Hello, world!", stderr);
    }

    [Fact]
    public async Task InvalidFlag_ExitsNonZero_AndWritesErrorToStderr()
    {
        var (exitCode, stdout, stderr) = await RunCliAsync("--invalid-flag");

        Assert.Equal(2, exitCode);
        Assert.True(string.IsNullOrWhiteSpace(stdout));
        Assert.Contains("error", stderr, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CompletionPowerShell_ExitsZero_AndWritesScriptToStdout()
    {
        var (exitCode, stdout, _) = await RunCliAsync("completion powershell");

        Assert.Equal(0, exitCode);
        Assert.Contains("Register-ArgumentCompleter", stdout);
    }
}
