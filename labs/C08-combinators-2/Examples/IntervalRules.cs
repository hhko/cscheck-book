using CsCheck;
using CsCheckBook.C08.Sut;

namespace CsCheckBook.C08.Examples;

/// <summary>구간 생성기와 병합 규칙입니다. 예제, 정답 밖의 다른 테스트에서도 씁니다.</summary>
public static class IntervalRules
{
    // <snippet id="C08-dependent-interval">
    /// <summary>시작점을 먼저 만들고, 그 값에 맞춰 끝점 생성기를 고릅니다(의존 생성).</summary>
    public static readonly Gen<Interval> Interval =
        Gen.Int[0, 40].SelectMany(start => Gen.Int[start, start + 8].Select(end => new Interval(start, end)));
    // </snippet>

    public static readonly Gen<Interval[]> Intervals = Interval.Array[0, 8];

    /// <summary>점 p가 구간들 중 하나에 들어 있는지.</summary>
    public static bool Covers(IEnumerable<Interval> xs, int p) => xs.Any(i => i.Start <= p && p <= i.End);

    /// <summary>병합 결과의 규칙: 시작점 순이고, 서로 겹치지도 맞닿지도 않으며, 덮는 점이 입력과 같습니다.</summary>
    public static bool Holds(Func<IEnumerable<Interval>, Interval[]> merge, Interval[] input)
    {
        var result = merge(input);
        var separated = result.Zip(result.Skip(1)).All(p => p.First.End < p.Second.Start);
        var samePoints = Enumerable.Range(-1, 52).All(p => Covers(result, p) == Covers(input, p));
        return separated && samePoints;
    }
}
