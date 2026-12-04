using System.Text.RegularExpressions;
using CsCheck;
using CsCheckBook.C03.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C03.Examples;

[Property("Chapter", "C03")]
public partial class PromoteCounterexampleExamples
{
    static readonly Gen<(VersionTriple, VersionTriple)> VersionPairs = PrintExamples.Versions.Select(PrintExamples.Versions);

    /// <summary>비교 규칙: 버그 구현의 부호가 구성 요소별 숫자 비교의 부호와 같습니다.</summary>
    static bool SameOrder(VersionTriple x, VersionTriple y) =>
        Math.Sign(VersionTripleBug1.Compare(x, y)) == Math.Sign(VersionTriple.Compare(x, y));

    // <snippet id="C03-promote-example">
    [Test, Property("Objective", "C03-O4")]
    public async Task Patch_nine_sorts_before_patch_ten()
    {
        // 속성이 찾은 반례를 이름 있는 예제로 승격했습니다. 0.0.9 < 0.0.10이어야 합니다.
        VersionTriple nine = new(0, 0, 9), ten = new(0, 0, 10);
        await Assert.That(VersionTriple.Compare(nine, ten)).IsLessThan(0);
        await Assert.That(VersionTripleBug1.Compare(nine, ten)).IsGreaterThan(0);
    }
    // </snippet>

    // <snippet id="C03-where-exclude">
    [Test, Property("Objective", "C03-O4")]
    public async Task Where_excludes_a_known_counterexample_to_find_another()
    {
        // 패치 자리에서 생기는 실패는 이미 알았으니 패치가 한 자리인 입력만 남깁니다.
        var patchesSingleDigit = VersionPairs.Where((x, y) => x.Patch < 10 && y.Patch < 10);
        var e = ShouldFail.With(() => patchesSingleDigit.Sample(SameOrder, iter: 10_000));

        // 그래도 실패합니다. 이번 반례는 major나 minor 자리에서 나온 다른 종류의 실패입니다.
        var m = VersionPairLine.Match(FailureMessageExamples.CounterexampleOf(e));
        await Assert.That(m.Success).IsTrue();
        await Assert.That(int.Parse(m.Groups["p1"].Value)).IsLessThan(10);
        await Assert.That(int.Parse(m.Groups["p2"].Value)).IsLessThan(10);

        // 모든 자리가 한 자리면 문자열 비교도 맞습니다. 이 버그의 실패는 자릿수가 다를 때뿐입니다.
        // 거르기(Where) 대신 한 자리 값만 만드는 생성기를 씁니다. 조건이 좁으면 Where는 값을 찾지 못하고 실패합니다.
        var digit = Gen.Int[0, 9];
        var single = Gen.Select(digit, digit, digit, (major, minor, patch) => new VersionTriple(major, minor, patch));
        single.Select(single).Sample(SameOrder, iter: 1_000);
    }
    // </snippet>

    [GeneratedRegex(@"^\((?<m1>\d+)\.(?<n1>\d+)\.(?<p1>\d+), (?<m2>\d+)\.(?<n2>\d+)\.(?<p2>\d+)\)$")]
    private static partial Regex VersionPairLine { get; }
}
