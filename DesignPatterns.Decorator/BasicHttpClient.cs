namespace DesignPatterns.Decorator
{
    public class BasicHttpClient : IHttpClient
    {
        private readonly HttpClient _client = new();

        public async Task<string> GetAsync(string url)
        {
            var response = await _client.GetAsync(url);
            return await response.Content.ReadAsStringAsync();
        }
    }
}
