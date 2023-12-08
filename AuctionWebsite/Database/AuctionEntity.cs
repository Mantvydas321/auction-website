namespace AuctionWebsite.Database
{
	public class AuctionEntity : AuctionEntityConfig
	{
		public int Id { get; set; }
		public string? Title { get; set; }
		public int Category { get; set; }
		public string? Description { get; set; }
		public DateTime EndTime { get; set; }
		public decimal ReservePrice { get; set; }
	}
}
