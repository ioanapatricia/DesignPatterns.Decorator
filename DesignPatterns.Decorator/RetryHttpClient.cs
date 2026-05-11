namespace DesignPatterns.Decorator
{
    public class RetryHttpClient : HttpClientDecorator
    {
        private readonly int _maxAttempts;

        public RetryHttpClient(IHttpClient inner, int maxAttempts = 3) : base(inner)
            => _maxAttempts = maxAttempts;

        public override async Task<string> GetAsync(string url)
        {
            for (int attempt = 1; attempt <= _maxAttempts; attempt++)
            {
                try { return await _inner.GetAsync(url); }
                catch when (attempt < _maxAttempts)
                {
                    Console.WriteLine($"Retry attempt {attempt} failed, retrying...");
                    await Task.Delay(100 * attempt);
                }
            }
            throw new Exception("All retries failed");
        }
    }
}
