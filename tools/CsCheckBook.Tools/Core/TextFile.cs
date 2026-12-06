using System.Text;

namespace CsCheckBook.Tools.Core;

internal static class TextFile
{
    static readonly UTF8Encoding Utf8 = new(false);
    static readonly UTF8Encoding Utf8Bom = new(true);

    public static string Normalize(string s) => s.Replace("\r\n", "\n", StringComparison.Ordinal);

    /// <summary>내용이 다를 때만 쓴다. 바뀌었으면 true.</summary>
    public static bool Write(string path, string content, bool bom = false)
    {
        content = Normalize(content);
        if (File.Exists(path) && Normalize(File.ReadAllText(path)) == content) return false;
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, content, bom ? Utf8Bom : Utf8);
        return true;
    }

    public static bool Same(string path, string content) => File.Exists(path) && Normalize(File.ReadAllText(path)) == Normalize(content);
}
