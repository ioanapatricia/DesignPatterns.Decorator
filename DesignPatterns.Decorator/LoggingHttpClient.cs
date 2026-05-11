using System.Diagnostics;

namespace DesignPatterns.Decorator
{
    public class LoggingHttpClient : HttpClientDecorator
    {
        public LoggingHttpClient(IHttpClient inner) : base(inner) { }

        public override async Task<string> GetAsync(string url)
        {
            Console.WriteLine($"GET {url}");
            var sw = Stopwatch.StartNew();
            var result = await _inner.GetAsync(url);
            Console.WriteLine($"Completed in {sw.ElapsedMilliseconds}ms");
            return result;
        }
    }
}
