using CsCheckBook.Tools.Core;

namespace CsCheckBook.Tools.Api;

internal static class DiffCommand
{
    public static int Run(Args a)
    {
        var from = a.Get("from") ?? throw new ToolException("--from 버전이 필요합니다");
        var to = a.Get("to") ?? Repo.CsCheckVersion;
        var oldM = Json.Load<ApiManifest>(System.IO.Path.Combine(Repo.ApiDir(from), "manifest.json"));
        var newM = Json.Load<ApiManifest>(System.IO.Path.Combine(Repo.ApiDir(to), "manifest.json"));
        var oldMembers = oldM.Members.ToDictionary(m => m.Id, StringComparer.Ordinal);
        var newMembers = newM.Members.ToDictionary(m => m.Id, StringComparer.Ordinal);
        var sb = new System.Text.StringBuilder($"# CsCheck 공개 API 변경: {from} → {to}\n\n");
        void Section(string title, IEnumerable<string> lines)
        {
            var list = lines.ToList();
            sb.Append($"## {title} ({list.Count})\n\n");
            foreach (var l in list) sb.Append("- ").Append(l).Append('\n');
            sb.Append('\n');
        }
        Section("추가된 패밀리", newM.Families.Where(f => oldM.Families.All(o => o.Key != f.Key)).Select(f => "`" + f.Key + "`"));
        Section("제거된 패밀리", oldM.Families.Where(f => newM.Families.All(n => n.Key != f.Key)).Select(f => "`" + f.Key + "`"));
        Section("추가된 멤버", newMembers.Keys.Except(oldMembers.Keys).Order(StringComparer.Ordinal).Select(k => "`" + newMembers[k].Signature + "`"));
        Section("제거된 멤버", oldMembers.Keys.Except(newMembers.Keys).Order(StringComparer.Ordinal).Select(k => "`" + oldMembers[k].Signature + "`"));
        Section("Obsolete가 바뀐 멤버", newMembers.Keys.Intersect(oldMembers.Keys)
            .Where(k => (oldMembers[k].Obsolete is null) != (newMembers[k].Obsolete is null) || oldMembers[k].Obsolete?.IsError != newMembers[k].Obsolete?.IsError)
            .Select(k => "`" + newMembers[k].Signature + "`"));
        var path = Repo.P("api", "diff-" + from + "-" + to + ".md");
        TextFile.Write(path, sb.ToString());
        Console.WriteLine("diff → " + Repo.Rel(path));
        return 0;
    }
}
