public static class UserSession
{
    public static string Token { get; private set; }
    public static string Email { get; private set; }
    public static string DisplayName { get; private set; }

    public static bool IsAuthenticated => !string.IsNullOrEmpty(Token);

    public static void Begin(string token, string email, string displayName)
    {
        Token = token;
        Email = email;
        DisplayName = displayName;
    }

    public static void Clear()
    {
        Token = null;
        Email = null;
        DisplayName = null;
    }
}