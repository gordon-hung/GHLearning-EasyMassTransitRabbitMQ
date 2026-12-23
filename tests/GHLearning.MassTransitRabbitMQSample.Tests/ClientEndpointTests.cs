using System.Net;
using System.Net.Http.Json;
using GHLearning.MassTransitRabbitMQSample.DirectMessage;
using GHLearning.MassTransitRabbitMQSample.FanoutMessage;
using GHLearning.MassTransitRabbitMQSample.FaultMessage;
using GHLearning.MassTransitRabbitMQSample.RequestResponseMessage;
using GHLearning.MassTransitRabbitMQSample.RequestResponseServer.ConsumerHeaders;
using GHLearning.MassTransitRabbitMQSample.TopicMessage;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace GHLearning.MassTransitRabbitMQSample.Tests;

/// <summary>從 HTTP 端點到訊息發送的測試，傳輸層改用 MassTransit in-memory test harness。</summary>
public class ClientEndpointTests
{
	[Fact]
	public async Task Orders_Publishes_Pending_Order()
	{
		var message = await PostAsync<DirectClient.Controllers.InfoController, OrderMessage>("/api/orders", null);

		TestSupport.AssertCreatedAtFixedTime(message.Id);
		Assert.Equal(OrderStatus.Pending, message.Status);
	}

	[Fact]
	public async Task Login_Publishes_User()
	{
		var message = await PostAsync<FanoutClient.Controllers.InfoController, LoginMessage>("/api/login", new { user = "gordon" });

		TestSupport.AssertCreatedAtFixedTime(message.Id);
		Assert.Equal("gordon", message.User);
	}

	[Fact]
	public async Task Fault_DepositForm_Publishes_Order()
	{
		var message = await PostAsync<FaultClient.Controllers.InfoController, OrderDepositFormMessage>("/api/fault/deposit/form", null);

		TestSupport.AssertCreatedAtFixedTime(message.OrderId);
	}

	[Theory]
	[InlineData("group", NotificationType.Group, "vip", "")]
	[InlineData("personal", NotificationType.Personal, "vip", "amy")]
	[InlineData("public", NotificationType.Public, "", "")]
	public async Task Notifications_Publishes_Matching_Type(string path, NotificationType type, string group, string user)
	{
		var message = await PostAsync<TopicClient.Controllers.InfoController, NotificationMessage>(
			$"/api/notifications/{path}",
			new { sender = "system", region = "tw", group = "vip", user = "amy", medium = "SMS", message = "hi" });

		TestSupport.AssertCreatedAtFixedTime(message.Id);
		Assert.Equal(
			new NotificationMessage
			{
				Id = message.Id,
				Sender = "system",
				Region = "tw",
				Group = group,
				User = user,
				Type = type,
				Medium = NotificationMedium.SMS,
				Message = "hi"
			},
			message);
	}

	[Fact]
	public async Task RequestResponse_Returns_Server_Response()
	{
		await using var factory = CreateFactory<RequestResponseClient.Controllers.InfoController>(
			x => x.AddConsumer<RequestResponseConsumerHeader>());

		using var response = await factory.CreateClient().PostAsync("/api/requestresponse", null);

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		var body = await response.Content.ReadFromJsonAsync<ResponseMessage>();
		var request = Assert.Single(factory.Services.GetTestHarness().Consumed.Select<RequestMessage>()).Context.Message;
		Assert.Equal("Hello, this is a request message!", request.Message);
		Assert.Equal(request.Id, body!.RequestId);
		Assert.Equal("Hi", body.Message);
		TestSupport.AssertCreatedAtFixedTime(body.ResponseId);
	}

	private static async Task<TMessage> PostAsync<TEntryPoint, TMessage>(string path, object? body)
		where TEntryPoint : class
		where TMessage : class
	{
		await using var factory = CreateFactory<TEntryPoint>();
		var client = factory.CreateClient();

		using var response = await (body is null ? client.PostAsync(path, null) : client.PostAsJsonAsync(path, body));

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
		return Assert.Single(factory.Services.GetTestHarness().Published.Select<TMessage>()).Context.Message;
	}

	private static IsolatedAppFactory<TEntryPoint> CreateFactory<TEntryPoint>(Action<IBusRegistrationConfigurator>? configure = null)
		where TEntryPoint : class
		=> new(services => services
			.Replace(ServiceDescriptor.Singleton<TimeProvider>(new FixedTimeProvider()))
			.AddMassTransitTestHarness(x => configure?.Invoke(x)));
}
