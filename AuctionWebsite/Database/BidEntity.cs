namespace AuctionWebsite.Database;

public class BidEntity 
{
	public int? Id { get; set; }
	
	public required decimal Amount { get; set; }
	
	public required int AuctionId { get; set; }
	public AuctionEntity? Auction { get; set; }

	public required int UserId { get; set; }
	public UserEntity? User { get; set; }
}
