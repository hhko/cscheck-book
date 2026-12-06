namespace CsCheckBook.Tools.Core;

internal static class Hashing
{
    public static string Sha256(byte[] bytes) => Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData(bytes));
    public static string Sha256(string text) => Sha256(System.Text.Encoding.UTF8.GetBytes(TextFile.Normalize(text)));
    public static string FileSha256(string path) => Sha256(File.ReadAllText(path));
}
