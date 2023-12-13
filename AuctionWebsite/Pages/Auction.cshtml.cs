using AuctionWebsite.Database;
using AuctionWebsite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AuctionWebsite.Pages;

public class AuctionModel : PageModel
{
    private readonly ILogger<AuctionModel> _logger;
    private readonly IAuctionServices _services;
    private readonly IBidService _bidService;
    private readonly IUserService _userService;

    [BindProperty(SupportsGet = true)]
    public int? Id { get; set; }

    public AuctionEntity? Auction { get; set; }

    [BindProperty]
    [Required]
    public decimal? Amount { get; set; }

    public UserSession? UserSession { get; set; }

    public AuctionModel(IAuctionServices services, ILogger<AuctionModel> logger, IUserService userService, IBidService bidService)
    {
        _services = services;
        _logger = logger;
        _userService = userService;
        _bidService = bidService;
    }

    public void OnGet()
    {
        Auction = _services.GetById((int)Id);
        UserSession = _userService.GetCurrentUserSession();
    }

    public IActionResult OnPost()
    {
        Auction = _services.GetById((int)Id);
		UserSession = _userService.GetCurrentUserSession();
		if (!ModelState.IsValid)
        {
            foreach(var error in ModelState)
            {
                if (error.Value.Errors.Any())
                {
                    _logger.LogInformation("Error {} {}", error.Key, error.Value.Errors.First().ErrorMessage);
                }
            }
            return Page();
        }

        var user = _userService.GetCurrentUserSession();
        if (Id == null || Amount == null || user == null || Auction == null)
        {
            return BadRequest();
        }

        if (Amount < Auction.ReservePrice)
        {
            ModelState.AddModelError("Amount", "Bid is smaller than reserved price");
            return Page();
        }

        if (Auction.MaxBid > Amount)
        {
            ModelState.AddModelError("Amount", "Bid is smaller than highest bid");
            return Page();
        }

        if (Auction.EndTime < DateTime.Now)
        {
            ModelState.AddModelError("Time", "Auction ended, you cannot bid.");
            return Page();
        }

        _bidService.Create((decimal)Amount, (int)Id, user.Id);
        Auction = _services.GetById((int)Id);
        return Page();
    }
}