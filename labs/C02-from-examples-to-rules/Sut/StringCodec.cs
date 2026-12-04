using System.Text;

namespace CsCheckBook.C02.Sut;

/// <summary>줄바꿈을 \n으로, 백슬래시를 \\로 바꾸어 한 줄 문자열로 인코딩합니다.</summary>
public static class StringCodec
{
    public static string Encode(string text)
    {
        StringBuilder sb = new(text.Length);
        foreach (var c in text)
            _ = c switch
            {
                '\\' => sb.Append(@"\\"),
                '\n' => sb.Append(@"\n"),
                _ => sb.Append(c),
            };
        return sb.ToString();
    }

    public static string Decode(string encoded)
    {
        StringBuilder sb = new(encoded.Length);
        for (var i = 0; i < encoded.Length; i++)
        {
            if (encoded[i] != '\\') { sb.Append(encoded[i]); continue; }
            if (++i == encoded.Length) throw new FormatException("이스케이프 문자 뒤에 글자가 없습니다.");
            sb.Append(encoded[i] switch
            {
                'n' => '\n',
                '\\' => '\\',
                var other => throw new FormatException(@"알 수 없는 이스케이프: \" + other),
            });
        }
        return sb.ToString();
    }
}

/// <summary>줄바꿈만 이스케이프하고 백슬래시 자체는 그대로 둡니다.</summary>
public static class StringCodecBug1
{
    public static string Encode(string text) => text.Replace("\n", @"\n", StringComparison.Ordinal);

    public static string Decode(string encoded) => StringCodec.Decode(encoded);
}
