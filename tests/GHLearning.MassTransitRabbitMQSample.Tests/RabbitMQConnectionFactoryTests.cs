using GHLearning.MassTransitRabbitMQSample.ServiceDefaults;
using GHLearning.MassTransitRabbitMQSample.ServiceDefaults.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using RabbitMQ.Client;

namespace GHLearning.MassTransitRabbitMQSample.Tests;

public class RabbitMQConnectionFactoryTests
{
	private readonly IRabbitMQConnectionFactory _factory = new ServiceCollection()
		.AddServiceDefaults()
		.BuildServiceProvider()
		.GetRequiredService<IRabbitMQConnectionFactory>();

	[Fact]
	public void Get_Returns_Null_When_Name_Is_Unknown()
		=> Assert.Null(_factory.Get("health"));

	[Fact]
	public void Add_Keeps_First_Connection_For_Same_Name()
	{
		var first = Substitute.For<IConnection>();

		Assert.True(_factory.Add("health", first));
		Assert.False(_factory.Add("health", Substitute.For<IConnection>()));
		Assert.Same(first, _factory.Get("health"));
	}
}
