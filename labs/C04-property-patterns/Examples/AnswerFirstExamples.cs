using CsCheck;
using CsCheckBook.C04.Sut;

namespace CsCheckBook.C04.Examples;

/// <summary>답을 먼저 생성하는 속성과 "예외 없음" 속성입니다.</summary>
[Property("Chapter", "C04")]
public class AnswerFirstExamples
{
    internal static bool Close(double x, double y) => Check.AreClose(1e-5, 1e-7, x, y);

    // <snippet id="C04-answer-first">
    [Test, Property("Objective", "C04-O3")]
    public void Quadratic_solver_recovers_generated_roots()
    {
        // 답(두 근)을 먼저 만들고 (x - r1)(x - r2)를 전개해 문제(계수)를 만듭니다. 풀면 그 답이 나와야 합니다.
        var root = Gen.Double[-100, 100];
        Gen.Select(root, root, (r1, r2) => (Low: Math.Min(r1, r2), High: Math.Max(r1, r2))).Sample(r =>
        {
            var (low, high) = QuadraticSolver.Roots(1, -(r.Low + r.High), r.Low * r.High);
            return Close(low, r.Low) && Close(high, r.High);
        });
    }
    // </snippet>

    [Test, Property("Objective", "C04-O3")]
    public void Sorted_input_is_built_first()
    {
        // 답이 정렬된 배열이 되도록 먼저 만들고 섞은 뒤 정렬하면 원래 배열이 나와야 합니다.
        Gen.Int.Array.Select(a => a.Order().ToArray())
            .Select(Gen.Int, (sorted, seed) => (Sorted: sorted, Shuffled: sorted.OrderBy(x => HashCode.Combine(x, seed)).ToArray()))
            .Sample(t => Sorting.InsertionSort(t.Shuffled).SequenceEqual(t.Sorted));
    }

    // <snippet id="C04-no-exception">
    [Test, Property("Objective", "C04-O3")]
    public void Slug_never_throws_and_returns_url_safe_text()
    {
        // 예외 없음: 어떤 문자열이 들어와도 예외 없이 끝나야 합니다. Action 형태로 쓰면 예외가 곧 실패입니다.
        Gen.String[Gen.Char, 0, 40].Sample(s =>
        {
            var slug = Slug.Of(s);
            if (!slug.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '-'))
                throw new InvalidOperationException("URL에 쓸 수 없는 글자: " + slug);
        });
    }
    // </snippet>
}
