namespace AuctionWebsite.Services;

public interface IBidService
{
	public void Create(decimal amount, int auctionId, int userId);
}
