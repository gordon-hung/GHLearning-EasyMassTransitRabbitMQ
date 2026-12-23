using GHLearning.MassTransitRabbitMQSample.FanoutMessage;
using GHLearning.MassTransitRabbitMQSample.FanoutServer.ConsumerHeaders;
using GHLearning.MassTransitRabbitMQSample.FaultMessage;
using GHLearning.MassTransitRabbitMQSample.FaultServer.ConsumerHeaders;
using GHLearning.MassTransitRabbitMQSample.TopicMessage;
using GHLearning.MassTransitRabbitMQSample.TopicServer.ConsumerHeaders;
using MassTransit;
using MassTransit.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace GHLearning.MassTransitRabbitMQSample.Tests;

/// <summary>以 MassTransit in-memory test harness 執行 consumer。</summary>
public class ConsumerTests
{
	[Fact]
	public async Task Login_Is_Handled_By_Every_Consumer()
	{
		var alertLogger = Substitute.For<ILogger<LoginAlertConsumerHeader>>();
		var recordLogger = Substitute.For<ILogger<LoginRecordConsumerHeader>>();
		await using var provider = CreateProvider(
			services => services.AddSingleton(alertLogger).AddSingleton(recordLogger),
			x =>
			{
				x.AddConsumer<LoginAlertConsumerHeader>();
				x.AddConsumer<LoginRecordConsumerHeader>();
			});
		var harness = await provider.StartTestHarness();
		var message = new LoginMessage { Id = Guid.NewGuid(), User = "gordon" };

		await harness.Bus.Publish(message);

		Assert.True(await harness.GetConsumerHarness<LoginAlertConsumerHeader>().Consumed.Any<LoginMessage>(x => x.Exception is null));
		Assert.True(await harness.GetConsumerHarness<LoginRecordConsumerHeader>().Consumed.Any<LoginMessage>(x => x.Exception is null));
		alertLogger.AssertLoggedOnce(LogLevel.Information, $"Id:{message.Id}", "User:gordon");
		recordLogger.AssertLoggedOnce(LogLevel.Information, $"Id:{message.Id}", "User:gordon");
	}

	[Fact]
	public async Task Failed_Deposit_Is_Handled_By_Fault_Consumer()
	{
		var logger = Substitute.For<ILogger<OrderDepositFormConsumerHeader>>();
		var faultLogger = Substitute.For<ILogger<OrderDepositFormFaultConsumerHeader>>();
		await using var provider = CreateProvider(
			services => services.AddSingleton(logger).AddSingleton(faultLogger),
			x =>
			{
				x.AddConsumer<OrderDepositFormConsumerHeader>();
				x.AddConsumer<OrderDepositFormFaultConsumerHeader>();
			});
		var harness = await provider.StartTestHarness();
		var message = new OrderDepositFormMessage { OrderId = Guid.NewGuid() };

		await harness.Bus.Publish(message);

		Assert.True(await harness.GetConsumerHarness<OrderDepositFormConsumerHeader>()
			.Consumed.Any<OrderDepositFormMessage>(x => x.Exception is NotImplementedException));
		Assert.True(await harness.GetConsumerHarness<OrderDepositFormFaultConsumerHeader>()
			.Consumed.Any<Fault<OrderDepositFormMessage>>(x => x.Exception is null));
		logger.AssertLoggedOnce(LogLevel.Information, $"OrderId:{message.OrderId}");
		faultLogger.AssertLoggedOnce(LogLevel.Error, $"OrderId:{message.OrderId}");
	}

	[Fact]
	public Task Group_Notification_Is_Logged()
		=> AssertNotificationAsync<NotificationGroupConsumerHeader>(NotificationType.Group);

	[Fact]
	public Task Personal_Notification_Is_Logged()
		=> AssertNotificationAsync<NotificationPersonalConsumerHeader>(NotificationType.Personal);

	[Fact]
	public Task Public_Notification_Is_Logged()
		=> AssertNotificationAsync<NotificationPublicConsumerHeader>(NotificationType.Public);

	private static async Task AssertNotificationAsync<TConsumer>(NotificationType type)
		where TConsumer : class, IConsumer<NotificationMessage>
	{
		var logger = Substitute.For<ILogger<TConsumer>>();
		await using var provider = CreateProvider(services => services.AddSingleton(logger), x => x.AddConsumer<TConsumer>());
		var harness = await provider.StartTestHarness();
		var message = new NotificationMessage
		{
			Id = Guid.NewGuid(),
			Sender = "system",
			Region = "tw",
			Group = "vip",
			User = "amy",
			Type = type,
			Medium = NotificationMedium.Line,
			Message = "hi"
		};

		await harness.Bus.Publish(message);

		Assert.True(await harness.GetConsumerHarness<TConsumer>().Consumed.Any<NotificationMessage>(x => x.Exception is null));
		logger.AssertLoggedOnce(
			LogLevel.Information,
			$"Id:{message.Id}", "Sender:system", "Region:tw", "Group:vip", "User:amy", $"Type:{type}", "Medium:Line", "Message:hi");
	}

	private static ServiceProvider CreateProvider(
		Action<IServiceCollection> configureServices,
		Action<IBusRegistrationConfigurator> configureBus)
	{
		var services = new ServiceCollection()
			.AddSingleton<TimeProvider>(new FixedTimeProvider())
			.AddMassTransitTestHarness(configureBus);
		configureServices(services);

		return services.BuildServiceProvider(validateScopes: true);
	}
}
