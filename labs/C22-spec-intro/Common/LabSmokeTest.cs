// GENERATED from ssot/templates/lab/Common/LabSmokeTest.cs — 직접 수정 금지
using System.Reflection;

namespace CsCheckBook.Common;

/// <summary>
/// 모든 lab에 테스트가 1개 이상 있게 하고(MTP 종료 코드 8 방지),
/// ChapterId 메타데이터가 프로젝트(어셈블리) 이름과 맞는지 확인합니다.
/// </summary>
public sealed class LabSmokeTest
{
    [Test]
    public async Task Lab_is_wired()
    {
        var assembly = typeof(LabSmokeTest).Assembly;
        var chapterId = assembly.GetCustomAttributes<AssemblyMetadataAttribute>().Single(a => a.Key == "ChapterId").Value;
        await Assert.That(chapterId).IsNotNull();
        await Assert.That(assembly.GetName().Name!.StartsWith(chapterId!, StringComparison.Ordinal)).IsTrue();
    }
}
