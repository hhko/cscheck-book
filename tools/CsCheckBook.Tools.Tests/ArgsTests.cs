namespace CsCheckBook.Tools.Tests;

/// <summary>인자 해석 골든 테스트: ssot/gates.yaml이 쓰는 "--키 값" 형식이 값을 잃지 않는지 확인합니다(D-019).</summary>
public sealed class ArgsTests
{
    [Test]
    public async Task Contract_reads_trx_folder()
    {
        var a = new Args(["C00", "--trx", "TestResults/x"]);
        await Assert.That(a.Sub()).IsEqualTo("C00");
        await Assert.That(a.Get("trx")).IsEqualTo("TestResults/x");
    }

    [Test]
    public async Task Status_reads_min_level()
    {
        var a = new Args(["--min", "verified"]);
        await Assert.That(a.Get("min")).IsEqualTo("verified");
        await Assert.That(a.Positional.Count).IsEqualTo(0);
    }

    [Test]
    public async Task Flags_and_equals_form_still_work()
    {
        var a = new Args(["--quiet", "--trx=out"]);
        await Assert.That(a.Has("quiet")).IsTrue();
        await Assert.That(a.Get("quiet")).IsNull();
        await Assert.That(a.Get("trx")).IsEqualTo("out");
    }
}
