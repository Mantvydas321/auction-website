using AuctionWebsite.Database;

namespace AuctionWebsite.Services;

public interface IUserService
{
	public string Pepper { get; }
	public UserEntity? GetUserByUsername(string username);
	public UserEntity? GetUserById(int id);
	public UserEntity CreateUser(string username, string password, string name, string email, string phoneNumber);
	public UserEntity? GetCurrentUser();
	public bool IsUserLoggedIn();
	public Task Login(UserEntity user);
	public UserSession? GetCurrentUserSession();
}
