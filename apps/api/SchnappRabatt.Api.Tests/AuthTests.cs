using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Web;

namespace SchnappRabatt.Api.Tests;

[Collection(nameof(PostgresCollection))]
public class AuthTests(PostgresFixture db)
{
    const string Password = "Geheim123!";
    static string NewEmail() => $"{Guid.NewGuid():N}@example.com";

    static Task<HttpResponseMessage> Register(HttpClient c, string email, string password = Password) =>
        c.PostAsJsonAsync("/register", new { email, password });

    static Task<HttpResponseMessage> Login(HttpClient c, string email, string password = Password) =>
        c.PostAsJsonAsync("/login?useCookies=true", new { email, password });

    [Fact]
    public async Task Register_confirm_login_session_logout()
    {
        await using var api = new ApiFactory(db.ConnectionString);
        var c = api.Client();
        var email = NewEmail();

        Assert.Equal(HttpStatusCode.OK, (await Register(c, email)).StatusCode);

        // Not confirmed yet: sign-in is refused.
        var refused = await Login(c, email);
        Assert.Equal(HttpStatusCode.Unauthorized, refused.StatusCode);
        Assert.Contains("NotAllowed", await refused.Content.ReadAsStringAsync());

        // The email links to the web page, which forwards the same query to /confirmEmail.
        var link = Assert.Single(api.Email.Sent, m => m.To == email).Link;
        Assert.Equal("https://schnapprabatt.de/bestaetigen", link.GetLeftPart(UriPartial.Path));
        Assert.Equal(HttpStatusCode.OK, (await c.GetAsync("/confirmEmail" + link.Query)).StatusCode);

        Assert.Equal(HttpStatusCode.OK, (await Login(c, email)).StatusCode);
        var info = await c.GetFromJsonAsync<JsonElement>("/manage/info");
        Assert.Equal(email, info.GetProperty("email").GetString());

        Assert.Equal(HttpStatusCode.NoContent, (await c.PostAsync("/logout", null)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await c.GetAsync("/manage/info")).StatusCode);
    }

    [Fact]
    public async Task Duplicate_email_gets_a_german_error()
    {
        await using var api = new ApiFactory(db.ConnectionString);
        var c = api.Client();
        var email = NewEmail();
        await Register(c, email);

        var again = await Register(c, email);
        Assert.Equal(HttpStatusCode.BadRequest, again.StatusCode);
        Assert.Contains("bereits registriert", await again.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Forgot_and_reset_password()
    {
        await using var api = new ApiFactory(db.ConnectionString);
        var c = api.Client();
        var email = NewEmail();
        await Register(c, email);
        await c.GetAsync("/confirmEmail" + api.Email.Sent.Single().Link.Query);

        Assert.Equal(HttpStatusCode.OK, (await c.PostAsJsonAsync("/forgotPassword", new { email })).StatusCode);
        var link = api.Email.Sent.Last().Link;
        Assert.Equal("https://schnapprabatt.de/passwort-zuruecksetzen", link.GetLeftPart(UriPartial.Path));
        var code = HttpUtility.ParseQueryString(link.Query)["code"];
        var reset = await c.PostAsJsonAsync("/resetPassword", new { email, resetCode = code, newPassword = "Neu-Geheim456!" });
        Assert.Equal(HttpStatusCode.OK, reset.StatusCode);

        Assert.Equal(HttpStatusCode.Unauthorized, (await Login(c, email)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await Login(c, email, "Neu-Geheim456!")).StatusCode);
    }

    [Fact]
    public async Task Sixth_registration_within_an_hour_is_rejected()
    {
        await using var api = new ApiFactory(db.ConnectionString);
        var c = api.Client();
        for (var i = 0; i < 5; i++) Assert.Equal(HttpStatusCode.OK, (await Register(c, NewEmail())).StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, (await Register(c, NewEmail())).StatusCode);
    }
}
