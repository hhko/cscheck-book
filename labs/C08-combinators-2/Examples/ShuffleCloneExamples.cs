using CsCheck;
using CsCheckBook.C08.Sut;

namespace CsCheckBook.C08.Examples;

[Property("Chapter", "C08")]
public class ShuffleCloneExamples
{
    // <snippet id="C08-shuffle">
    [Test, Property("Objective", "C08-O3")]
    public void Shuffle_permutes_and_ShuffleSelect_shuffles_generators()
    {
        int[] deck = [1, 2, 3, 4, 5];
        Gen.Shuffle(deck).Sample(p => p.Order().SequenceEqual(deck));             // 순열
        Gen.Shuffle(deck, 2).Sample(p => p.Length == 2 && p.Distinct().Count() == 2); // 앞 2개만
        Gen.Int[0, 9].Array[4].Shuffle(1, 4).Sample(p => p.Length is >= 1 and <= 4);

        // ShuffleSelect: 생성기 배열의 순서를 섞고 각각 값을 만듭니다.
        Gen<int>[] parts = [Gen.Int[0, 9], Gen.Int[100, 109], Gen.Int[1000, 1009]];
        parts.ShuffleSelect().Sample(a => a.Length == 3 && a.Count(x => x >= 1000) == 1);
    }
    // </snippet>

    [Test, Property("Objective", "C08-O3")]
    public void Merge_does_not_depend_on_input_order()
    {
        // 입력을 섞어도 병합 결과는 같아야 합니다.
        IntervalRules.Intervals
            .SelectMany(xs => Gen.Shuffle(xs).Select(shuffled => (xs, shuffled)))
            .Sample(t => IntervalMerge.Merge(t.xs).SequenceEqual(IntervalMerge.Merge(t.shuffled)));
    }

    // <snippet id="C08-clone">
    [Test, Property("Objective", "C08-O3")]
    public void Clone_gives_two_equal_but_separate_values()
    {
        // 가변 객체를 두 번 써야 할 때 Clone으로 같은 내용의 별개 인스턴스 두 개를 받습니다.
        Gen.Int.List[1, 10].Clone().Sample((a, b) =>
        {
            var same = a.SequenceEqual(b) && !ReferenceEquals(a, b);
            a.Clear();
            return same && b.Count > 0;
        });
    }
    // </snippet>
}
