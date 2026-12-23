namespace GHLearning.MassTransitRabbitMQSample.FaultMessage;

public record OrderDepositFormMessage
{
	public Guid OrderId { get; set; }
}
