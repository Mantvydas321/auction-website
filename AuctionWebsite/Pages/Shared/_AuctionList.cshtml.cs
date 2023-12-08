using AuctionWebsite.Database;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AuctionWebsite.Pages.Shared;

public class _AuctionListModel : PageModel
{
	public Dictionary<int, string> CategoriesDict { get { return Categories.All; } }

	public List<AuctionEntity> Auctions { get; set; }

	public virtual int? CategoryId { get; set; }
}
