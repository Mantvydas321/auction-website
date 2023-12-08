namespace AuctionWebsite.Database;

public class ImageEntity : ImageEntityConfig
{
	public int Id { get; set; }
	public byte[]? Image { get; set; }
	public int UserId { get; set; }
	public int AuctionId { get; set; }
	public AuctionEntity Auction { get; set; }
	public UserEntity User { get; set; }
}
