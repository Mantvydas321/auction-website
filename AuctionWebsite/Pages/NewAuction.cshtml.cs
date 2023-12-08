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
	private IUserService _userService;
	public Dictionary<int, string> CategoriesDict { get { return Categories.All; } }

	public NewAuctionModel(ILogger<NewAuctionModel> logger, IAuctionServices auctionServices, IUserService userService)
	{
		_logger = logger;
		_auctionServices = auctionServices;
		_userService = userService;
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

	[BindProperty]
	[Required]
	public List<IFormFile> Images { get; set; }

	public async Task OnPostAsync()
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
		List<byte[]> imageList = new List<byte[]>();
		foreach (var image in Images)
		{
			MemoryStream stream = new MemoryStream();
			await image.CopyToAsync(stream);
			byte[] imageData = stream.ToArray();
			imageList.Add(imageData);
		}
		_logger.LogInformation("images newAuction {}", Images.Count);
		int userId = _userService.GetCurrentUserSession().Id;
		_auctionServices.Create(Title, Category, Description, EndTime, ReservePrice, userId, imageList);
	}
}
