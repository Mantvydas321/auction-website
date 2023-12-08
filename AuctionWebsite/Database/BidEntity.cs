namespace AuctionWebsite.Database;

public class BidEntity 
{
	public int Id { get; set; }
	public decimal Amount { get; set; }
	public int AuctionId { get; set; }
	public int UserId { get; set; }
	public AuctionEntity? Auction { get; set; }
	public UserEntity? User { get; set; }
}
