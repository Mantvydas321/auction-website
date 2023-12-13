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

    public WonAuctionsModel(IAuctionServices services, IUserService userService)
    {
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

        Auctions = _services.GetAllByWinnerId(user.Id);
        Categories = _services.GetAllCategories();
        return Page();
    }
}