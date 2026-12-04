using CsCheck;
using CsCheckBook.C01.Examples;
using CsCheckBook.C01.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C01.Facts;

[Property("Chapter", "C01")]
public class C01Facts
{
    [Test, Property("Qa", "C01-F2"), Property("Objective", "C01-O3")]
    public async Task Full_line_coverage_examples_leave_mutants_alive()
    {
        // 예제 세 개는 TextTruncate.Apply의 모든 줄(조기 반환, 서로게이트 보정, 자르기)을 실행합니다.
        TruncateExamples.ExampleSuite(TextTruncate.Apply);

        // 그래도 경계 비교를 바꾼 뮤턴트 두 개는 살아남습니다. 커버리지는 실행 여부만 알려 줍니다.
        var survivors = MutantAssert.Survivors(TruncateExamples.ExampleSuite, TextTruncateMutants.All);
        await Assert.That(survivors).Contains("길이 비교 <= 를 < 로");
        await Assert.That(survivors).Contains("cut > 0 을 cut >= 0 으로");
    }
}
