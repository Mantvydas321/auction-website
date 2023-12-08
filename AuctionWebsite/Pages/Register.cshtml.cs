using AuctionWebsite.Database;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using AuctionWebsite.Services;
using System.ComponentModel.DataAnnotations;

namespace AuctionWebsite.Pages;

public class RegisterModel : PageModel
{
	private readonly IUserService _service;

	public RegisterModel(IUserService service)
	{
		_service = service;
	}

	[BindProperty]
	[Required]
	public string Username { get; set; }

	[BindProperty]
	[Required]
	public string Password { get; set; }

	[BindProperty]
	[Required]
	public string Name { get; set; }

	[BindProperty]
	[Required]
	public string Email { get; set; }

	[BindProperty]
	[Required]
	public string PhoneNumber { get; set; }

	public async Task<IActionResult> OnPostAsync()
	{
		if(!ModelState.IsValid)
		{
			return BadRequest();
		}
		UserEntity user = _service.CreateUser(Username, Password, Name, Email, PhoneNumber);

		await _service.Login(user);
		return Redirect("/");
	}
}
