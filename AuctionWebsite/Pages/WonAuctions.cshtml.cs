using AuctionWebsite.Pages.Shared;
using AuctionWebsite.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuctionWebsite.Pages;

public class WonAuctionsModel : _AuctionListModel
{
	private readonly IAuctionServices _services;
	private readonly IUserService _userService;
	[FromQuery(Name = "CategoryId")]
	public override int? CategoryId { get; set; }

	public WonAuctionsModel(IAuctionServices services)
	{
		_services = services;
	}

	public void OnGet()
    {
		int userId = _userService.GetCurrentUserSession().Id;
		Auctions = _services.GetAllByWinnerId(userId);

	}
}