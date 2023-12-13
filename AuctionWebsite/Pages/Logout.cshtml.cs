using AuctionWebsite.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AuctionWebsite.Pages;

public class LogoutModel : PageModel
{
    private IUserService _userService;

    public LogoutModel(IUserService userService)
    {
        _userService = userService;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (_userService.IsUserLoggedIn())
        {
            await HttpContext.SignOutAsync();
            return Redirect("/logout");
        }

        return Page();
    }
}