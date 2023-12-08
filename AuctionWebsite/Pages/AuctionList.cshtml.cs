using AuctionWebsite.Database;
using AuctionWebsite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AuctionWebsite.Pages;

public class AuctionListModel : PageModel
{
	private readonly ILogger<AuctionListModel> _logger;
	private readonly IAuctionServices _services;
	public Dictionary<int, string> CategoriesDict { get { return Categories.All; } }
	public List<AuctionEntity> Auctions { get; set; }
	public AuctionListModel(ILogger<AuctionListModel> logger, IAuctionServices services)
	{
		_logger = logger;
		_services = services;
	}

	public void OnGet()
	{
		Auctions = _services.GetAll();
	}
}