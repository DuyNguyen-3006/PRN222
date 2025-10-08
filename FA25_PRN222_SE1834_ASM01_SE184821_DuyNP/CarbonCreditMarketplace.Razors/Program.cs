using CarbonCreditMarketplace.Razors.DuyNP.Hubs;
using CarbonCreditMarketplace.Repositories.DuyNP.Data;
using CarbonCreditMarketplace.Repositories.DuyNP.Repositories;
using CarbonCreditMarketplace.Services.DuyNP.Interfaces;
using CarbonCreditMarketplace.Services.DuyNP.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();


builder.Services.AddScoped<ProjectDuyNpRepository>();
builder.Services.AddScoped<IProjectDuyNpService, ProjectDuyNpService>();

// Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.AccessDeniedPath = "/Account/Forbidden";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(15);
        options.LoginPath = "/Account/Login";
    });

builder.Services.AddSignalR();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});


var app = builder.Build();

// Configure pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages().RequireAuthorization();
app.MapHub<CarbonCreditMarketplaceHub>("/CarbonCreditMarketplaceHub");

app.Run();
