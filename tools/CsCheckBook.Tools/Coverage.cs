using System.Text.RegularExpressions;

namespace CsCheckBook.Tools;

internal sealed class Scope
{
    public Dictionary<string, string> Excluded { get; } = [with(StringComparer.Ordinal)];
    public List<ApiFamily> InScope { get; } = [];

    public static Scope Build(Ssot s, ApiManifest m)
    {
        var scope = new Scope();
        foreach (var f in s.ApiScope.Families) scope.Excluded[f.Key] = f.Reason + ": " + f.Note;
        foreach (var r in s.ApiScope.Rules)
        {
            var re = new Regex(r.Pattern);
            foreach (var f in m.Families)
                if (re.IsMatch(f.Key) && (r.Kinds.Count == 0 || r.Kinds.Contains(f.Kind)) && !r.Except.Contains(f.Key) && !scope.Excluded.ContainsKey(f.Key)) scope.Excluded[f.Key] = r.Reason + ": " + r.Note;
        }
        scope.InScope.AddRange(m.Families.Where(f => !scope.Excluded.ContainsKey(f.Key)));
        return scope;
    }

    /// <summary>패밀리 → 다루는 장. 멤버가 계획되면 그 타입 패밀리도 계획된 것으로 본다.</summary>
    public static Dictionary<string, List<string>> Planned(Ssot s, ApiManifest? m = null)
    {
        Dictionary<string, List<string>> map = [with(StringComparer.Ordinal)];
        void Add(string key, string chapter)
        {
            if (!map.TryGetValue(key, out var list)) map[key] = list = [];
            if (!list.Contains(chapter)) list.Add(chapter);
        }
        var typeOf = m?.Families.ToDictionary(f => f.Key, f => "api:" + f.Type, StringComparer.Ordinal) ?? [];
        foreach (var c in s.Chapters)
            foreach (var key in c.Objectives.SelectMany(o => o.Api))
            {
                Add(key, c.Id);
                if (typeOf.TryGetValue(key, out var t)) Add(t, c.Id);
            }
        return map;
    }

    /// <summary>사용된 패밀리 + 멤버가 사용된 타입 패밀리.</summary>
    public static HashSet<string> WithTypes(IEnumerable<string> used, ApiManifest m)
    {
        var typeOf = m.Families.ToDictionary(f => f.Key, f => "api:" + f.Type, StringComparer.Ordinal);
        HashSet<string> set = [with(StringComparer.Ordinal), .. used];
        foreach (var u in set.ToList()) if (typeOf.TryGetValue(u, out var t)) set.Add(t);
        return set;
    }
}

internal sealed class CoverageReport
{
    public string Version { get; set; } = "";
    public int Families { get; set; }
    public int InScope { get; set; }
    public int Excluded { get; set; }
    public int Planned { get; set; }
    public int Used { get; set; }
    public double PlannedPercent { get; set; }
    public double UsedPercent { get; set; }
    public SortedDictionary<string, CategoryStat> ByCategory { get; set; } = [with(StringComparer.Ordinal)];
    public SortedDictionary<string, ChapterStat> ByChapter { get; set; } = [with(StringComparer.Ordinal)];
    public List<string> Unmapped { get; set; } = [];
    public List<string> Unused { get; set; } = [];
    public HashSet<string> UsedFamilies { get; set; } = [with(StringComparer.Ordinal)];
}

internal sealed class CategoryStat
{
    public int InScope { get; set; }
    public int Planned { get; set; }
    public int Used { get; set; }
}

internal sealed class ChapterStat
{
    public string Status { get; set; } = "";
    public int Claimed { get; set; }
    public int Used { get; set; }
    public List<string> MissingClaims { get; set; } = [];
}

internal static class CoverageCommand
{
    public static int Run(Args a)
    {
        var s = Ssot.Load();
        var (report, d) = Compute(s, a.Has("planned"), a.Has("check"));
        TextFile.Write(System.IO.Path.Combine(Repo.ApiDir(), "coverage.json"), Json.Serialize(report));
        Console.WriteLine($"coverage: 범위 안 {report.InScope}개(제외 {report.Excluded}), 계획 {report.Planned} ({report.PlannedPercent:0.0}%), 사용 {report.Used} ({report.UsedPercent:0.0}%)");
        foreach (var (cat, st) in report.ByCategory) Console.WriteLine($"  {cat,-12} 범위 {st.InScope,4}, 계획 {st.Planned,4}, 사용 {st.Used,4}");
        return d.Report(a.Has("planned") ? "coverage --planned" : "coverage", a.Has("quiet"));
    }

