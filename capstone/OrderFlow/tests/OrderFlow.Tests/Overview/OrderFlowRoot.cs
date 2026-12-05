namespace OrderFlow.Tests.Overview;

/// <summary>테스트 실행 폴더에서 위로 올라가 capstone/OrderFlow 폴더(docs/business-rules.md가 있는 곳)를 찾습니다.</summary>
public static class OrderFlowRoot
{
    public static string Path { get; } = Find();

    static string Find()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d is not null; d = d.Parent)
            if (File.Exists(System.IO.Path.Combine(d.FullName, "docs", "business-rules.md"))) return d.FullName;
        throw new DirectoryNotFoundException("docs/business-rules.md를 찾지 못했습니다");
    }

    public static string Read(params string[] parts) => File.ReadAllText(System.IO.Path.Combine([Path, .. parts]));

    /// <summary>규칙서의 "- **BR-###** [Cnn] 문장" 줄입니다.</summary>
    public static IReadOnlyList<(string Id, string Chapter, string Text)> Rules() =>
    [
        .. Read("docs", "business-rules.md").Split('\n')
            .Select(l => System.Text.RegularExpressions.Regex.Match(l.TrimEnd('\r'), @"^- \*\*(BR-\d{3})\*\* \[(C\d\d)\] (.+)$"))
            .Where(m => m.Success)
            .Select(m => (m.Groups[1].Value, m.Groups[2].Value, m.Groups[3].Value)),
    ];
}
