namespace GHLearning.MassTransitRabbitMQSample.DirectMessage;

public record OrderMessage
{
	public OrderStatus Status { get; set; }
	public Guid Id { get; set; }
}
