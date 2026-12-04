using CsCheck;
using CsCheckBook.C10.Examples;

namespace CsCheckBook.C10.Facts;

[Property("Chapter", "C10")]
public class C10Facts
{
    /// <summary>C10-F1: 1%로 나오는 입력은 100회 반복에서 약 63% 확률로 한 번 이상, 약 37% 확률로 한 번도 나오지 않습니다.</summary>
    [Test, Property("Qa", "C10-F1")]
    public async Task One_percent_input_is_missed_by_100_iterations_about_37_percent_of_the_time()
    {
        var missed = Math.Pow(0.99, 100);
        await Assert.That(missed).IsBetween(0.36, 0.37);

        // 실험: 0~99에서 100번 뽑는 실행을 2,000번 해서 0이 한 번도 안 나온 실행 수를 셉니다.
        var expectedMissed = (int)Math.Round(2_000 * missed);
        int[] expected = [expectedMissed, 2_000 - expectedMissed];
        Gen.Int[0, 99].Array[100].Array[2_000]
            .Select(runs => Tally.Of(2, runs.Select(run => run.Contains(0) ? 1 : 0)))
            .Sample(actual => Check.ChiSquared(expected, actual), iter: 5);
    }
}
