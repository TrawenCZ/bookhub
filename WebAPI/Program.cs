using Microsoft.OpenApi.Models;
using WebShared.Configurations;
using WebShared.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.SetupCommonLogic("WebAPI");

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "BookHub API", Version = "v1" });

    // Configure Swagger to accept a static token
    c.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Description =
                $"Enter the API key as follows: Bearer {builder.Configuration.GetSection("Auth").GetValue<string>("Token")}",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
        }
    );

    c.AddSecurityRequirement(
        new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer",
                    },
                },
                []
            },
        }
    );
});

var app = builder.Build();

app.Use(next =>
    context =>
    {
        context.Request.EnableBuffering();
        return next(context);
    }
);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.SetupCommonLogic();

app.UseMiddleware<AuthMiddleware>();

app.MapControllers();

app.Run();
