using GHLearning.MassTransitRabbitMQSample.FanoutMessage;
using MassTransit;

namespace GHLearning.MassTransitRabbitMQSample.FanoutServer.ConsumerHeaders;

public class LoginAlertConsumerHeader(
	ILogger<LoginAlertConsumerHeader> logger,
	TimeProvider timeProvider) : IConsumer<LoginMessage>
{
	public Task Consume(ConsumeContext<LoginMessage> context)
	{
		logger.LogInformation("""
			LogAt:{logAt}
			Id:{id}
			User:{user}
			""",
			timeProvider.GetUtcNow(),
			context.Message.Id,
			context.Message.User);

		return Task.CompletedTask;
	}
}
