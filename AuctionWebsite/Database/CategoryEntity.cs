namespace AuctionWebsite.Database;

public class CategoryEntity
{
	public int? Id {  get; set; }
	public required string Name { get; set; }

	public List<AuctionEntity> Auctions { get; set; } = new List<AuctionEntity>();
}
