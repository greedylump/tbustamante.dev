using Microsoft.AspNetCore.DataProtection;
using TBustamante.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

if (!builder.Environment.IsDevelopment())
{
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(
            new DirectoryInfo("/var/lib/tbustamante/DataProtection-Keys"));
}

builder.Services.AddOptions<TBustamante.Web.Models.PortfolioOptions>()
    .Bind(builder.Configuration.GetSection("Portfolio"))
    .ValidateDataAnnotations()
    .Validate(
        opts => Uri.TryCreate(opts.GitHubUrl, UriKind.Absolute, out var github)
                && (github.Scheme == Uri.UriSchemeHttp || github.Scheme == Uri.UriSchemeHttps),
        "GitHubUrl must be an absolute http(s) URL.")
    .Validate(
        opts => Uri.TryCreate(opts.LinkedInUrl, UriKind.Absolute, out var linkedIn)
                && (linkedIn.Scheme == Uri.UriSchemeHttp || linkedIn.Scheme == Uri.UriSchemeHttps),
        "LinkedInUrl must be an absolute http(s) URL.")
    .ValidateOnStart();

builder.Services.AddSingleton<IPortfolioDataService, MockPortfolioDataService>();
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    context.Response.Headers["X-Frame-Options"] = "SAMEORIGIN";

    await next();
});

app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();