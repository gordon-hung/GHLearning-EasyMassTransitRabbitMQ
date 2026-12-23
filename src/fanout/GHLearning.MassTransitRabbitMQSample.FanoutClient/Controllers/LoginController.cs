using GHLearning.MassTransitRabbitMQSample.FanoutClient.ViewModels;
using GHLearning.MassTransitRabbitMQSample.FanoutMessage;
using MassTransit;
using Microsoft.AspNetCore.Mvc;

namespace GHLearning.MassTransitRabbitMQSample.FanoutClient.Controllers;

[Route("api/[controller]")]
[ApiController]
public class LoginController(
	IBus bus,
	TimeProvider timeProvider) : ControllerBase
{
	[HttpPost()]
	public Task LoginAsync(
		[FromBody] LoginViewModel source)
		=> bus.Publish(
			message: new LoginMessage
			{
				Id = Guid.CreateVersion7(timeProvider.GetUtcNow()),
				User = source.User
			});
}
