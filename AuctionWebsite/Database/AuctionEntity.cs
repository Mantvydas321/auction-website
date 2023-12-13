namespace AuctionWebsite.Database;

public class AuctionEntity
{
    public int? Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required DateTime EndTime { get; set; }
    public required decimal ReservePrice { get; set; }
    public required AuctionStatus Status { get; set; }

    public required int UserId { get; set; }
    public UserEntity? User { get; set; }

    public int? WinnerId { get; set; }
    public UserEntity? Winner { get; set; }

    public required int CategoryId { get; set; }
    public CategoryEntity? Category { get; set; }

    public List<BidEntity> Bids { get; set; } = new List<BidEntity>();
    public List<ImageEntity> Images { get; set; } = new List<ImageEntity>();

    public decimal? MaxBid
    {
        get
        {
            if (Bids == null || Bids.Count == 0)
            {
                return null;
            }

            return Bids.Max(e => e.Amount);
        }
    }
}