# ghlearning-masstransit-rabbitmq-sample

[![.NET](https://github.com/gordon-hung/ghlearning-masstransit-rabbitmq-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-masstransit-rabbitmq-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-masstransit-rabbitmq-sample)

[English](README.md) | **繁體中文**

以 **MassTransit**（固定在 8.x，最後的 Apache-2.0 版本）實作 **RabbitMQ** 主要訊息模式的範例。

RabbitMQ 是實作 AMQP（Advanced Message Queuing Protocol）的開源訊息代理，以 Erlang 撰寫，並建構於 Open Telecom Platform 之上以支援叢集與容錯移轉。它透過在系統之間傳送訊息來解耦與分散系統，支援點對點、發佈／訂閱與請求／回應等模式；提供路由、可靠傳遞與訊息持久化，並內建管理介面與外掛，可監控 broker、佇列與連線。

## Exchange 類型

- **direct**：精確匹配路由鍵。
- **fanout**：將訊息廣播給所有綁定的佇列，不論路由鍵為何。
- **headers**：根據訊息標頭進行路由。
- **topic**：根據路由鍵模式模糊匹配，支援萬用字元。

## 範例

每種模式都包含 **Client**（發佈訊息的 Web API）、**Server**（consumer）與 **Message**（訊息合約）專案。

| 資料夾 | 模式 | 流程 |
|---|---|---|
| `src/direct` | Direct exchange | `POST /api/Orders` 發佈 `OrderMessage`，路由鍵為訂單狀態，每個狀態（`Pending`、`Processing`、`Shipped`、`Delivered`、`Completed`）各有一個佇列消費。 |
| `src/fanout` | Fanout exchange | `POST /api/Login` 發佈 `LoginMessage`，登入警示與登入紀錄兩個 consumer 都會收到。 |
| `src/topic` | Topic exchange | `POST /api/Notifications/Group`、`/Personal`、`/Public` 發佈通知；佇列分別綁定 `Group.*`、`Personal.*`、`Public.*`。 |
| `src/requestResponse` | 請求／回應 | `POST /api/RequestResponse` 送出請求並等待 consumer 回應。 |
| `src/fault` | 重試與錯誤 | `POST /api/Fault/Deposit/Form` 送出會讓 consumer 失敗的訊息，經遞增重試後由 `Fault<T>` consumer 處理。 |
| `src/GHLearning.MassTransitRabbitMQSample.ServiceDefaults` | 共用 | RabbitMQ 連線 factory 與 DI 輔助方法。 |

Consumer 皆使用遞增式訊息重試（`UseMessageRetry`）。

## 快速開始

需求：[.NET 11 SDK](https://dotnet.microsoft.com/download) 與 RabbitMQ（例如 `docker run -d -p 5672:5672 -p 15672:15672 rabbitmq:3-management`，或使用 [ghlearning-easydocker](https://github.com/gordon-hung/ghlearning-easydocker)）。

```bash
dotnet build
# 開兩個終端機，例如 direct 範例
dotnet run --project src/direct/GHLearning.MassTransitRabbitMQSample.DirectServer
dotnet run --project src/direct/GHLearning.MassTransitRabbitMQSample.DirectClient
```

可在 `http://localhost:15672` 的管理介面觀察 exchange 與佇列。

## 測試

```bash
dotnet test
```

測試完全隔離，不需要 RabbitMQ 或 Docker：各應用程式以記憶體內的測試伺服器執行，訊息走 MassTransit in-memory test harness，RabbitMQ 的 exchange、佇列與路由鍵則直接從 bus 設定驗證，不會建立連線。

## MassTransit.RabbitMQ 參考資料

- [RabbitMQ Transport](https://masstransit.io/documentation/transports/rabbitmq)
- [Exceptions](https://masstransit.io/documentation/concepts/exceptions)

## 給 AI agent

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
