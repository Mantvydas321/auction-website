using AuctionWebsite.Database;
using AuctionWebsite.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DatabaseContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<IAuctionServices, AuctionServices>();
builder.Services.AddTransient<IUserService, UserService>();
builder.Services.AddTransient<IBidService, BidService>();
builder.Services.AddHostedService<AuctionBackgroundService>();


// Add Authentication
builder.Services
	.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
	.AddCookie(opts =>
	{
		opts.LoginPath = "/login";
		opts.LogoutPath = "/logout";
		opts.AccessDeniedPath = "/access-denied";
	});

builder.Services.AddRazorPages(opts => {
	opts.Conventions.AuthorizePage("/newauction");
	opts.Conventions.AuthorizePage("/myauctions");
	opts.Conventions.AllowAnonymousToPage("/login");
	opts.Conventions.AllowAnonymousToPage("/logout");
	opts.Conventions.AllowAnonymousToPage("/access-denied");
	opts.Conventions.AllowAnonymousToPage("/");
	opts.Conventions.AllowAnonymousToPage("/register");
});
var app = builder.Build();

// Create and migrate database
using (var serviceScope = app.Services.CreateScope())
{
	var context = serviceScope.ServiceProvider.GetRequiredService<DatabaseContext>();
	context.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapRazorPages();

app.Run();
