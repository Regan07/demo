using System.Threading.Tasks;
using System;

namespace Avalia.Urdal.API.Helpers
{
    public static class RetryHelper
    {
        public static async Task ExecuteAsync(Func<Task> action, int maxRetries = 3, int initialDelayMs = 1000, Func<Exception, bool>? retryCondition = null, Action<Exception, int>? onRetry = null)
        {
            int retryCount = 0;
            int delay = initialDelayMs;

            while (true)
            {
                try
                {
                    await action();
                    return;
                }
                catch (Exception ex)
                {
                    retryCount++;

                    if (retryCount > maxRetries || (retryCondition != null && !retryCondition(ex)))
                    {
                        throw;
                    }

                    onRetry?.Invoke(ex, retryCount);

                    await Task.Delay(delay);
                    delay *= 2; // Exponential backoff
                }
            }
        }

        public static async Task<T> ExecuteAsync<T>(Func<Task<T>> action, int maxRetries = 3, int initialDelayMs = 1000, Func<Exception, bool>? retryCondition = null, Action<Exception, int>? onRetry = null)
        {
            int retryCount = 0;
            int delay = initialDelayMs;

            while (true)
            {
                try
                {
                    return await action();
                }
                catch (Exception ex)
                {
                    retryCount++;

                    if (retryCount > maxRetries || (retryCondition != null && !retryCondition(ex)))
                    {
                        throw;
                    }

                    onRetry?.Invoke(ex, retryCount);

                    await Task.Delay(delay);
                    delay *= 2;
                }
            }
        }
    }
}
