using TBustamante.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Bind and validate portfolio configuration for site identity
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
    .ValidateOnStart(); ;

builder.Services.AddSingleton<IPortfolioDataService, MockPortfolioDataService>();
builder.Services.AddHttpContextAccessor();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
// Minimal security headers for basic hardening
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
