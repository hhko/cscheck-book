using CsCheckBook.Tools.Core;
using CsCheckBook.Tools.Gates;

namespace CsCheckBook.Tools.Tests;

/// <summary>gate가 장 상태를 바꿀 때 curriculum.yaml에서 그 장의 status 줄만 바꿉니다.</summary>
public sealed class StatusLineTests
{
    static readonly string[] Yaml =
    [
        "chapters:",
        "  - id: C01",
        "    title: 첫 장",
        "    status: verified   # 게이트가 바꿈",
        "  - id: C02",
        "    title: 상태 없는 장",
        "  - id: C03",
        "    status: coded",
    ];

    [Test]
    public async Task Only_the_chapter_status_changes_and_its_comment_stays()
    {
        var lines = GateCommands.WithStatus(Yaml, "C01", "written");
        await Assert.That(lines[3]).IsEqualTo("    status: written   # 게이트가 바꿈");
        await Assert.That(lines.Where((l, i) => i != 3)).IsEquivalentTo(Yaml.Where((l, i) => i != 3));
        await Assert.That(GateCommands.WithStatus(Yaml, "C03", "verified")[^1]).IsEqualTo("    status: verified");
    }

    [Test]
    public async Task A_missing_chapter_or_status_line_fails_instead_of_editing_the_next_chapter()
    {
        await Assert.That(() => GateCommands.WithStatus(Yaml, "C02", "coded")).Throws<ToolException>();
        await Assert.That(() => GateCommands.WithStatus(Yaml, "C09", "coded")).Throws<ToolException>();
        // 장 ID는 줄 전체로 맞춥니다. C0이 C01, C02와 섞이지 않습니다.
        await Assert.That(() => GateCommands.WithStatus(Yaml, "C0", "coded")).Throws<ToolException>();
    }
}
