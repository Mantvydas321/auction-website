using AuctionWebsite.Pages.Shared;
using AuctionWebsite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;

namespace AuctionWebsite.Pages;

public class WonAuctionsModel : _AuctionListModel
{
	private readonly IAuctionServices _services;
	[FromQuery(Name = "CategoryId")]
	public override int? CategoryId { get; set; }

	public WonAuctionsModel(IAuctionServices services)
	{
		_services = services;
	}

	public void OnGet()
    {
		Auctions = _services.GetAll(CategoryId);
	}
}