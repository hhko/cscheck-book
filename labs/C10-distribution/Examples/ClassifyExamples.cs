using CsCheck;
using CsCheckBook.Common;

namespace CsCheckBook.C10.Examples;

[Property("Chapter", "C10")]
public class ClassifyExamples
{
    // <snippet id="C10-classify">
    [Test, Property("Objective", "C10-O1"), Property("Practice", "BP-004")]
    public async Task Classify_prints_a_distribution_table()
    {
        // 새 생성기를 만들면 분류 표로 어떤 입력이 얼마나 나오는지 먼저 봅니다.
        List<string> lines = [];
        Gen.Int[0, 100].Array[0, 10].Sample(
            classify: a => a.Length == 0 ? "empty" : a.Distinct().Count() < a.Length ? "duplicates" : "distinct",
            writeLine: lines.Add);
        foreach (var line in lines) Out.WriteLine(line);

        await Assert.That(lines.Any(l => l.Contains("empty"))).IsTrue();
        await Assert.That(lines.Any(l => l.Contains("distinct"))).IsTrue();
    }
    // </snippet>

    // <snippet id="C10-classify-nested">
    [Test, Property("Objective", "C10-O1"), Property("Practice", "BP-004")]
    public async Task Slash_nests_labels()
    {
        // "/"로 나눈 라벨은 위 칸(길이)과 아래 칸(정렬 여부)으로 중첩된 표가 됩니다.
        List<string> lines = [];
        Gen.Int[0, 9].Array[0, 4].Sample(
            classify: a => (a.Length < 2 ? "short" : "long") + "/" + (a.SequenceEqual(a.Order()) ? "sorted" : "unsorted"),
            writeLine: lines.Add);
        foreach (var line in lines) Out.WriteLine(line);

        // 짧은 배열은 늘 정렬돼 있으므로 short 아래에는 sorted만 있습니다. 표로 보면 바로 드러납니다.
        await Assert.That(lines.Any(l => l.Contains("short"))).IsTrue();
        await Assert.That(lines.Any(l => l.Contains("unsorted"))).IsTrue();
    }
    // </snippet>
}
