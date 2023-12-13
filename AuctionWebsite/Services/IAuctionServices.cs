using AuctionWebsite.Database;

namespace AuctionWebsite.Services;

public interface IAuctionServices
{
	public AuctionEntity Create(string title, int category, string description, DateTime endtime, decimal reservePrice, int userId, List<byte[]> images);
	public List<AuctionEntity> GetAll(int? categoryId);
	public AuctionEntity? GetById(int id);
	public List<AuctionEntity> GetAllByUserId(int userId, int? categoryId);
	public ImageEntity? GetImageById(int id);
	public Task UpdateCompletedAuctions();
	public List<AuctionEntity> GetAllByWinnerId(int winnerId);
	public List<CategoryEntity> GetAllCategories();
}
