using Microsoft.AspNetCore.Identity;

namespace SchnappRabatt.Api.Features.Auth;

public static class AuthEndpoints
{
    // Endpoints that send an email: rate limited per IP so bots cannot use us to spam inboxes.
    public static readonly string[] MailingPaths = ["/register", "/resendConfirmationEmail", "/forgotPassword"];

    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var auth = app.MapGroup("").WithTags("Auth");
        auth.MapIdentityApi<User>();

        // MapIdentityApi has no logout; the web app's session lives in the Identity cookie.
        auth.MapPost("/logout", async (SignInManager<User> signIn) =>
        {
            await signIn.SignOutAsync();
            return TypedResults.NoContent();
        }).RequireAuthorization();

        return app;
    }
}
