# AGENTS.md

Instructions for AI coding agents (Codex, Claude Code, GitHub Copilot, Cursor and similar tools) working in **ghlearning-easymasstransitrabbitmq**.

## Read the README first

Before changing anything, read the project documentation:

- [README.md](README.md) - English
- [README.zh-TW.md](README.zh-TW.md) - Traditional Chinese (繁體中文)

The README explains what this sample demonstrates, how it is organised and how to run it. Treat it as the source of truth for the intent of the project.

**Keep both README files in sync.** When a change affects behaviour, configuration, setup steps or project structure described in the README, update `README.md` and `README.zh-TW.md` in the same change.

## Repository facts

- GitHub: `gordon-hung/ghlearning-easymasstransitrabbitmq`
- Solution: `GHLearning.EasyMassTransitRabbitMQ.sln`
- Target framework: .NET 11 (`net11.0`), defined once in `Directory.Build.props` together with `ImplicitUsings` and `Nullable`. Do not add `<TargetFramework>` to individual project files.
- Root namespace: `GHLearning.*`. Keep namespaces aligned with project and folder names.
- Projects:
  - `src/GHLearning.EasyMassTransitRabbitMQ.ServiceDefaults/GHLearning.EasyMassTransitRabbitMQ.ServiceDefaults.csproj` (library/app)
  - `src/direct/GHLearning.EasyMassTransitRabbitMQ.DirectClient/GHLearning.EasyMassTransitRabbitMQ.DirectClient.csproj` (web)
  - `src/direct/GHLearning.EasyMassTransitRabbitMQ.DirectMessage/GHLearning.EasyMassTransitRabbitMQ.DirectMessage.csproj` (library/app)
  - `src/direct/GHLearning.EasyMassTransitRabbitMQ.DirectServer/GHLearning.EasyMassTransitRabbitMQ.DirectServer.csproj` (web)
  - `src/fanout/GHLearning.EasyMassTransitRabbitMQ.FanoutClient/GHLearning.EasyMassTransitRabbitMQ.FanoutClient.csproj` (web)
  - `src/fanout/GHLearning.EasyMassTransitRabbitMQ.FanoutMessage/GHLearning.EasyMassTransitRabbitMQ.FanoutMessage.csproj` (library/app)
  - `src/fanout/GHLearning.EasyMassTransitRabbitMQ.FanoutServer/GHLearning.EasyMassTransitRabbitMQ.FanoutServer.csproj` (web)
  - `src/fault/GHLearning.EasyMassTransitRabbitMQ.FaultClient/GHLearning.EasyMassTransitRabbitMQ.FaultClient.csproj` (web)
  - `src/fault/GHLearning.EasyMassTransitRabbitMQ.FaultMessage/GHLearning.EasyMassTransitRabbitMQ.FaultMessage.csproj` (library/app)
  - `src/fault/GHLearning.EasyMassTransitRabbitMQ.FaultServer/GHLearning.EasyMassTransitRabbitMQ.FaultServer.csproj` (web)
  - `src/requestResponse/GHLearning.EasyMassTransitRabbitMQ.RequestResponseClient/GHLearning.EasyMassTransitRabbitMQ.RequestResponseClient.csproj` (web)
  - `src/requestResponse/GHLearning.EasyMassTransitRabbitMQ.RequestResponseMessage/GHLearning.EasyMassTransitRabbitMQ.RequestResponseMessage.csproj` (library/app)
  - `src/requestResponse/GHLearning.EasyMassTransitRabbitMQ.RequestResponseServer/GHLearning.EasyMassTransitRabbitMQ.RequestResponseServer.csproj` (web)
  - `src/topic/GHLearning.EasyMassTransitRabbitMQ.TopicClient/GHLearning.EasyMassTransitRabbitMQ.TopicClient.csproj` (web)
  - `src/topic/GHLearning.EasyMassTransitRabbitMQ.TopicMessage/GHLearning.EasyMassTransitRabbitMQ.TopicMessage.csproj` (library/app)
  - `src/topic/GHLearning.EasyMassTransitRabbitMQ.TopicServer/GHLearning.EasyMassTransitRabbitMQ.TopicServer.csproj` (web)
  - `tests/GHLearning.EasyMassTransitRabbitMQ.Tests/GHLearning.EasyMassTransitRabbitMQ.Tests.csproj` (tests)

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
