using System;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace LinkValidatorApi.Services
{
    public class LinkValidator
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(5)
        };

        public async Task ValidateLinksAsync(
            IEnumerable<LinkValidatorApi.Models.Link> links,
            Func<LinkValidatorApi.Models.Link, Task> updateCallback,
            int parallelism = 100)
        {
            var throttler = new SemaphoreSlim(parallelism);
            var tasks = new ConcurrentBag<Task>();

            foreach (var link in links)
            {
                await throttler.WaitAsync();

                tasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        (link.Status, link.FailureReason) = await ValidateSingleLinkAsync(link.Links);
                        link.LastValidatedAt = DateTime.UtcNow;
                        await updateCallback(link);
                    }
                    finally
                    {
                        throttler.Release();
                    }
                }));
            }

            await Task.WhenAll(tasks);
        }

        private async Task<(string Status, string? Reason)> ValidateSingleLinkAsync(string url)
        {
            try
            {
                var response = await _httpClient.GetAsync(url);
                return response.IsSuccessStatusCode
                    ? ("valid", null)
                    : ("broken", $"{(int)response.StatusCode} {response.ReasonPhrase}");
            }
            catch (TaskCanceledException)
            {
                return ("broken", "Timeout");
            }
            catch (HttpRequestException ex)
            {
                return ("broken", ex.Message);
            }
            catch (Exception ex)
            {
                return ("broken", ex.GetType().Name);
            }
        }
    }
}
