using System.Text.Json;
using GHLearning.MassTransitRabbitMQSample.DirectMessage;
using GHLearning.MassTransitRabbitMQSample.FanoutMessage;
using GHLearning.MassTransitRabbitMQSample.FaultMessage;
using GHLearning.MassTransitRabbitMQSample.RequestResponseMessage;
using GHLearning.MassTransitRabbitMQSample.TopicMessage;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace GHLearning.MassTransitRabbitMQSample.Tests;

/// <summary>
/// 驗證 RabbitMQ 的 exchange、queue 與 routing key 設定。只建立 bus 而不啟動，因此不會連線。
/// </summary>
public class BusTopologyTests
{
	private const string Prefix = "Development.GHLearning.MassTransitRabbitMQSample.";

	[Fact]
	public void DirectServer_Binds_One_Queue_Per_Status()
		=> AssertBindings<DirectServer.Controllers.InfoController>(
			"direct",
			("Direct", "Direct.Order.Pending", "Pending", ["OrderPendingConsumerHeader"]),
			("Direct", "Direct.Order.Processing", "Processing", ["OrderProcessingConsumerHeader"]),
			("Direct", "Direct.Order.Shipped", "Shipped", ["OrderShippedConsumerHeader"]),
			("Direct", "Direct.Order.Delivered", "Delivered", ["OrderDeliveredConsumerHeader"]),
			("Direct", "Direct.Order.Completed", "Completed", ["OrderCompletedConsumerHeader"]));

	[Fact]
	public void TopicServer_Binds_One_Queue_Per_Notification_Type()
		=> AssertBindings<TopicServer.Controllers.InfoController>(
			"topic",
			("Topic", "Topic.Notification.Public", "Public.*", ["NotificationPublicConsumerHeader"]),
			("Topic", "Topic.Notification.Group", "Group.*", ["NotificationGroupConsumerHeader"]),
			("Topic", "Topic.Notification.Personal", "Personal.*", ["NotificationPersonalConsumerHeader"]));

	[Fact]
	public void FanoutServer_Binds_Every_Queue_Without_Routing_Key()
		=> AssertBindings<FanoutServer.Controllers.InfoController>(
			"fanout",
			("Fanout", "Fanout.Login.Alert", null, ["LoginAlertConsumerHeader"]),
			("Fanout", "Fanout.Login.Record", null, ["LoginRecordConsumerHeader"]));

	[Fact]
	public void FaultServer_Handles_Message_And_Fault_On_Same_Queue()
		=> AssertBindings<FaultServer.Controllers.InfoController>(
			"direct",
			("Fault.Order", "Fault.Order.Deposit", null, ["OrderDepositFormConsumerHeader", "OrderDepositFormFaultConsumerHeader"]));

	[Fact]
	public void RequestResponseServer_Binds_Request_Queue()
		=> AssertBindings<RequestResponseServer.Controllers.InfoController>(
			"direct",
			("RequestResponse", "RequestResponse.Message", null, ["RequestResponseConsumerHeader"]));

	[Fact]
	public void Clients_Publish_To_The_Exchange_Servers_Bind_To()
	{
		AssertPublish<DirectClient.Controllers.InfoController, OrderMessage>("Direct", "direct");
		AssertPublish<TopicClient.Controllers.InfoController, NotificationMessage>("Topic", "topic");
		AssertPublish<FanoutClient.Controllers.InfoController, LoginMessage>("Fanout", "fanout");
		AssertPublish<FaultClient.Controllers.InfoController, OrderDepositFormMessage>("Fault.Order", "direct");
		AssertPublish<RequestResponseClient.Controllers.InfoController, RequestMessage>("RequestResponse", "direct");
	}

	private static void AssertPublish<TEntryPoint, TMessage>(string exchange, string exchangeType)
		where TEntryPoint : class
		where TMessage : class
	{
		using var factory = new IsolatedAppFactory<TEntryPoint>();
		var topology = (IRabbitMqBusTopology)factory.Services.GetRequiredService<IBusControl>().Topology;

		var publish = topology.Publish<TMessage>();

		Assert.Equal(Prefix + exchange, publish.Exchange.ExchangeName);
		Assert.Equal(exchangeType, publish.Exchange.ExchangeType);
		Assert.True(publish.Exchange.Durable);
		Assert.False(publish.Exchange.AutoDelete);
	}

	private static void AssertBindings<TEntryPoint>(
		string exchangeType,
		params (string Exchange, string Queue, string? RoutingKey, string[] Consumers)[] expected)
		where TEntryPoint : class
	{
		using var factory = new IsolatedAppFactory<TEntryPoint>();
		var probe = JsonSerializer.SerializeToElement(factory.Services.GetRequiredService<IBusControl>().GetProbeResult().Results);

		var endpoints = AsArray(probe.GetProperty("bus").GetProperty("host").GetProperty("receiveEndpoint"))
			.Where(x => x.GetProperty("name").GetString()!.StartsWith(Prefix, StringComparison.Ordinal))
			.ToDictionary(x => x.GetProperty("name").GetString()!);

		Assert.Equal(expected.Select(x => Prefix + x.Queue).Order(), endpoints.Keys.Order());
		foreach (var (exchange, queue, routingKey, consumers) in expected)
		{
			var endpoint = endpoints[Prefix + queue];
			var transport = endpoint.GetProperty("receiveTransport");
			Assert.Equal("quorum", transport.GetProperty("queueArguments").GetProperty("x-queue-type").GetString());

			var topology = transport.GetProperty("topology");
			var bindings = AsArray(topology.GetProperty("exchange-binding"));
			var binding = Assert.Single(bindings, x => x.GetProperty("source").GetString() == Prefix + exchange);
			Assert.Equal(routingKey, binding.TryGetProperty("routingKey", out var key) ? key.GetString() : null);
			Assert.Contains(
				AsArray(topology.GetProperty("exchange")),
				x => x.GetProperty("name").GetString() == Prefix + exchange && x.GetProperty("type").GetString() == exchangeType);

			// 除了主要 exchange，只有處理 Fault<T> 的 queue 會另外綁定 MassTransit 的 fault exchange
			var others = bindings.Select(x => x.GetProperty("source").GetString()!).Where(x => x != Prefix + exchange).ToArray();
			Assert.Equal(consumers.Count(x => x.EndsWith("FaultConsumerHeader", StringComparison.Ordinal)), others.Length);
			Assert.All(others, x => Assert.StartsWith("MassTransit:Fault--", x, StringComparison.Ordinal));

			Assert.All(consumers, x => Assert.Contains($".{x}\"", endpoint.GetRawText(), StringComparison.Ordinal));
		}
	}

	// probe 只有單一項目時輸出物件，多個項目時輸出陣列
	private static JsonElement[] AsArray(JsonElement element)
		=> element.ValueKind == JsonValueKind.Array ? [.. element.EnumerateArray()] : [element];
}
