using AuctionWebsite.Database;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace AuctionWebsite.Services;

public class AuctionServices : IAuctionServices
{
	private readonly DatabaseContext _context;
	private readonly ILogger<AuctionServices> _logger;

	public AuctionServices(DatabaseContext context, ILogger<AuctionServices> logger)
	{
		_context = context;
		_logger = logger;
	}

	public AuctionEntity? GetById(int id)
	{
		return _context.Auctions
			.AsNoTracking()
			.AsSplitQuery()
			.Include(e => e.User)
			.Include(e => e.Winner)
			.Include(e => e.Images)
			.Include(e => e.Category)
			.Include(e => e.Bids!)
			.ThenInclude(e => e.User)
			.FirstOrDefault(a => a.Id == id);
	}

	public AuctionEntity Create(string title, int categoryId, string description, DateTime endtime, decimal reservePrice, int userId, List<byte[]> images)
	{
		AuctionEntity entity = new AuctionEntity()
		{
			Title = title,
			CategoryId = categoryId,
			Description = description,
			EndTime = endtime,
			ReservePrice = reservePrice,
			UserId = userId,
			Status = AuctionStatus.InProgress,
		};
		_context.Auctions.Add(entity);
		_context.SaveChanges();
		if (entity.Id == null)
			throw new NullReferenceException(nameof(entity.Id));
		
		foreach (var image in images)
		{
			ImageEntity imageEntity = new ImageEntity()
			{
				Image = image,
				UserId = userId,
				AuctionId = (int)entity.Id,
			};

			entity.Images!.Add(imageEntity);
		}
		_context.SaveChanges();
		_logger.LogInformation("images actionService{}", images.Count);
		return entity;
	}

	public List<AuctionEntity> GetAll(int? categoryId)
	{
		var query = _context.Auctions
			.AsNoTracking()
			.AsSplitQuery()
			.Include(e => e.User)
			.Include(e => e.Winner)
			.Include(e => e.Bids)
			.Include(e => e.Images)
			.Include(e => e.Category)
			.AsQueryable();

		if (categoryId != null)
		{
			query = query.Where(e => e.CategoryId == categoryId);
		}

		return query.ToList();
	}

	public List<AuctionEntity> GetAllByUserId(int userId, int? categoryId)
	{
		var query = _context.Auctions
			.AsNoTracking()
			.AsSplitQuery()
			.Include(e => e.User)
			.Include(e => e.Bids)
			.Include(e => e.Images)
			.Include(e => e.Category)
			.Where(e => e.UserId == userId)
			.AsQueryable();

		if (categoryId != null)
		{
			query = query.Where(e => e.CategoryId == categoryId);
		}

		return query.ToList();

	}

	public ImageEntity? GetImageById(int id)
	{
		return _context.Image
			.AsNoTracking()
			.AsSplitQuery()
			.FirstOrDefault(a => a.Id == id);
	}

	public async Task UpdateCompletedAuctions()
	{
		var now = DateTime.Now;
		var auctions = _context.Auctions
		   .AsSplitQuery()
		   .Include(e => e.Bids)
		   .Where(e => e.EndTime < now && e.Status == AuctionStatus.InProgress)
		   .ToList();

		foreach (var auction in auctions) 
		{
			BidEntity? highestBid = auction.Bids.MaxBy(b => b.Amount);
			if (highestBid != null) 
			{ 
				auction.WinnerId = highestBid.UserId;
				auction.Winner = highestBid.User;
			}
			auction.Status = AuctionStatus.Completed;
			await _context.SaveChangesAsync();
		}
	}

	public List<AuctionEntity> GetAllByWinnerId(int winnerId)
	{
		return _context.Auctions
			.AsNoTracking()
			.AsSplitQuery()
			.Include(e => e.User)
			.Include(e => e.Winner)
			.Include(e => e.Bids)
			.Include(e => e.Images)
			.Include(e => e.Category)
			.Where(e => e.WinnerId  == winnerId)
			.ToList();
	}

	public List<CategoryEntity> GetAllCategories()
	{
		return _context.Categories
			.AsNoTracking()
			.AsSplitQuery()
			.ToList();
		
	}
}
