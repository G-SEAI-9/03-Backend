namespace MyApp;

public static class StringTools
{
    // s.plit("").reversen().join("")
    // "abc" → ['c', 'b', 'a'] (char[]) → "cba"
    public static string Reverse(string s) => new([.. s.Reverse()]);

    public static bool IsPalindrome(string s) =>
        string.Equals(s, Reverse(s), StringComparison.OrdinalIgnoreCase);
}
