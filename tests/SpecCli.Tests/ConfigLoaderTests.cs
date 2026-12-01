using SpecCli.Config;
using SpecCli.Lib;

namespace SpecCli.Tests;

public sealed class ConfigLoaderTests
{
    private sealed class InMemoryFsAdapter : IFsAdapter
    {
        private readonly Dictionary<string, string> _files = new(StringComparer.OrdinalIgnoreCase);

        public void AddFile(string path, string content) => _files[path] = content;

        public bool FileExists(string path) => _files.ContainsKey(path);

        public string ReadAllText(string path) => _files[path];

        public void WriteAllText(string path, string content) => _files[path] = content;

        public string? FindFileUpwards(string startDirectory, string fileName)
        {
            var candidate = Path.Combine(startDirectory, fileName);
            return _files.ContainsKey(candidate) ? candidate : null;
        }
    }

    [Fact]
    public void Load_RespectsPrecedence_CliOverEnvOverDotEnvOverLocalConfigOverDefaults()
    {
        var fs = new InMemoryFsAdapter();
        var cwd = Path.Combine("D:", "fake-repo");
        fs.AddFile(
            Path.Combine(cwd, "appsettings.local.json"),
            """{"APP_ENV":"staging","LOG_LEVEL":"warn","API_BASE_URL":"https://local.example/api"}"""
        );
        fs.AddFile(
            Path.Combine(cwd, ".specclirc"),
            """
            LOG_LEVEL=debug
            """
        );
        fs.AddFile(
            Path.Combine(cwd, ".env"),
            """
            APP_ENV=production
            API_BASE_URL=https://dotenv.example/api
            """
        );

        var loader = new ConfigLoader(fs);
        var config = loader.Load(
            new CliConfigOverrides(AppEnv: "development"),
            workingDirectory: cwd
        );

        Assert.Equal("development", config.AppEnv);
        Assert.Equal("debug", config.LogLevel);
        Assert.Equal("https://dotenv.example/api", config.ApiBaseUrl);
    }

    [Fact]
    public void Load_ThrowsCliException_OnInvalidAppEnv()
    {
        var fs = new InMemoryFsAdapter();
        var loader = new ConfigLoader(fs);

        var ex = Assert.Throws<CliException>(() =>
            loader.Load(new CliConfigOverrides(AppEnv: "invalid-env"), workingDirectory: "D:\\empty")
        );

        Assert.Equal(2, ex.ExitCode);
    }

    [Fact]
    public void Load_ThrowsCliException_OnInvalidApiBaseUrl()
    {
        var fs = new InMemoryFsAdapter();
        var loader = new ConfigLoader(fs);

        var ex = Assert.Throws<CliException>(() =>
            loader.Load(new CliConfigOverrides(ApiBaseUrl: "not-a-url"), workingDirectory: "D:\\empty")
        );

        Assert.Equal(2, ex.ExitCode);
    }
}
