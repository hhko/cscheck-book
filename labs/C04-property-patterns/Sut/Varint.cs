namespace CsCheckBook.C04.Sut;

/// <summary>부호 없는 정수를 7비트씩 끊어 쓰는 가변 길이 인코딩(LEB128)입니다.</summary>
public static class Varint
{
    public static byte[] Encode(ulong value)
    {
        List<byte> bytes = [];
        while (value >= 0x80)
        {
            bytes.Add((byte)(value | 0x80));
            value >>= 7;
        }
        bytes.Add((byte)value);
        return [.. bytes];
    }

    public static ulong Decode(ReadOnlySpan<byte> bytes, out int read)
    {
        ulong value = 0;
        var shift = 0;
        read = 0;
        while (true)
        {
            var b = bytes[read++];
            value |= (ulong)(b & 0x7F) << shift;
            if (b < 0x80) return value;
            shift += 7;
        }
    }
}
