using DesignPatterns.Decorator;

IHttpClient client = new BasicHttpClient();
client = new RetryHttpClient(client);
client = new CachingHttpClient(client);
client = new LoggingHttpClient(client);

var data = await client.GetAsync("http://localhost:5035/api/sample");