    public static (CoverageReport, Diagnostics) Compute(Ssot s, bool plannedMode, bool check)
    {
        var m = Json.Load<ApiManifest>(System.IO.Path.Combine(Repo.ApiDir(), "manifest.json"));
        var usagePath = System.IO.Path.Combine(Repo.ApiDir(), "usage.json");
        var usage = File.Exists(usagePath) ? Json.Load<UsageFile>(usagePath) : new UsageFile();
        return Evaluate(s, m, usage, plannedMode, check);
    }

    /// <summary>
    /// 커버리지 판정입니다. 범위 안 패밀리(api-scope 제외 뒤) 가운데 장 목표가 계획한 것과 교재 코드가 쓴 것을 셉니다(멤버가 계획되거나 쓰이면 그 타입도).
    /// check면 planned 모드는 계획되지 않은 패밀리를, 사용 모드는 쓰이지 않은 패밀리와 verified 이상 장이 주장했지만 쓰지 않은 API를 오류로 냅니다.
    /// 파일과 떼어 테스트합니다.
    /// </summary>
    internal static (CoverageReport, Diagnostics) Evaluate(Ssot s, ApiManifest m, UsageFile usage, bool plannedMode, bool check)
    {
        var d = new Diagnostics();
        var scope = Scope.Build(s, m);
        var planned = Scope.Planned(s, m);
        var used = Scope.WithTypes(usage.Chapters.Values.SelectMany(c => c.Families.Keys), m);
        var r = new CoverageReport
        {
            Version = m.Version,
            Families = m.Families.Count,
            InScope = scope.InScope.Count,
            Excluded = scope.Excluded.Count,
            Planned = scope.InScope.Count(f => planned.ContainsKey(f.Key)),
            Used = scope.InScope.Count(f => used.Contains(f.Key)),
            Unmapped = [.. scope.InScope.Where(f => !planned.ContainsKey(f.Key)).Select(f => f.Key)],
            Unused = [.. scope.InScope.Where(f => !used.Contains(f.Key)).Select(f => f.Key)],
            UsedFamilies = [.. used.Where(u => m.Families.Any(f => f.Key == u))],
        };
        r.PlannedPercent = r.InScope == 0 ? 0 : 100.0 * r.Planned / r.InScope;
        r.UsedPercent = r.InScope == 0 ? 0 : 100.0 * r.Used / r.InScope;
        foreach (var g in scope.InScope.GroupBy(f => f.Category))
            r.ByCategory[g.Key] = new CategoryStat { InScope = g.Count(), Planned = g.Count(f => planned.ContainsKey(f.Key)), Used = g.Count(f => used.Contains(f.Key)) };
        foreach (var c in s.Chapters)
        {
            var claimed = c.Objectives.SelectMany(o => o.Api).Distinct().ToList();
            var chapterUsed = Scope.WithTypes(usage.Chapters.TryGetValue(c.Id, out var cu) ? cu.Families.Keys : [], m);
            r.ByChapter[c.Id] = new ChapterStat
            {
                Status = c.Status,
                Claimed = claimed.Count,
                Used = chapterUsed.Count,
                MissingClaims = [.. claimed.Where(k => !chapterUsed.Contains(k))],
            };
        }
        if (check)
        {
            if (plannedMode)
                foreach (var k in r.Unmapped) d.Error(k, "어느 장 목표에도 매핑되지 않았고 api-scope에서 제외되지도 않았습니다(갭 루프: 예제 추가, 목차 보강, 사유 있는 제외)");
            else
            {
                foreach (var k in r.Unused) d.Error(k, "교재 코드가 사용하지 않습니다");
                foreach (var (id, st) in r.ByChapter.Where(x => Ssot.Rank(x.Value.Status) >= 2))
                    foreach (var k in st.MissingClaims) d.Error(id, "장 목표가 주장한 API를 그 장 코드가 쓰지 않습니다: " + k);
            }
        }
        return (r, d);
    }
}
