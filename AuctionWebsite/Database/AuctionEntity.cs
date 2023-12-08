namespace AuctionWebsite.Database;

public class AuctionEntity : AuctionEntityConfig
{
	public int Id { get; set; }
	public string? Title { get; set; }
	public int Category { get; set; }
	public string? Description { get; set; }
	public DateTime EndTime { get; set; }
	public decimal ReservePrice { get; set; }
	public int UserId { get; set; }
	public UserEntity? User { get; set; }
	public List<BidEntity> Bids { get; set; } = new List<BidEntity>();
	public List<ImageEntity> Images { get; set; } = new List<ImageEntity>();
	public int? WinnerId { get; set; } 
	public UserEntity? Winner { get; set; }
	public AuctionStatus Status { get; set; }
	public decimal? MaxBid {
		get {
			if ( Bids == null || Bids.Count == 0)
			{
				return null;
			}
			return Bids.Max(e => e.Amount); 
		}
	}
}
