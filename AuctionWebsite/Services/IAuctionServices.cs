namespace AuctionWebsite.Services
{
	public interface IAuctionServices
	{
		public void Create(string title, int category, string description, DateTime endtime, int ReservePrice);
	}
}
