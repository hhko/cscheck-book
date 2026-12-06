using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CsCheckBook.Tools.Core;

internal static class Json
{
    public static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static string Serialize<T>(T value) => JsonSerializer.Serialize(value, Options) + "\n";

    public static T Load<T>(string path) =>
        File.Exists(path)
            ? JsonSerializer.Deserialize<T>(File.ReadAllText(path), Options) ?? throw new ToolException("JSON을 읽지 못했습니다: " + path)
            : throw new ToolException("파일이 없습니다: " + Repo.Rel(path));
}
