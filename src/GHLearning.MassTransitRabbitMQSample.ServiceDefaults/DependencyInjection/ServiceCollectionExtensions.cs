using Microsoft.Extensions.DependencyInjection;

namespace GHLearning.MassTransitRabbitMQSample.ServiceDefaults.DependencyInjection;
public static class ServiceCollectionExtensions
{
	public static IServiceCollection AddServiceDefaults(this IServiceCollection services)
		=> services.AddSingleton<IRabbitMQConnectionFactory, RabbitMQConnectionFactory>();
}
