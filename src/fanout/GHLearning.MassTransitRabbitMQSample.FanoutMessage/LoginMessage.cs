namespace GHLearning.MassTransitRabbitMQSample.FanoutMessage;

public record LoginMessage
{
	public Guid Id { get; set; }
	public string User { get; set; } = default!;
}
