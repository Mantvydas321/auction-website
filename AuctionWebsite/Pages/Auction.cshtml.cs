using AuctionWebsite.Database;
using AuctionWebsite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.ComponentModel.DataAnnotations;

namespace AuctionWebsite.Pages;

public class AuctionModel : PageModel
{
	private ILogger<AuctionModel> _logger;
	private readonly IAuctionServices _services;
	private readonly IBidService _bidService;
	private readonly IUserService _userService;
	[BindProperty(SupportsGet = true)]
	public int? Id { get; set; }
	[BindProperty]
	public AuctionEntity? Auction { get; set; }
	[BindProperty]
	[Required]
	public decimal Amount { get; set; }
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
	}

	public IActionResult OnPost()
	{
		Auction = _services.GetById((int)Id);
		if (!ModelState.IsValid)
		{
			_logger.LogError("invalid");
			foreach (var error in ModelState.Values)
			{
				foreach (var item in error.Errors)
				{
					_logger.LogInformation(item.ErrorMessage);
				}
			}
		}
		if (Id == null)
		{
			return BadRequest();
		}
		if(Amount < Auction.ReservePrice)
		{
			ModelState.AddModelError("Amount", "Bid is smaller than reserved price");
			return Page();
		}
		if (Auction.MaxBid > Amount)
		{
			ModelState.AddModelError("Amount", "Bid is smaller than highest bid");
			return Page();
		}
		int userId = _userService.GetCurrentUserSession().Id;
		_bidService.Create(Amount, (int)Id, userId);
		return Page();

	}
}
