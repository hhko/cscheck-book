namespace CsCheckBook.C04.Sut;

/// <summary>같은 바이트가 이어지는 구간을 (개수, 값) 쌍으로 줄입니다. 개수는 1~255이고 더 긴 구간은 나눕니다.</summary>
public static class RunLength
{
    public static byte[] Encode(ReadOnlySpan<byte> data)
    {
        List<byte> output = [];
        var i = 0;
        while (i < data.Length)
        {
            var value = data[i];
            var count = 1;
            while (i + count < data.Length && data[i + count] == value && count < byte.MaxValue) count++;
            output.Add((byte)count);
            output.Add(value);
            i += count;
        }
        return [.. output];
    }

    public static byte[] Decode(ReadOnlySpan<byte> encoded)
    {
        List<byte> output = [];
        for (var i = 0; i + 1 < encoded.Length; i += 2)
            for (var k = 0; k < encoded[i]; k++) output.Add(encoded[i + 1]);
        return [.. output];
    }
}

/// <summary>구간 길이를 나누지 않고 byte로 바꿉니다. 255개를 넘는 구간은 개수가 돕니다.</summary>
public static class RunLengthBug1
{
    public static byte[] Encode(ReadOnlySpan<byte> data)
    {
        List<byte> output = [];
        var i = 0;
        while (i < data.Length)
        {
            var value = data[i];
            var count = 1;
            while (i + count < data.Length && data[i + count] == value) count++;
            output.Add((byte)count);
            output.Add(value);
            i += count;
        }
        return [.. output];
    }

    public static byte[] Decode(ReadOnlySpan<byte> encoded) => RunLength.Decode(encoded);
}
