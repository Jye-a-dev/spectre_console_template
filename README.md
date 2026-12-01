# SpecCli (`speccli`) — Spectre.Console .NET 10 CLI Template

Template CLI hiện đại xây dựng trên **.NET 10 LTS (`net10.0`)** và **Spectre.Console**, hỗ trợ tách luồng `stdout`/`stderr`, mã thoát chuẩn POSIX, cấu hình đa tầng, shell completion và kiểm thử tự động.

## Phiên bản & Dependencies (từ Manifest)

- **.NET SDK**: `10.0.301` (`global.json`, `rollForward: latestFeature`)
- **Target Framework**: `net10.0` (`Nullable=enable`, `ImplicitUsings=enable`, `TreatWarningsAsErrors=true`)
- **NuGet Packages (`src/SpecCli/SpecCli.csproj`)**:
  - `Spectre.Console`: `0.57.2`
  - `Spectre.Console.Cli`: `0.57.2`
  - `Microsoft.Extensions.DependencyInjection`: `10.0.0`
- **Test Packages (`tests/SpecCli.Tests/SpecCli.Tests.csproj`)**:
  - `Spectre.Console.Testing`: `0.57.2`
  - `xunit`: `2.9.3`
  - `xunit.runner.visualstudio`: `3.1.0`
  - `Microsoft.NET.Test.Sdk`: `17.14.1`
- **Node Tooling (`package.json`)**:
  - `prettier`: `^3.5.3`
  - `husky`: `^9.1.7`
  - `lint-staged`: `^15.5.0`
  - `@commitlint/cli`: `^19.8.0`
  - `@commitlint/config-conventional`: `^19.8.0`

## Quick Start

```bash
# 1. Cài đặt tooling & restore packages
npm install
dotnet restore

# 2. Build & chạy thử ở chế độ dev
npm run build
npm run dev -- --help
npm run dev -- example world --json

# 3. Đóng gói & cài đặt global .NET tool (`speccli`)
dotnet pack src/SpecCli/SpecCli.csproj --configuration Release -o ./nupkg
dotnet tool update --global --add-source ./nupkg speccli

# 4. Chạy trực tiếp bằng lệnh global
speccli --version
speccli example --json
```

## Commands & Flags

| Command / Flag               | Mô tả                                                                      |
| ---------------------------- | -------------------------------------------------------------------------- |
| `speccli --help`             | Hiển thị trợ giúp ra `stdout`                                              |
| `speccli --version`          | Hiển thị phiên bản (`1.0.0`) ra `stdout`                                   |
| `speccli example [TARGET]`   | Chạy workflow mẫu (mặc định `TARGET=world`), UI/bảng ghi ra `stderr`       |
| `--json`                     | Xuất JSON thuần ra `stdout` (tự động bỏ qua prompt tương tác)              |
| `-y`, `--yes`                | Tự động xác nhận các prompt tương tác                                      |
| `--no-input`                 | Tắt hoàn toàn prompt tương tác (phù hợp CI/CD)                             |
| `--no-color`                 | Tắt mã màu ANSI (tương đương `NO_COLOR=1`)                                 |
| `--env <ENV>`                | Ghi đè `APP_ENV` (`development` \| `staging` \| `production`)              |
| `--log-level <LEVEL>`        | Ghi đè `LOG_LEVEL` (`debug` \| `info` \| `warn` \| `error`)                |
| `--api-url <URL>`            | Ghi đè `API_BASE_URL`                                                      |
| `speccli completion <SHELL>` | Sinh script completion cho `bash`, `zsh`, `fish`, `powershell` ra `stdout` |

## Ví dụ `--json | jq` & `NO_COLOR=1`

```bash
# Pipe JSON thuần sang jq (UI/spinner không làm bẩn stdout)
speccli example prod-check --json | jq '.status, .environment'

# Tắt màu ANSI trong môi trường không hỗ trợ hoặc CI
NO_COLOR=1 speccli example
```

## Cấu hình `.env` & Thứ tự ưu tiên

Thứ tự ưu tiên từ cao xuống thấp:
`CLI Flags` > `OS Environment` > `.env` > `Local Config (.specclirc / appsettings.local.json)` > `Defaults`

| Biến           | Mặc định                    | Giá trị hợp lệ                                   |
| -------------- | --------------------------- | ------------------------------------------------ |
| `APP_ENV`      | `development`               | `development`, `staging`, `production`           |
| `LOG_LEVEL`    | `info`                      | `debug`, `info`, `warn`, `error`                 |
| `API_BASE_URL` | `http://localhost:3000/api` | URL `http://` hoặc `https://` hợp lệ             |
| `NO_COLOR`     | _(trống)_                   | Bất kỳ giá trị khác rỗng để tắt màu ANSI         |
| `CI`           | _(trống)_                   | `true` hoặc `1` để chạy ở chế độ non-interactive |

## Mã thoát POSIX (Exit Codes)

- `0`: Thành công
- `1`: Lỗi runtime không mong muốn
- `2`: Lỗi cú pháp CLI, flag không hợp lệ hoặc validation thất bại
- `130`: Bị ngắt bởi người dùng (`Ctrl+C` / `SIGINT`)

## Cấu trúc thư mục

```text
spectre_console_template/
├── .github/
│   └── pull_request_template.md
├── .husky/
│   ├── commit-msg
│   └── pre-commit
├── .vscode/
│   ├── extensions.json
│   └── settings.json
├── src/
│   └── SpecCli/
│       ├── Commands/
│       │   ├── Completion/
│       │   │   └── CompletionCommand.cs
│       │   └── Example/
│       │       ├── ExampleCommand.cs
│       │       ├── ExampleSchemas.cs
│       │       └── ExampleService.cs
│       ├── Config/
│       │   └── EnvConfig.cs
│       ├── Lib/
│       │   ├── ConfigLoader.cs
│       │   ├── FsAdapter.cs
│       │   ├── Printer.cs
│       │   ├── PromptAdapter.cs
│       │   └── TypeRegistrar.cs
│       ├── Program.cs
│       └── SpecCli.csproj
├── tests/
│   └── SpecCli.Tests/
│       ├── CliIntegrationTests.cs
│       ├── ConfigLoaderTests.cs
│       ├── ExampleServiceTests.cs
│       └── SpecCli.Tests.csproj
├── .editorconfig
├── .env
├── .env.example
├── .gitignore
├── .nvmrc
├── .prettierrc
├── AGENTS.md
├── CLAUDE.md
├── commitlint.config.mjs
├── global.json
├── package.json
├── README.md
└── SpecCli.sln
```

## NPM Scripts

- `npm run dev -- <args>`: Chạy CLI trực tiếp qua `dotnet run`
- `npm run build`: Build solution ở cấu hình `Release`
- `npm run start -- <args>`: Chạy bản `Release` đã build
- `npm run type-check`: Kiểm tra biên dịch nghiêm ngặt với `TreatWarningsAsErrors=true`
- `npm run lint`: Kiểm tra format C# (`dotnet format --verify-no-changes`) và Prettier
- `npm run format`: Tự động format C# và các file JSON/Markdown/MJS
- `npm run test`: Chạy toàn bộ unit & integration tests với xUnit
- `npm run pack`: Đóng gói `.nupkg` vào thư mục `./nupkg`

## Conventional Commits

Dự án sử dụng `husky` + `commitlint` (`@commitlint/config-conventional`). Ví dụ commit hợp lệ:

- `feat: add completion command for zsh`
- `fix(config): validate API_BASE_URL scheme`
- `docs: update README with global tool install steps`
