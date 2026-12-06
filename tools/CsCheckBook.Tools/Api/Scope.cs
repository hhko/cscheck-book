using System.Text.RegularExpressions;
using CsCheckBook.Tools.Model;

namespace CsCheckBook.Tools.Api;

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
