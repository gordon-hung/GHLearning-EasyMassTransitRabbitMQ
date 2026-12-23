# AGENTS.md

Instructions for AI coding agents (Codex, Claude Code, GitHub Copilot, Cursor and similar tools) working in **ghlearning-masstransit-rabbitmq-sample**.

## Read the README first

Before changing anything, read the project documentation:

- [README.md](README.md) - English
- [README.zh-TW.md](README.zh-TW.md) - Traditional Chinese (繁體中文)

The README explains what this sample demonstrates, how it is organised and how to run it. Treat it as the source of truth for the intent of the project.

**Keep both README files in sync.** When a change affects behaviour, configuration, setup steps or project structure described in the README, update `README.md` and `README.zh-TW.md` in the same change.

## Repository facts

- GitHub: `gordon-hung/ghlearning-masstransit-rabbitmq-sample`
- Solution: `GHLearning.MassTransitRabbitMQSample.sln`
- Target framework: .NET 11 (`net11.0`), defined once in `Directory.Build.props` together with `ImplicitUsings` and `Nullable`. Do not add `<TargetFramework>` to individual project files.
- Root namespace: `GHLearning.*`. Keep namespaces aligned with project and folder names.
- Projects:
  - `src/GHLearning.MassTransitRabbitMQSample.ServiceDefaults/GHLearning.MassTransitRabbitMQSample.ServiceDefaults.csproj` (library/app)
  - `src/direct/GHLearning.MassTransitRabbitMQSample.DirectClient/GHLearning.MassTransitRabbitMQSample.DirectClient.csproj` (web)
  - `src/direct/GHLearning.MassTransitRabbitMQSample.DirectMessage/GHLearning.MassTransitRabbitMQSample.DirectMessage.csproj` (library/app)
  - `src/direct/GHLearning.MassTransitRabbitMQSample.DirectServer/GHLearning.MassTransitRabbitMQSample.DirectServer.csproj` (web)
  - `src/fanout/GHLearning.MassTransitRabbitMQSample.FanoutClient/GHLearning.MassTransitRabbitMQSample.FanoutClient.csproj` (web)
  - `src/fanout/GHLearning.MassTransitRabbitMQSample.FanoutMessage/GHLearning.MassTransitRabbitMQSample.FanoutMessage.csproj` (library/app)
  - `src/fanout/GHLearning.MassTransitRabbitMQSample.FanoutServer/GHLearning.MassTransitRabbitMQSample.FanoutServer.csproj` (web)
  - `src/fault/GHLearning.MassTransitRabbitMQSample.FaultClient/GHLearning.MassTransitRabbitMQSample.FaultClient.csproj` (web)
  - `src/fault/GHLearning.MassTransitRabbitMQSample.FaultMessage/GHLearning.MassTransitRabbitMQSample.FaultMessage.csproj` (library/app)
  - `src/fault/GHLearning.MassTransitRabbitMQSample.FaultServer/GHLearning.MassTransitRabbitMQSample.FaultServer.csproj` (web)
  - `src/requestResponse/GHLearning.MassTransitRabbitMQSample.RequestResponseClient/GHLearning.MassTransitRabbitMQSample.RequestResponseClient.csproj` (web)
  - `src/requestResponse/GHLearning.MassTransitRabbitMQSample.RequestResponseMessage/GHLearning.MassTransitRabbitMQSample.RequestResponseMessage.csproj` (library/app)
  - `src/requestResponse/GHLearning.MassTransitRabbitMQSample.RequestResponseServer/GHLearning.MassTransitRabbitMQSample.RequestResponseServer.csproj` (web)
  - `src/topic/GHLearning.MassTransitRabbitMQSample.TopicClient/GHLearning.MassTransitRabbitMQSample.TopicClient.csproj` (web)
  - `src/topic/GHLearning.MassTransitRabbitMQSample.TopicMessage/GHLearning.MassTransitRabbitMQSample.TopicMessage.csproj` (library/app)
  - `src/topic/GHLearning.MassTransitRabbitMQSample.TopicServer/GHLearning.MassTransitRabbitMQSample.TopicServer.csproj` (web)
  - `tests/GHLearning.MassTransitRabbitMQSample.Tests/GHLearning.MassTransitRabbitMQSample.Tests.csproj` (tests)

## Build and test

```bash
dotnet restore
dotnet build
dotnet test
```

Tests must stay isolated: never connect to a real RabbitMQ broker, OpenTelemetry collector or any other external service. Use `IsolatedAppFactory`, the MassTransit in-memory test harness or NSubstitute. Keep line coverage at 80% or above, and make sure `dotnet build` succeeds without new warnings.

CI runs on GitHub Actions: `.github/workflows/codecov.yml`, `.github/workflows/dotnet.yml`. Keep the `dotnet-version` in every workflow in line with the target framework.

## Conventions

- Follow the existing code style and `.editorconfig` (when present). Match the surrounding code before introducing new patterns.
- Async methods end with `Async`; interfaces start with `I`; prefer constructor injection.
- **MassTransit is pinned to 8.x**, the last Apache-2.0 release. Do not upgrade to 9+ (commercial licence).
- Values in `appsettings*.json` are local development samples. Never commit real secrets, tokens or connection strings.
- Commit messages follow Conventional Commits (`feat:`, `fix:`, `refactor:`, `docs:`, `chore:`, `ci:`).
