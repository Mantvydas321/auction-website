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


	public NewAuctionModel(ILogger<NewAuctionModel> logger, IAuctionServices auctionServices, IUserService userService)
	{
		_logger = logger;
		_auctionServices = auctionServices;
		_userService = userService;
	}

	[BindProperty]
	[Required]
	public string? Title { get; set; }

	[BindProperty]
	[Required]
	public int? Category { get; set; }

	[BindProperty]
	[Required]
	public string? Description { get; set; }

	[BindProperty]
	[Required]
	public DateTime? EndTime { get; set; }

	[BindProperty]
	[Required]
	public decimal? ReservePrice { get; set; }

	[BindProperty]
	public List<IFormFile>? Images { get; set; }

	public List<CategoryEntity> Categories { get; set; }

	public void OnGet()
	{
		Categories = _auctionServices.GetAllCategories();
	}

	public async Task<IActionResult> OnPostAsync()
	{
		Categories = _auctionServices.GetAllCategories();
		if (!ModelState.IsValid)
		{
			return Page();
		}

		var user = _userService.GetCurrentUserSession();
		if (user == null)
		{
			return BadRequest();
		}
		
		if (Title == null || Category == null || Description == null || EndTime == null || ReservePrice == null || Images == null)
		{
			return BadRequest();
		}
		
		List<byte[]> imageList = new List<byte[]>();
		foreach (var image in Images)
		{
			MemoryStream stream = new MemoryStream();
			await image.CopyToAsync(stream);
			byte[] imageData = stream.ToArray();
			imageList.Add(imageData);
		}
		
		var auction = _auctionServices.Create(Title, (int)Category, Description, (DateTime)EndTime, (decimal)ReservePrice, user.Id, imageList);
		return Redirect("/auction/" + auction.Id);
	}
}
