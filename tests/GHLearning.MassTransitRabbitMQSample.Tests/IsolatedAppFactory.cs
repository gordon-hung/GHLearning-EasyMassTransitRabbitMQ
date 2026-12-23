using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace GHLearning.MassTransitRabbitMQSample.Tests;

/// <summary>
/// 以記憶體內 TestServer 啟動指定的應用程式，且不連線到任何外部服務。
/// </summary>
/// <typeparam name="TEntryPoint">目標應用程式組件內的任一型別（各專案都有 Program，故改用 InfoController 區分）。</typeparam>
public sealed class IsolatedAppFactory<TEntryPoint>(
	Action<IServiceCollection>? configureServices = null) : WebApplicationFactory<TEntryPoint>
	where TEntryPoint : class
{
	protected override void ConfigureWebHost(IWebHostBuilder builder)
	{
		// .invalid 為保留網域（RFC 2606），永遠無法解析；即使誤觸連線也不會碰到實際服務
		builder.UseSetting("ConnectionStrings:RabbitMQ", "amqp://guest:guest@rabbitmq.invalid:5672/");
		builder.UseSetting("OtelExporterOtlpEndpoint", "http://otel.invalid:4317/");

		builder.ConfigureTestServices(services =>
		{
			// 移除會主動對外連線的背景服務（MassTransit bus、OpenTelemetry exporter），只保留 Web 主機本身
			var hostedServices = services
				.Where(x => x.ServiceType == typeof(IHostedService)
					&& x.ImplementationType?.Name != "GenericWebHostService")
				.ToArray();
			foreach (var hostedService in hostedServices)
			{
				services.Remove(hostedService);
			}

			configureServices?.Invoke(services);
		});
	}
}
