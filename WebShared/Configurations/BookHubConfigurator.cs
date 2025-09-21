using BusinessLayer.Services;
using BusinessLayer.Services.Interfaces;
using DataAccessLayer.Data;
using DataAccessLayer.Entities;
using Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Serilog;
using Serilog.Filters;
using WebShared.Helpers;
using WebShared.Middlewares;

namespace WebShared.Configurations;

public static class BookHubConfigurator
{
    public static void SetupCommonLogic(this WebApplicationBuilder builder, string appNameTag)
    {
        // Single instance of shared builder configuration
        builder.Services.AddSingleton(builder.Configuration);

        // Loading configuration from environment variables
        builder.Configuration.AddEnvironmentVariables();

        // Database
        builder.Services.AddDbContextFactory<BookHubDbContext>(options =>
        {
            options
                .UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
                .UseLazyLoadingProxies();
        });

        // Static image location config load
        builder.Services.Configure<ImageSettings>(
            builder.Configuration.GetSection("ImageSettings")
        );

        // Automapper
        builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

        // Unit of Work
        builder.Services.AddScoped<IUnitOfWork>(provider =>
        {
            var dbContext = provider.GetRequiredService<BookHubDbContext>();
            var imageSettings = provider.GetRequiredService<IOptions<ImageSettings>>().Value;
            var imagesFolderPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                imageSettings.ImageFolderPath
            );
            return new UnitOfWork(dbContext, imagesFolderPath);
        });

        // Services
        builder.Services.AddScoped<IBookService, BookService>();
        builder.Services.AddScoped<IUserService, UserService>();
        builder.Services.AddScoped<IOrderService, OrderService>();
        builder.Services.AddScoped<ICartService, CartService>();
        builder.Services.AddScoped<IImageService, ImageService>();
        builder.Services.AddScoped<IGenreService, GenreService>();
        builder.Services.AddScoped<IAuthorService, AuthorService>();
        builder.Services.AddScoped<IWishlistService, WishlistService>();
        builder.Services.AddScoped<IRatingService, RatingService>();
        builder.Services.AddScoped<IPublisherService, PublisherService>();
        builder.Services.AddScoped<IGiftCardService, GiftCardService>();
        builder.Services.AddScoped<ISearchService, SearchService>();

        // Add Identity
        builder
            .Services.AddIdentity<LocalIdentityUser, IdentityRole>()
            .AddEntityFrameworkStores<BookHubDbContext>()
            .AddDefaultTokenProviders();

        // Configure Identity options for password policy
        builder.Services.Configure<IdentityOptions>(options =>
        {
            // Password settings
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequireUppercase = true;
            options.Password.RequiredLength = 6;
            options.Password.RequiredUniqueChars = 1;
            options.Password.RequireDigit = true;
        });

        // Configure the application cookie settings.
        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Account/Login";
        });

        // Add logger and its own database connection
        Log.Logger = new LoggerConfiguration()
            .Enrich.WithProperty("Application", appNameTag)
            .WriteTo.Console(
                outputTemplate: "[{Application}|{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}"
            )
            .WriteTo.Logger(lc =>
                lc.Filter.ByIncludingOnly(Matching.FromSource<RequestLoggingMiddleware>())
                    .WriteTo.MongoDB(
                        builder.Configuration.GetConnectionString("MongoDB-Logs")!,
                        collectionName: "logs"
                    )
            )
            .CreateLogger();

        // Add Serilog
        builder.Host.UseSerilog();
    }

    public static void SetupCommonLogic(this WebApplication app)
    {
        // Use redirection to HTTPS when request is received at HTTP
        app.UseHttpsRedirection();

        // Use Authorization features of ASP.NET
        app.UseAuthorization();

        // Log requests received at API endpoints
        app.UseWhen(
            context => context.Request.Path.StartsWithSegments("/api"),
            appBuilder =>
            {
                appBuilder.UseMiddleware<AuditLogMiddleware>();
            }
        );

        // Add middleware pipeline for incoming requests
        app.UseMiddleware<RequestTimingMiddleware>();
        app.UseMiddleware<JsonXmlSwitchingMiddleware>();
        app.UseMiddleware<RequestLoggingMiddleware>();

        // Applying migrations on startup
        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<BookHubDbContext>();
            db.Database.Migrate();
        }

        IdentityInitializer.CreateRoles(app.Services.CreateScope().ServiceProvider).Wait();
    }
}
