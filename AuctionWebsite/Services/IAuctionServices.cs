using AuctionWebsite.Database;

namespace AuctionWebsite.Services
{
	public interface IAuctionServices
	{
		public void Create(string title, int category, string description, DateTime endtime, decimal ReservePrice);
		public List<AuctionEntity> GetAll();
	}
}
