# AGENTS.md

- **Stack**: .NET 10 LTS (`net10.0`, SDK `10.0.301`), `Spectre.Console` `0.57.2`, `Spectre.Console.Cli` `0.57.2`, `Microsoft.Extensions.DependencyInjection` `10.0.0`, xUnit `2.9.3`, `Spectre.Console.Testing` `0.57.2`.
- **Entry & DI**: `src/SpecCli/Program.cs` wires `CommandApp` + `TypeRegistrar` (`ServiceCollection`), handles `Console.CancelKeyPress` (exit `130`), and enforces a global error boundary (`0` ok, `1` runtime error, `2` invalid syntax/validation, `130` Ctrl+C).
- **Streams**: All Spectre UI, spinners, tables, and errors write to `stderr` (`Console.Error`). `--json`, `--help`, `--version`, and `completion` output write to `stdout` (`Console.Out`). Respect `NO_COLOR=1` and `CI=true`.
- **Architecture**:
  - `Commands/<Name>/*Command.cs`: Thin `AsyncCommand<TSettings>` / `Command<TSettings>` orchestrating adapters and services.
  - `Commands/<Name>/*Schemas.cs`: `CommandSettings`, `[CommandOption]`, `[CommandArgument]`, and fail-fast `Validate()`.
  - `Commands/<Name>/*Service.cs`: Pure business logic; NEVER call `Environment.Exit` or `Console.WriteLine`.
  - `Config/EnvConfig.cs` & `Lib/ConfigLoader.cs`: Precedence `CLI Flags > OS Env / .env > local config (.specclirc / appsettings.local.json) > defaults`.
  - `Lib/PromptAdapter.cs`: Uses `IAnsiConsole`; skips prompts when `--yes`, `--no-input`, `--json`, or `CI=true`.
- **Quality Gates** (must pass before commit/PR):
  - `npm run format` (`dotnet format` + `prettier --write`)
  - `npm run lint` (`dotnet format --verify-no-changes` + `prettier --check`)
  - `npm run type-check` (`dotnet build -p:TreatWarningsAsErrors=true`)
  - `npm run build` (`dotnet build --configuration Release`)
  - `npm run test` (`dotnet test --configuration Release`)
- **Tooling**: Husky v9 (`pre-commit` runs `lint-staged`, `commit-msg` runs `commitlint` with Conventional Commits).
- **Docs Rule**: Only `README.md`, `AGENTS.md`, `CLAUDE.md`, and `.github/pull_request_template.md` may exist as `.md` files in this repository.
