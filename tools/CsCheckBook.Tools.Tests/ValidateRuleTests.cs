using CsCheckBook.Tools.Model;

namespace CsCheckBook.Tools.Tests;

/// <summary>
/// ssot validate 규칙: 실제 SSOT가 통과하는지 먼저 보고, 필드 하나를 메모리에서 망가뜨려 그 규칙의 오류가 나는지 봅니다(변이 방식).
/// 실제 저장소를 읽으므로 Repo.Root를 바꾸는 테스트와 같이 돌지 않습니다.
/// </summary>
[NotInParallel("Repo.Root")]
public sealed class ValidateRuleTests
{
    static ChapterDef Ch(Ssot s, int i) => s.Curriculum.Chapters[i];

    static Action<Ssot> Break(string rule) => rule switch
    {
        "chapter-order" => s => Ch(s, 1).Id = "C09",
        "duplicate-chapter" => s => Ch(s, 2).Id = Ch(s, 1).Id,
        "slug" => s => Ch(s, 0).Slug = "Bad_Slug",
        "missing-part" => s => Ch(s, 0).Part = "P99",
        "prerequisite-later" => s => Ch(s, 1).Prerequisites = [Ch(s, 5).Id],
        "objective-numbering" => s => Ch(s, 0).Objectives[0].Id += "x",
        "status-by-hand" => s => s.Curriculum.Chapters.First(c => Ssot.Rank(c.Status) >= 2).Status = "coded",
        "unknown-status" => s => Ch(s, 0).Status = "done",
        "unknown-term-ref" => s => Ch(s, 0).Terms.Add("t:no-such-term"),
        "unknown-source-ref" => s => Ch(s, 0).Sources.Add("src:no-such-source"),
        "api-family" => s => Ch(s, 1).Objectives[0].Api.Add("api:No.Such"),
        "term-id" => s => s.Glossary.Terms[0].Id = "t:Bad_Id",
        "term-category" => s => s.Glossary.Terms[0].Category = "misc",
        "forbidden-equals-preferred" => s => s.Glossary.Terms[0].Forbidden.Add(s.Glossary.Terms[0].Ko),
        "exercise-type" => s => s.Exercises.Exercises[0].Type = "Z",
        "exercise-difficulty" => s => s.Exercises.Exercises[0].Difficulty = 4,
        "exercise-stub-namespace" => s => s.Exercises.Exercises.First(e => e.Stub is not null && !e.Chapter.StartsWith("C3", StringComparison.Ordinal)).Stub = "Wrong.Namespace.Type.Method",
        "qa-claim-unbacked" => s => s.Qa.Items.First(q => q.Claim).BackedBy = null,
        "sut-prefix" => s => s.Suts.Suts[0].Id = "no-prefix",
        "sut-bug-uncaught" => s => s.Suts.Suts.SelectMany(x => x.Variants).First(v => v.Kind == "bug").CaughtBy = null,
        "source-hash-missing" => s => s.Sources.Sources[0].Sha256 = null,
        "source-hash-drift" => s => s.Sources.Sources[0].Sha256 = new string('0', 16),
        "practice-id" => s => s.Practices.Practices[0].Id = "XP-001",
        "antipattern-one-demo" => s => s.Practices.Practices.First(p => p.Id.StartsWith("AP-", StringComparison.Ordinal) && p.Verify == "test" && p.Demos.Count >= 2).Demos.RemoveAt(1),
        "breaking-unmapped" => s => { var x = s.ReleaseMap.Items[0]; x.Kind = "breaking"; x.Chapters.Clear(); },
        "gate-run" => s => s.Gates.Levels[0].Steps[0].Run = "shell",
        "gate-include" => s => s.Gates.Levels[0].Includes.Add("no-such-level"),
        "decision-order" => s => (s.Decisions[0], s.Decisions[1]) = (s.Decisions[1], s.Decisions[0]),
        _ => throw new ArgumentException("알 수 없는 변이: " + rule),
    };

    [Test]
    public async Task Real_ssot_passes()
    {
        await Assert.That(ValidateCommand.Validate(Ssot.Load()).Errors).IsEmpty();
    }

    [Test]
    [Arguments("chapter-order", "장 ID는 C00부터 차례대로여야 합니다")]
    [Arguments("duplicate-chapter", "ID 중복: ")]
    [Arguments("slug", "slug 형식(kebab-case) 위반: Bad_Slug")]
    [Arguments("missing-part", "없는 Part: P99")]
    [Arguments("prerequisite-later", "선수 장은 앞 장이어야 합니다")]
    [Arguments("objective-numbering", "목표 ID는")]
    [Arguments("status-by-hand", "가 게이트 기록(")]
    [Arguments("unknown-status", "알 수 없는 status: done")]
    [Arguments("unknown-term-ref", "용어집에 없는 용어: t:no-such-term")]
    [Arguments("unknown-source-ref", "sources에 없는 출처: src:no-such-source")]
    [Arguments("api-family", "manifest에 없는 API 패밀리: api:No.Such")]
    [Arguments("term-id", "용어 ID 형식은 t:kebab-case")]
    [Arguments("term-category", "알 수 없는 category: misc")]
    [Arguments("forbidden-equals-preferred", "금지 이형이 선호, 허용 표기와 같습니다")]
    [Arguments("exercise-type", "유형은 A~E: Z")]
    [Arguments("exercise-difficulty", "난이도는 1~3")]
    [Arguments("exercise-stub-namespace", "stub은 CsCheckBook.")]
    [Arguments("qa-claim-unbacked", "backed_by")]
    [Arguments("sut-prefix", "SUT ID는 sut:kebab")]
    [Arguments("sut-bug-uncaught", "caught_by")]
    [Arguments("source-hash-missing", "sha256이 없습니다")]
    [Arguments("source-hash-drift", "내용 해시가 다릅니다")]
    [Arguments("practice-id", "ID 형식은 BP-### 또는 AP-###")]
    [Arguments("antipattern-one-demo", "안티패턴 시연은 문제 재현과 고친 버전 2개 이상이어야 합니다")]
    [Arguments("breaking-unmapped", "브레이킹, 제거 항목은 장에 매핑되어야 합니다")]
    [Arguments("gate-run", "run은 tool 또는 script")]
    [Arguments("gate-include", "없는 수준을 포함: no-such-level")]
    [Arguments("decision-order", "결정 ID는 D-001부터 차례대로여야 합니다")]
    public async Task Each_broken_rule_is_reported(string rule, string expected)
    {
        var s = Ssot.Load();
        Break(rule)(s);
        var errors = ValidateCommand.Validate(s).Errors;
        await Assert.That(errors.Any(e => e.Contains(expected, StringComparison.Ordinal))).IsTrue().Because(string.Join("\n", errors));
    }
}
