using System.Threading.RateLimiting;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SchnappRabatt.Api.Data;
using SchnappRabatt.Api.Email;
using SchnappRabatt.Api.Features.Auth;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o => o.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddDataProtection().PersistKeysToDbContext<AppDbContext>().SetApplicationName("SchnappRabatt");

builder.Services.AddAuthorization();
builder.Services
    .AddIdentityApiEndpoints<User>(o =>
    {
        o.User.RequireUniqueEmail = true;
        o.SignIn.RequireConfirmedEmail = true;
        // Password rules and lockout (5 failures → 5 minutes) are Identity's defaults on purpose; see README.
    })
    .AddErrorDescriber<GermanIdentityErrorDescriber>()
    .AddEntityFrameworkStores<AppDbContext>();
builder.Services.ConfigureApplicationCookie(o =>
{
    o.Cookie.Name = "schnapprabatt.session";
    o.Cookie.SameSite = SameSiteMode.Lax;
    // Next talks to the API over plain HTTP inside the network, so "same as request" would drop Secure in production.
    o.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
});

builder.Services.AddOptions<SmtpOptions>().BindConfiguration("Smtp").ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddOptions<WebOptions>().BindConfiguration("Web").ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddTransient<IEmailSender<User>, IdentityEmails>();
builder.Services.AddTransient<IMailer, SmtpMailer>();

builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor;
    o.ForwardLimit = null;
    // shortcut: trusts X-Forwarded-For from anyone, safe only while the API has no public domain and Next is its only caller; when api.schnapprabatt.de goes live, restrict this to the reverse proxy's network.
    o.KnownIPNetworks.Clear();
    o.KnownProxies.Clear();
});

builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
        AuthEndpoints.MailingPaths.Contains(ctx.Request.Path.Value, StringComparer.OrdinalIgnoreCase)
            ? RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromHours(1) })
            : RateLimitPartition.GetNoLimiter(""));
});

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseForwardedHeaders();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapHealthChecks("/health");
app.MapAuthEndpoints();

app.Run();
