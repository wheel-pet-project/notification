using FluentEmail.Core.Models;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Contrib.WaitAndRetry;
using Polly.Retry;

namespace Infrastructure.Settings;

public class SmtpRetryPolicy(ILogger<SmtpRetryPolicy> logger)
{
    private readonly AsyncRetryPolicy<SendResponse> _policy =
        Policy.HandleResult<SendResponse>(x => x.Successful == false)
            .WaitAndRetryAsync(Backoff.DecorrelatedJitterBackoffV2(
                    TimeSpan.FromSeconds(1),
                    3,
                    fastFirst: true),
                (_, time, retryCount, _) => logger.LogWarning(
                    "Retrying sent email after: {time}, reattempt number: {attemptCount}", time, retryCount));

    public async Task<SendResponse> ExecuteAsync(Func<Task<SendResponse>> action)
    {
        return await _policy.ExecuteAsync(action.Invoke);
    }
}