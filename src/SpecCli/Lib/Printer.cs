using System.Text.Json;
using System.Text.Json.Serialization;
using Spectre.Console;

namespace SpecCli.Lib;

public sealed record StderrConsole(IAnsiConsole Value);

public sealed class Printer
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    private readonly IAnsiConsole _stderr;
    private readonly TextWriter _stdout;

    public Printer(StderrConsole stderr, TextWriter? stdout = null)
    {
        _stderr = stderr.Value;
        _stdout = stdout ?? Console.Out;
    }

    public void Info(string message) =>
        _stderr.MarkupLine($"[cyan]info[/] {Markup.Escape(message)}");

    public void Success(string message) =>
        _stderr.MarkupLine($"[green]ok[/] {Markup.Escape(message)}");

    public void Warn(string message) =>
        _stderr.MarkupLine($"[yellow]warn[/] {Markup.Escape(message)}");

    public void Error(string message) =>
        _stderr.MarkupLine($"[red]error[/] {Markup.Escape(message)}");

    public void WriteJson<T>(T payload)
    {
        var json = JsonSerializer.Serialize(payload, JsonOptions);
        _stdout.WriteLine(json);
    }

    public void WriteText(string content)
    {
        _stdout.WriteLine(content);
    }
}
