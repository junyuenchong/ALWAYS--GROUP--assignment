namespace Application.Common;

public static class StringExtensions
{
    // Trim spaces so "alice " still matches login username
    public static string NormalizeUsername(this string username) => username.Trim();
}
