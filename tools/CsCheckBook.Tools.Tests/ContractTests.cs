using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Gates;

namespace CsCheckBook.Tools.Tests;

/// <summary>장 계약의 TRX 판정: 결과 읽기, 실패 결과, 목표와 규칙 태그, 지목한 뒷받침 테스트의 통과와 태그.</summary>
public sealed class ContractTests
{
    const string Trx = """
        <?xml version="1.0" encoding="utf-8"?>
        <TestRun xmlns="http://microsoft.com/schemas/VisualStudio/TeamTest/2010">
          <Results>
            <UnitTestResult testId="1" outcome="Passed" />
            <UnitTestResult testId="2" outcome="Passed" />
            <UnitTestResult testId="2" outcome="Failed" />
            <UnitTestResult testId="3" outcome="NotExecuted" />
          </Results>
          <TestDefinitions>
            <UnitTest id="1" name="Shrinks">
              <Properties>
                <Property><Key>Objective</Key><Value>C03-O1</Value></Property>
                <Property><Key>Objective</Key><Value>C03-O2</Value></Property>
                <Property><Key>Qa</Key><Value>C03-F1</Value></Property>
              </Properties>
              <TestMethod className="CsCheckBook.C03.Examples.ShrinkExamples" name="Shrinks" />
            </UnitTest>
            <UnitTest id="2" name="Cases(1)">
              <TestMethod className="CsCheckBook.C03.Facts.SeedFacts" name="Cases(1)" />
            </UnitTest>
            <UnitTest id="3" name="Stub">
              <TestMethod className="CsCheckBook.C03.Exercises.E1" name="Stub" />
            </UnitTest>
          </TestDefinitions>
        </TestRun>
        """;

    static List<GateCommands.TrxTest> Read()
    {
        var dir = Directory.CreateTempSubdirectory("cscheckbook-trx-");
        try
        {
            Directory.CreateDirectory(Path.Combine(dir.FullName, "sub"));
            File.WriteAllText(Path.Combine(dir.FullName, "sub", "run.trx"), Trx);
            File.WriteAllText(Path.Combine(dir.FullName, "notes.txt"), "TRX가 아닌 파일은 읽지 않습니다");
            return GateCommands.ReadTrx(dir.FullName);
        }
        finally
        {
            dir.Delete(recursive: true);
        }
    }

    [Test]
    public async Task Trx_rows_carry_fqn_outcome_and_properties()
    {
        var rows = Read();
        await Assert.That(rows.Select(r => $"{r.Fqn} {r.Outcome}").ToArray()).IsEquivalentTo([
            "CsCheckBook.C03.Examples.ShrinkExamples.Shrinks Passed",
            "CsCheckBook.C03.Facts.SeedFacts.Cases Passed",
            "CsCheckBook.C03.Facts.SeedFacts.Cases Failed",
            "CsCheckBook.C03.Exercises.E1.Stub NotExecuted",
        ]);
        await Assert.That(rows[0].Properties["Objective"]).IsEquivalentTo(["C03-O1", "C03-O2"]);
        await Assert.That(GateCommands.ReadTrx(Path.Combine(Path.GetTempPath(), "cscheckbook-no-such-dir"))).IsEmpty();
    }

    [Test]
    public async Task Failed_results_are_errors_and_not_executed_stubs_are_not()
    {
        var d = new Diagnostics();
        var passed = GateCommands.PassedResults(d, Read());
        await Assert.That(passed.Count).IsEqualTo(2);
        await Assert.That(d.Errors.Single()).IsEqualTo("CsCheckBook.C03.Facts.SeedFacts.Cases: 테스트 결과: Failed");
    }

    [Test]
    public async Task Objectives_and_rules_need_a_tagged_passing_test()
    {
        var d = new Diagnostics();
        var passed = GateCommands.PassedResults(new Diagnostics(), Read());
        GateCommands.RequireTagged(d, passed, "Objective", "C03-O2", "목표 없음");
        GateCommands.RequireTagged(d, passed, "Objective", "C03-O3", "목표 없음");
        GateCommands.RequireTagged(d, passed, "Rule", "C03-O1", "규칙 없음");
        await Assert.That(d.Errors).IsEquivalentTo(["C03-O3: 목표 없음", "C03-O1: 규칙 없음"]);
    }

    [Test]
    public async Task Backing_tests_must_pass_and_carry_the_tag()
    {
        var d = new Diagnostics();
        var passed = GateCommands.PassedResults(new Diagnostics(), Read());
        GateCommands.RequireBacked(d, passed, "Qa", "C03-F1", "CsCheckBook.C03.Examples.ShrinkExamples.Shrinks", "통과 안 함", "태그 없음");
        GateCommands.RequireBacked(d, passed, "Qa", "C03-F2", "CsCheckBook.C03.Examples.ShrinkExamples.Shrinks", "통과 안 함", "태그 없음");
        GateCommands.RequireBacked(d, passed, "Qa", "C03-F3", "CsCheckBook.C03.Exercises.E1.Stub", "통과 안 함", "태그 없음");
        await Assert.That(d.Errors).IsEquivalentTo(["C03-F2: 태그 없음", "C03-F3: 통과 안 함"]);
    }
}
