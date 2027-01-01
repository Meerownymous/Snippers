namespace Breaches.SNIP1040_CopiedBody;

public interface ILogin { string Name(string entry); }

public sealed class PasswordLogin : ILogin
{
    public string Name(string entry) =>
        entry.Trim()
            .ToLowerInvariant()
            .Replace(' ', '.')
            .Replace('/', '.')
            .Replace('_', '.');
}

public sealed class CookieLogin : ILogin
{
    public string Name(string cookie)
    {
        return cookie.Trim().ToLowerInvariant().Replace(' ', '.').Replace('/', '.').Replace('_', '.');
    }
}
