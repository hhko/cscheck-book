namespace CsCheckBook.Tools.Core;

/// <summary>간단한 인자 해석: 첫 토큰은 하위 명령, 나머지는 위치 인자와 --옵션.</summary>
internal sealed class Args
{
    internal static readonly HashSet<string> Valued =
    [
        with(StringComparer.Ordinal),
        "version", "from", "to", "chapter", "part", "stage", "level", "results", "promote",
        "out", "tfm", "config", "kind", "id", "files", "log", "target", "trx", "min", "results-dir", "filter", "diff-from",
    ];

    readonly Dictionary<string, string?> _options = [with(StringComparer.Ordinal)];
    public List<string> Positional { get; } = [];

    public Args(IEnumerable<string> tokens)
    {
        var list = tokens.ToList();
        for (var i = 0; i < list.Count; i++)
        {
            var token = list[i];
            if (!token.StartsWith("--", StringComparison.Ordinal)) { Positional.Add(token); continue; }
            var key = token[2..];
            string? value = null;
            var eq = key.IndexOf('=', StringComparison.Ordinal);
            if (eq >= 0) { value = key[(eq + 1)..]; key = key[..eq]; }
            else if (Valued.Contains(key) && i + 1 < list.Count) value = list[++i];
            _options[key] = value;
        }
    }

    public bool Has(string key) => _options.ContainsKey(key);
    public string? Get(string key) => _options.TryGetValue(key, out var v) ? v : null;
    public string Sub(int index = 0) => index < Positional.Count ? Positional[index] : "";

    /// <summary>받지 않는 옵션이 있으면 오류로 끝냅니다. 옵션 이름을 잘못 쓰면 조용히 무시되어 범위가 바뀌는 것을 막습니다.</summary>
    public Args Only(params string[] allowed)
    {
        var unknown = _options.Keys.Where(k => !allowed.Contains(k, StringComparer.Ordinal)).ToList();
        return unknown.Count == 0 ? this
            : throw new ToolException($"받지 않는 옵션입니다: {string.Join(", ", unknown.Select(k => "--" + k))} (받는 옵션: {string.Join(", ", allowed.Select(k => "--" + k))})");
    }
}
