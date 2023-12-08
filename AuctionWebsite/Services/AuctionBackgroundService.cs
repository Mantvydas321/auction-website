using Microsoft.IdentityModel.Tokens;

namespace AuctionWebsite.Services;

public class AuctionBackgroundService : BackgroundService
{
	private readonly ILogger<AuctionBackgroundService> _logger;
	private readonly IServiceProvider _serviceProvider;

	public AuctionBackgroundService(ILogger<AuctionBackgroundService> logger, IServiceProvider services)
	{
		_logger = logger;
		_serviceProvider = services;
	}

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		_logger.LogInformation("Timed Hosted Service running.");	

		using PeriodicTimer timer = new(TimeSpan.FromSeconds(10));

		try
		{
			while (await timer.WaitForNextTickAsync(stoppingToken))
			{
				using (var scope = _serviceProvider.CreateScope())
				{
					await DoWork(scope.ServiceProvider);
				}
			}
		}
		catch (OperationCanceledException)
		{
			_logger.LogInformation("Timed Hosted Service is stopping.");
		}
	}
	private async Task DoWork(IServiceProvider services)
	{
		var auctionService = services.GetRequiredService<IAuctionServices>();
		await auctionService.UpdateCompletedAuctions();
	}
}
