using GHLearning.MassTransitRabbitMQSample.DirectMessage;
using GHLearning.MassTransitRabbitMQSample.DirectServer.ConsumerHeaders;
using MassTransit;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace GHLearning.MassTransitRabbitMQSample.Tests;

/// <summary>
/// 訂單各狀態的 consumer。in-memory transport 不依 routing key 分流，會讓狀態流轉無限循環，故直接呼叫 consumer。
/// </summary>
public class OrderConsumerTests
{
	private readonly IBus _bus = Substitute.For<IBus>();
	private readonly FixedTimeProvider _timeProvider = new();

	[Fact]
	public Task Pending_Moves_Order_To_Processing()
		=> AssertMovesAsync<OrderPendingConsumerHeader>(x => new(x, _timeProvider, _bus), OrderStatus.Pending, OrderStatus.Processing);

	[Fact]
	public Task Processing_Moves_Order_To_Shipped()
		=> AssertMovesAsync<OrderProcessingConsumerHeader>(x => new(x, _timeProvider, _bus), OrderStatus.Processing, OrderStatus.Shipped);

	[Fact]
	public Task Shipped_Moves_Order_To_Delivered()
		=> AssertMovesAsync<OrderShippedConsumerHeader>(x => new(x, _timeProvider, _bus), OrderStatus.Shipped, OrderStatus.Delivered);

	[Fact]
	public Task Delivered_Moves_Order_To_Completed()
		=> AssertMovesAsync<OrderDeliveredConsumerHeader>(x => new(x, _timeProvider, _bus), OrderStatus.Delivered, OrderStatus.Completed);

	[Fact]
	public Task Completed_Is_The_Final_Status()
		=> AssertMovesAsync<OrderCompletedConsumerHeader>(x => new(x, _timeProvider), OrderStatus.Completed, null);

	private async Task AssertMovesAsync<TConsumer>(
		Func<ILogger<TConsumer>, TConsumer> createConsumer,
		OrderStatus status,
		OrderStatus? next)
		where TConsumer : IConsumer<OrderMessage>
	{
		var logger = Substitute.For<ILogger<TConsumer>>();
		var id = Guid.NewGuid();
		var context = Substitute.For<ConsumeContext<OrderMessage>>();
		context.Message.Returns(new OrderMessage { Id = id, Status = status });

		await createConsumer(logger).Consume(context);

		logger.AssertLoggedOnce(LogLevel.Information, $"Id:{id}", $"Status:{status}");
		if (next is null)
		{
			Assert.Empty(_bus.ReceivedCalls());
		}
		else
		{
			await _bus.Received(1).Publish(new OrderMessage { Id = id, Status = next.Value }, Arg.Any<CancellationToken>());
		}
	}
}
