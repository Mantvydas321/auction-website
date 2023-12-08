using AuctionWebsite.Database;
using AuctionWebsite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace AuctionWebsite.Pages;

public class NewAuctionModel : PageModel
{
	private ILogger<NewAuctionModel> _logger;
	private IAuctionServices _auctionServices;
	public Dictionary<int, string> CategoriesDict { get { return Categories.All; } }

	public NewAuctionModel(ILogger<NewAuctionModel> logger, IAuctionServices auctionServices)
	{
		_logger = logger;
		_auctionServices = auctionServices;
	}
	[BindProperty]
	[Required]
	public string Title { get; set; }
	[BindProperty]
	[Required]
	public int Category { get; set; }
	[BindProperty]
	[Required]
	public string Description { get; set; }
	[BindProperty]
	[Required]
	public DateTime EndTime { get; set; }
	[BindProperty]
	[Required]
	public decimal ReservePrice { get; set; }

	public void OnPost()
	{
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
			return;
		}
		_auctionServices.Create(Title, Category, Description, EndTime, ReservePrice);
	}
}
