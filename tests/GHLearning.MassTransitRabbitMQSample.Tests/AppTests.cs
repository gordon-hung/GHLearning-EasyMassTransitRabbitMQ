using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using GHLearning.MassTransitRabbitMQSample.ServiceDefaults;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using NSubstitute;
using OpenTelemetry.Instrumentation.AspNetCore;
using RabbitMQ.Client;

namespace GHLearning.MassTransitRabbitMQSample.Tests;

/// <summary>每個應用程式都必須通過的共通測試。</summary>
public abstract class AppTests<TEntryPoint> : IDisposable
	where TEntryPoint : class
{
	private readonly IConnection _connection = Substitute.For<IConnection>();
	private readonly IsolatedAppFactory<TEntryPoint> _factory;

	protected AppTests()
	{
		var connectionFactory = Substitute.For<IRabbitMQConnectionFactory>();
		connectionFactory.Get("health").Returns(_connection);
		_factory = new(services => services.Replace(ServiceDescriptor.Singleton(connectionFactory)));
	}

	public void Dispose()
	{
		_factory.Dispose();
		GC.SuppressFinalize(this);
	}

	[Fact]
	public async Task Info_Returns_Host_Information()
	{
		var info = await _factory.CreateClient().GetFromJsonAsync<JsonElement>("/info");

		Assert.Equal(Environment.MachineName, info.GetProperty("machineName").GetString());
		Assert.Equal("Development", info.GetProperty("environment").GetString());
		Assert.Equal(Environment.ProcessorCount, info.GetProperty("processCount").GetInt32());
	}

	[Theory]
	[InlineData("/live")]
	[InlineData("/metrics")]
	[InlineData("/openapi/v1.json")]
	public async Task Endpoint_Returns_Ok(string path)
	{
		using var response = await _factory.CreateClient().GetAsync(path);

		Assert.Equal(HttpStatusCode.OK, response.StatusCode);
	}

	[Fact]
	public async Task Healthz_Is_Unavailable_When_Bus_Is_Not_Started()
	{
		using var response = await _factory.CreateClient().GetAsync("/healthz");

		Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
	}

	[Fact]
	public async Task RabbitMQ_HealthCheck_Is_Healthy_When_Channel_Can_Be_Created()
		=> Assert.Equal(HealthStatus.Healthy, await CheckRabbitMQAsync());

	[Fact]
	public async Task RabbitMQ_HealthCheck_Is_Unhealthy_When_Channel_Cannot_Be_Created()
	{
		_connection
			.CreateChannelAsync(Arg.Any<CreateChannelOptions?>(), Arg.Any<CancellationToken>())
			.Returns(Task.FromException<IChannel>(new InvalidOperationException("closed")));

		Assert.Equal(HealthStatus.Unhealthy, await CheckRabbitMQAsync());
	}

	[Theory]
	[InlineData("/info", true)]
	[InlineData("/swagger/index.html", false)]
	[InlineData("/live", false)]
	[InlineData("/healthz", false)]
	[InlineData("/metrics", false)]
	[InlineData("/favicon.ico", false)]
	[InlineData("/api/events/raw", false)]
	[InlineData("/site.js", false)]
	[InlineData("/_vs/browserLink", false)]
	[InlineData("/openapi/v1.json", false)]
	[InlineData("/scalar/v1", false)]
	public void Tracing_Only_Includes_Business_Requests(string path, bool expected)
	{
		var options = _factory.Services.GetRequiredService<IOptionsMonitor<AspNetCoreTraceInstrumentationOptions>>().CurrentValue;
		var httpContext = new DefaultHttpContext();
		httpContext.Request.Path = path;

		Assert.Equal(expected, options.Filter!(httpContext));
	}

	private async Task<HealthStatus> CheckRabbitMQAsync()
	{
		var report = await _factory.Services.GetRequiredService<HealthCheckService>()
			.CheckHealthAsync(x => x.Name == "rabbitmq");

		return Assert.Single(report.Entries).Value.Status;
	}
}

public class DirectClientAppTests : AppTests<DirectClient.Controllers.InfoController>;

public class DirectServerAppTests : AppTests<DirectServer.Controllers.InfoController>;

public class FanoutClientAppTests : AppTests<FanoutClient.Controllers.InfoController>;

public class FanoutServerAppTests : AppTests<FanoutServer.Controllers.InfoController>;

public class FaultClientAppTests : AppTests<FaultClient.Controllers.InfoController>;

public class FaultServerAppTests : AppTests<FaultServer.Controllers.InfoController>;

public class RequestResponseClientAppTests : AppTests<RequestResponseClient.Controllers.InfoController>;

public class RequestResponseServerAppTests : AppTests<RequestResponseServer.Controllers.InfoController>;

public class TopicClientAppTests : AppTests<TopicClient.Controllers.InfoController>;

public class TopicServerAppTests : AppTests<TopicServer.Controllers.InfoController>;
