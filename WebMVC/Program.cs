using System.ComponentModel;
using SixLabors.ImageSharp.Web.Caching;
using SixLabors.ImageSharp.Web.DependencyInjection;
using WebMVC;
using WebMVC.Helpers;
using WebShared.Configurations;

var builder = WebApplication.CreateBuilder(args);

TypeDescriptor.AddAttributes(
    typeof(List<int>),
    new TypeConverterAttribute(typeof(StringToListIntTypeConverter))
);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.SetupCommonLogic("WebMVC");

builder
    .Services.AddImageSharp()
    .Configure<PhysicalFileSystemCacheOptions>(options => options.CacheFolder = "cache");
builder.Services.AddImageSharp(options =>
{
    options.BrowserMaxAge = TimeSpan.FromDays(7);
    options.CacheMaxAge = TimeSpan.FromDays(365);
});

builder.Services.RegisterMapsterConfiguration();

builder.Services.AddServerSideBlazor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseImageSharp();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();

app.SetupCommonLogic();

app.MapControllerRoute(
    name: "Admin",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapBlazorHub();

app.Run();
