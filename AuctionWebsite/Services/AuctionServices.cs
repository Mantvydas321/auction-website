using AuctionWebsite.Database;
using Microsoft.EntityFrameworkCore;

namespace AuctionWebsite.Services;

public class AuctionServices : IAuctionServices
{
	private readonly DatabaseContext _context;

	public AuctionServices(DatabaseContext context)
	{
		_context = context;
	}

	public void Create(string title, int category, string description, DateTime endtime, decimal ReservePrice)
	{
		AuctionEntity entity = new AuctionEntity();
		entity.Title = title;
		entity.Category = category;
		entity.Description = description;
		entity.EndTime = endtime;
		entity.ReservePrice = ReservePrice;
		_context.Auctions.Add(entity);
		_context.SaveChanges();
	}

	public List<AuctionEntity> GetAll() 
	{ 
		return _context.Auctions.ToList();
	}
}
