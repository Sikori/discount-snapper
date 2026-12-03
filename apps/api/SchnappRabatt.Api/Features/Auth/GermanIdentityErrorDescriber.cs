using Microsoft.AspNetCore.Identity;

namespace SchnappRabatt.Api.Features.Auth;

// German texts for the validation errors register/reset return; codes stay English for clients to branch on.
public class GermanIdentityErrorDescriber : IdentityErrorDescriber
{
    static IdentityError E(string code, string text) => new() { Code = code, Description = text };

    public override IdentityError DefaultError() => E(nameof(DefaultError), "Ein unbekannter Fehler ist aufgetreten.");
    public override IdentityError InvalidToken() => E(nameof(InvalidToken), "Der Link ist ungültig oder abgelaufen.");
    public override IdentityError InvalidEmail(string? email) => E(nameof(InvalidEmail), $"„{email}“ ist keine gültige E-Mail-Adresse.");
    public override IdentityError InvalidUserName(string? userName) => E(nameof(InvalidUserName), $"„{userName}“ ist keine gültige E-Mail-Adresse.");
    // Identity uses the email as user name, so a taken email surfaces as either error.
    public override IdentityError DuplicateEmail(string email) => E(nameof(DuplicateEmail), "Diese E-Mail-Adresse ist bereits registriert.");
    public override IdentityError DuplicateUserName(string userName) => E(nameof(DuplicateUserName), "Diese E-Mail-Adresse ist bereits registriert.");
    public override IdentityError PasswordMismatch() => E(nameof(PasswordMismatch), "Das Passwort ist falsch.");
    public override IdentityError PasswordTooShort(int length) => E(nameof(PasswordTooShort), $"Das Passwort muss mindestens {length} Zeichen lang sein.");
    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) => E(nameof(PasswordRequiresUniqueChars), $"Das Passwort muss mindestens {uniqueChars} verschiedene Zeichen enthalten.");
    public override IdentityError PasswordRequiresNonAlphanumeric() => E(nameof(PasswordRequiresNonAlphanumeric), "Das Passwort muss mindestens ein Sonderzeichen enthalten.");
    public override IdentityError PasswordRequiresDigit() => E(nameof(PasswordRequiresDigit), "Das Passwort muss mindestens eine Ziffer enthalten.");
    public override IdentityError PasswordRequiresLower() => E(nameof(PasswordRequiresLower), "Das Passwort muss mindestens einen Kleinbuchstaben enthalten.");
    public override IdentityError PasswordRequiresUpper() => E(nameof(PasswordRequiresUpper), "Das Passwort muss mindestens einen Großbuchstaben enthalten.");
}
