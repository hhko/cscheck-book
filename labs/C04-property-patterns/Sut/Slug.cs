using System.Text;

namespace CsCheckBook.C04.Sut;

/// <summary>URL 슬러그: ASCII 영숫자는 소문자로 남기고, 나머지 연속 구간은 '-' 하나로 바꾸며, 앞뒤 '-'는 지웁니다.</summary>
public static class Slug
{
    public static string Of(string text)
    {
        StringBuilder sb = new(text.Length);
        var pendingDash = false;
        foreach (var c in text)
        {
            if (char.IsAsciiLetterOrDigit(c))
            {
                if (pendingDash && sb.Length > 0) sb.Append('-');
                pendingDash = false;
                sb.Append(char.ToLowerInvariant(c));
            }
            else pendingDash = true;
        }
        return sb.ToString();
    }
}
