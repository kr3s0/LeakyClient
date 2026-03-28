namespace LeakyClient
{
    public class HttpCallerService : BackgroundService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<HttpCallerService> _logger;

        public HttpCallerService(IHttpClientFactory httpClientFactory, ILogger<HttpCallerService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Delay(2000, stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var client = _httpClientFactory.CreateClient("LeakyClient");

                    // Request to a local endpoint that may or may not be running -- the point is to trigger handler creation
                    try
                    {
                        await client.GetAsync("http://localhost:5000/", stoppingToken);
                    }
                    catch
                    {
                        // Ignore.
                    }
                }
                catch (Exception ex)
                {
                    //Ignore.
                }

                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
