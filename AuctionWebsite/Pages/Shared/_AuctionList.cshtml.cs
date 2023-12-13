using AuctionWebsite.Database;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AuctionWebsite.Pages.Shared;

public class _AuctionListModel : PageModel
{
	public List<CategoryEntity> Categories { get; set; }

	public List<AuctionEntity> Auctions { get; set; }

	public virtual int? CategoryId { get; set; }
}
