using AuctionWebsite.Database;
using Microsoft.EntityFrameworkCore;

namespace AuctionWebsite.Services;

public class BidService : IBidService
{
	private readonly DatabaseContext _context;

	public BidService(DatabaseContext context)
	{
		_context = context;
	}
	public void Create(decimal amount, int auctionId, int userId)
	{
		BidEntity entity = new BidEntity();
		entity.Amount = amount;
		entity.AuctionId = auctionId;
		entity.UserId = userId;
		_context.Bids.Add(entity);
		_context.SaveChanges();
	}
}
