using AuctionWebsite.Pages.Shared;
using AuctionWebsite.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuctionWebsite.Pages;

public class MyAuctionsModel : _AuctionListModel
{
	private readonly ILogger<MyAuctionsModel> _logger;
	private readonly IAuctionServices _services;
	private readonly IUserService _userService;

	[FromQuery(Name = "CategoryId")]
	public override int? CategoryId { get; set; }
		
	public MyAuctionsModel(ILogger<MyAuctionsModel> logger, IAuctionServices services, IUserService userService)
	{
		_logger = logger;
		_services = services;
		_userService = userService;
	}
	public IActionResult OnGet()
	{
		var user = _userService.GetCurrentUserSession();
		if (user == null)
		{
			return BadRequest();
		}
		
		Auctions = _services.GetAllByUserId(user.Id, CategoryId);
		Categories = _services.GetAllCategories();
		return Page();
	}
}