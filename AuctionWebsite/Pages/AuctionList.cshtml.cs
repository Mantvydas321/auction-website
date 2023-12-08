using AuctionWebsite.Database;
using AuctionWebsite.Pages.Shared;
using AuctionWebsite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AuctionWebsite.Pages;

public class AuctionListModel : _AuctionListModel
{
	private readonly ILogger<AuctionListModel> _logger;
	private readonly IAuctionServices _services;
	
	[FromQuery(Name = "CategoryId")]
	public override int? CategoryId { get; set; }
	
	public AuctionListModel(ILogger<AuctionListModel> logger, IAuctionServices services)
	{
		_logger = logger;
		_services = services;
	}

	public void OnGet()
	{
		Auctions = _services.GetAll(CategoryId);
	}
}