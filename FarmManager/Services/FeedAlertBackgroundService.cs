namespace FarmManager.Services
{
    public class FeedAlertBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _services;

        public FeedAlertBackgroundService(IServiceProvider services)
        {
            _services = services;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _services.CreateScope())
                {
                    var feedAlertService = scope.ServiceProvider.GetRequiredService<IFeedAlertService>();
                    await feedAlertService.CheckFeedLevelsAndAlert();
                }

                await Task.Delay(TimeSpan.FromHours(24), stoppingToken); // Check once a day
            }
        }
    }
}
