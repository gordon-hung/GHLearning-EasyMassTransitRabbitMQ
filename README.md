# ghlearning-masstransit-rabbitmq-sample

[![.NET](https://github.com/gordon-hung/ghlearning-masstransit-rabbitmq-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-masstransit-rabbitmq-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-masstransit-rabbitmq-sample)

**English** | [繁體中文](README.zh-TW.md)

Samples of the main **RabbitMQ** messaging patterns built with **MassTransit** (pinned to 8.x, the last Apache-2.0 release).

RabbitMQ is an open-source message broker that implements the Advanced Message Queuing Protocol (AMQP). It is written in Erlang and built on the Open Telecom Platform for clustering and failover. It decouples and distributes systems by sending messages between them, and supports point-to-point, publish/subscribe and request/response messaging. It offers routing, reliable delivery and message persistence, plus a management UI and plugins for monitoring brokers, queues and connections.

## Exchange types

- **direct** - routes on an exact routing-key match.
- **fanout** - broadcasts to every bound queue, regardless of the routing key.
- **headers** - routes on message headers.
- **topic** - routes on routing-key patterns with wildcards.

## Samples

Each pattern has a **Client** (Web API that publishes), a **Server** (consumers) and a **Message** contract project.

| Folder | Pattern | What happens |
|---|---|---|
| `src/direct` | Direct exchange | `POST /api/Orders` publishes an `OrderMessage`; the routing key is the order status, and one queue per status (`Pending`, `Processing`, `Shipped`, `Delivered`, `Completed`) consumes it. |
| `src/fanout` | Fanout exchange | `POST /api/Login` publishes a `LoginMessage`; both the login-alert and the login-record consumers receive it. |
| `src/topic` | Topic exchange | `POST /api/Notifications/Group`, `/Personal` or `/Public` publishes notifications; queues bind to `Group.*`, `Personal.*`, `Public.*`. |
| `src/requestResponse` | Request / response | `POST /api/RequestResponse` sends a request and awaits the consumer's response. |
| `src/fault` | Retries and faults | `POST /api/Fault/Deposit/Form` sends a message whose consumer fails; after incremental retries a `Fault<T>` consumer handles it. |
| `src/GHLearning.MassTransitRabbitMQSample.ServiceDefaults` | Shared | RabbitMQ connection factory and DI helpers. |

Consumers use incremental message retry (`UseMessageRetry`).

## Getting started

Prerequisites: [.NET 11 SDK](https://dotnet.microsoft.com/download) and RabbitMQ (for example `docker run -d -p 5672:5672 -p 15672:15672 rabbitmq:3-management`, or [ghlearning-easydocker](https://github.com/gordon-hung/ghlearning-easydocker)).

```bash
dotnet build
# in two terminals, e.g. the direct sample
dotnet run --project src/direct/GHLearning.MassTransitRabbitMQSample.DirectServer
dotnet run --project src/direct/GHLearning.MassTransitRabbitMQSample.DirectClient
```

Watch exchanges and queues in the management UI at `http://localhost:15672`.

## Tests

```bash
dotnet test
```

The tests are isolated and need neither RabbitMQ nor Docker: each app runs on an in-memory test server, messages go through the MassTransit in-memory test harness, and the RabbitMQ exchanges, queues and routing keys are verified from the bus configuration without connecting.

## MassTransit.RabbitMQ references

- [RabbitMQ transport](https://masstransit.io/documentation/transports/rabbitmq)
- [Exceptions](https://masstransit.io/documentation/concepts/exceptions)

## For AI agents

See [AGENTS.md](AGENTS.md) for repository conventions and commands.
