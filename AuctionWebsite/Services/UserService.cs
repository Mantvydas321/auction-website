using AuctionWebsite.Database;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace AuctionWebsite.Services;

public class UserService : IUserService
{
	private readonly DatabaseContext _context;
	private readonly string _pepper;
	private readonly IHttpContextAccessor _contextAccessor;

	public UserService(DatabaseContext context, IConfiguration configuration, IHttpContextAccessor contextAccessor)
	{
		_context = context;
		_pepper = configuration["DatabasePepper"];
		_contextAccessor = contextAccessor;
	}
	public string Pepper => _pepper;

	public UserEntity? GetCurrentUser()
	{
		ClaimsPrincipal? user = _contextAccessor.HttpContext?.User;
		if (user == null) return null;

		string? nameIdentifier = user.Claims.FirstOrDefault(e => e.Type == ClaimTypes.NameIdentifier)?.Value;
		if (nameIdentifier == null) return null;

		if (!int.TryParse(nameIdentifier, out var id))
		{
			return null;
		}

		return GetUserById(id);
	}
	public async Task Login(UserEntity user)
	{
		var claims = new List<Claim>()
		{
			new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
			new Claim(ClaimTypes.Name, user.Username!),
			new Claim(ClaimTypes.GivenName, user.Name!),
			new Claim(ClaimTypes.Email, user.Email!)
		};

		var claimsIdentity = new ClaimsIdentity(claims, "Cookie");

		await _contextAccessor.HttpContext!.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));
	}
	public UserSession? GetCurrentUserSession()
	{
		ClaimsPrincipal? user = _contextAccessor.HttpContext?.User;
		if (user == null) return null;
		if (user.Identity?.IsAuthenticated != true) return null;

		string nameIdentifier = user.Claims.First(e => e.Type == ClaimTypes.NameIdentifier).Value;
		string username = user.Claims.First(e => e.Type == ClaimTypes.Name).Value;
		string givenName = user.Claims.First(e => e.Type == ClaimTypes.GivenName).Value;
		string email = user.Claims.First(e => e.Type == ClaimTypes.Email).Value;


		return new UserSession()
		{
			Id = int.Parse(nameIdentifier),
			Username = username,
			Name = givenName,
			Email = email,
		};
	}
	public UserEntity? GetUserByUsername(string username)
	{
		return _context.Users
			.FirstOrDefault(e => e.Username == username);
	}
	public UserEntity? GetUserById(int id)
	{
		return _context.Users
			.FirstOrDefault(e => e.Id == id);
	}

	public UserEntity CreateUser(string username, string password, string name, string email, string phoneNumber)
	{
		UserEntity user = new UserEntity(username, password, _pepper, name, email, phoneNumber);
		_context.Users.Add(user);
		_context.SaveChanges();

		return GetUserByUsername(username)!;
	}

	public bool IsUserLoggedIn()
	{
		return _contextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
	}
}
