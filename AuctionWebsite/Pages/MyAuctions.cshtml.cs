using AuctionWebsite.Database;
using AuctionWebsite.Pages.Shared;
using AuctionWebsite.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AuctionWebsite.Pages
{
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
		public void OnGet()
        {
			int userId = _userService.GetCurrentUserSession().Id;
			Auctions = _services.GetAllByUserId(userId, CategoryId);
			Auctions = Auctions;
		}
    }
}
