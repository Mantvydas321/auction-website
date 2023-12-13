using AuctionWebsite.Database;
using AuctionWebsite.Services;
using Microsoft.AspNetCore.Mvc;

namespace AuctionWebsite.Controllers;

[Route("image")]
[ApiController]
public class ImageController : ControllerBase
{
	private readonly ILogger<ImageController> _logger;
	private readonly IAuctionServices _services;

	public ImageController(ILogger<ImageController> logger, IAuctionServices services)
	{
		_logger = logger;
		_services = services;
	}

	[HttpGet("{imageId}")]
	public IActionResult GetImage([FromRoute]int imageId)
	{
		ImageEntity? image = _services.GetImageById(imageId);
		if(image == null)
		{
			return NotFound();
		}
		Response.Headers.CacheControl = "private, max-age=2629746";
		return File(image.Image!, "image/x-png");
	}
}
