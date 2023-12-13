using Microsoft.EntityFrameworkCore;
using Polly.Retry;
using Polly;

namespace AuctionWebsite.Database;

public class DatabaseContextSeed
{
	private readonly DatabaseContext _context;
	private readonly ILogger<DatabaseContextSeed> _logger;

	public DatabaseContextSeed(DatabaseContext context, ILogger<DatabaseContextSeed> logger)
	{
		_context = context;
		_logger = logger;
	}

	public static async Task SeedAsync(IServiceProvider services)
	{
		using var scope = services.CreateScope();
		var context = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
		var logger = services.GetRequiredService<ILogger<DatabaseContextSeed>>();

		var seeder = new DatabaseContextSeed(context, logger);

		var policy = seeder.RetryPolicy();
		await policy.ExecuteAsync(seeder.TrySeedAsync);
	}

	private async Task TrySeedAsync()
	{
		_logger.LogInformation("Migrating database");
		await _context.Database.MigrateAsync();

		if (_context.Categories.Any())
			return;

		_context.Categories.Add(new CategoryEntity() { Name = "Cars" });
		_context.Categories.Add(new CategoryEntity() { Name = "Furniture" });
		_context.Categories.Add(new CategoryEntity() { Name = "Equipment for cars" });
		_context.Categories.Add(new CategoryEntity() { Name = "Boats and motorbikes" });
		_context.Categories.Add(new CategoryEntity() { Name = "Clothing" });
		_context.Categories.Add(new CategoryEntity() { Name = "Accessories" });
		_context.Categories.Add(new CategoryEntity() { Name = "Mobile phones" });
		await _context.SaveChangesAsync();
	}

	private AsyncRetryPolicy RetryPolicy()
	{
		return Policy.Handle<Exception>().WaitAndRetryAsync(
			retryCount: 3,
			sleepDurationProvider: count => TimeSpan.FromSeconds(Math.Pow(2, count)),
			onRetry: OnRetry
		);
	}

	private void OnRetry(Exception exception, TimeSpan timeSpan, int retry, Context ctx)
	{
		_logger.LogWarning(
			exception,
			"Database migration or seeding failed on attempt {Retry} of {RetryCount}, sleeping for {TimeSpan}",
			retry,
			3,
			timeSpan
		);
	}
}
