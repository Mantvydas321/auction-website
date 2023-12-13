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
	[MinLength(8)]
	[MaxLength(16)]
	public string? Username { get; set; }

	[BindProperty]
	[Required]
	[MinLength(8)]
	[MaxLength(16)]
	public string? Password { get; set; }

	[BindProperty]
	[Required]
	[MinLength(1)]
	[MaxLength(50)]
	public string? Name { get; set; }

	[BindProperty]
	[Required]
	[EmailAddress]
	[MaxLength(100)]
	public string? Email { get; set; }

	[BindProperty]
	[Required]
	[MinLength(8)]
	[MaxLength(9)]
	public string? PhoneNumber { get; set; }

	public async Task<IActionResult> OnPostAsync()
	{
		if(!ModelState.IsValid)
		{
			return Page();
		}

		if(Username == null || Password == null || Name == null || Email == null || PhoneNumber == null)
		{
			return BadRequest();
		}
		
		UserEntity user = _service.CreateUser(Username, Password, Name, Email, PhoneNumber);
		await _service.Login(user);
		return Redirect("/");
	}
}
