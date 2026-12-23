using RabbitMQ.Client;

namespace GHLearning.MassTransitRabbitMQSample.ServiceDefaults;
public interface IRabbitMQConnectionFactory
{
	bool Add(string name, IConnection connection);
	IConnection? Get(string name);
}
