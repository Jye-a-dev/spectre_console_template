using SpecCli.Commands.Example;
using SpecCli.Config;
using SpecCli.Lib;
using Spectre.Console.Testing;

namespace SpecCli.Tests;

public sealed class ExampleServiceTests
{
    [Fact]
    public async Task ExecuteAsync_ReturnsOkResult_WhenConfirmed()
    {
        var service = new ExampleService();
        var config = new EnvConfig
        {
            AppEnv = "development",
            LogLevel = "info",
            ApiBaseUrl = "http://localhost:3000/api",
        };

        var result = await service.ExecuteAsync(new ExampleInput("alice", true), config);

        Assert.Equal("ok", result.Status);
        Assert.Equal("alice", result.Target);
        Assert.Contains("Hello, alice!", result.Message);
    }

    [Fact]
    public void PromptAdapter_SkipsPrompt_WhenSkipPromptsIsTrue()
    {
        var console = new TestConsole();
        var adapter = new PromptAdapter(new StderrConsole(console));

        var confirmed = adapter.Confirm("Proceed?", defaultValue: true, skipPrompts: true);

        Assert.True(confirmed);
        Assert.Empty(console.Output);
    }
}
