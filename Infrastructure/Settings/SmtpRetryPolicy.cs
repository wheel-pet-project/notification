using FluentEmail.Core.Models;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Contrib.WaitAndRetry;
using Polly.Retry;

namespace Infrastructure.Settings;

public class SmtpRetryPolicy(ILogger<SmtpRetryPolicy> logger)
{
    public readonly AsyncRetryPolicy<SendResponse> Policy = 
        Polly.Policy.HandleResult<SendResponse>(x => x.Successful == false)
            .WaitAndRetryAsync(Backoff.DecorrelatedJitterBackoffV2(
                    medianFirstRetryDelay: TimeSpan.FromSeconds(1), 
                    retryCount: 3, 
                    fastFirst: true), 
                onRetry: (_, time, retryCount, _) => logger.LogWarning(
                    "Retrying sent email after: {time}, reattempt number: {attemptCount}", time, retryCount));
    
    public async Task<SendResponse> ExecuteAsync(Func<Task<SendResponse>> action) => 
        await Policy.ExecuteAsync(action.Invoke);
}