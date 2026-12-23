using Microsoft.Extensions.Logging;
using NSubstitute;

namespace GHLearning.MassTransitRabbitMQSample.Tests;

/// <summary>固定時間，讓以時間產生的 Id 與 log 可預期。</summary>
internal sealed class FixedTimeProvider : TimeProvider
{
	public static readonly DateTimeOffset Now = new(2025, 1, 2, 3, 4, 5, TimeSpan.Zero);

	public override DateTimeOffset GetUtcNow() => Now;
}

internal static class TestSupport
{
	/// <summary>驗證 Id 為以 <see cref="FixedTimeProvider.Now"/> 產生的 UUID v7（前 48 bits 為 Unix 毫秒）。</summary>
	public static void AssertCreatedAtFixedTime(Guid id)
	{
		Assert.Equal(7, id.Version);
		Assert.Equal(FixedTimeProvider.Now.ToUnixTimeMilliseconds(), Convert.ToInt64(id.ToString("N")[..12], 16));
	}

	/// <summary>驗證 logger 只寫入一筆指定層級的 log，且內容包含所有指定文字。</summary>
	public static void AssertLoggedOnce(this ILogger logger, LogLevel level, params string[] expected)
	{
		var call = Assert.Single(logger.ReceivedCalls(), x => x.GetMethodInfo().Name == nameof(ILogger.Log));
		var arguments = call.GetArguments();
		Assert.Equal(level, arguments[0]);
		var message = arguments[2]!.ToString()!;
		Assert.All(expected, x => Assert.Contains(x, message, StringComparison.Ordinal));
	}
}
