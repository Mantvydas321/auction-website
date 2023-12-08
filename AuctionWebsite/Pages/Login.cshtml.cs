using AuctionWebsite.Database;
using AuctionWebsite.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace AuctionWebsite.Pages;

public class LoginModel : PageModel
{
	private readonly IUserService _service;

	[BindProperty]
	[Required]
	public string Username { get; set; }
	[BindProperty]
	[Required]
	public string Password { get; set; }
	public bool LoggedIn { get; set; }
	public LoginModel(IUserService service)
	{
		_service = service;
	}

	public void OnGet()
	{
		LoggedIn = _service.IsUserLoggedIn();
	}

	public async Task<IActionResult> OnPost()
	{
		if (!ModelState.IsValid)
		{
			return BadRequest();
		}

		UserEntity? user = _service.GetUserByUsername(Username);
		if (user == null || !user.ComparePassword(Password, _service.Pepper))
		{
			ModelState.AddModelError("Password", "Username or password is incorrect");
			return Page();
		}

		await _service.Login(user);

		return Redirect("/");
	}
}
