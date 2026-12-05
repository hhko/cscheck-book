using System.Text;

namespace CsCheckBook.Tools;

internal static class Cli
{
    public static async Task<int> RunAsync(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        if (args.Length == 0 || args[0] is "-h" or "--help" or "help")
        {
            Console.WriteLine(Help);
            return 0;
        }
        var a = new Args(args.Skip(1));
        try
        {
            return args[0] switch
            {
                "snapshot" => await SnapshotCommand.RunAsync(a),
                "release-notes" => await ReleaseNotesCommand.RunAsync(a),
                "release-map" => ReleaseMapCommand.Run(a),
                "diff" => DiffCommand.Run(a),
                "usage" => UsageCommand.Run(a),
                "coverage" => CoverageCommand.Run(a),
                "ssot" => ValidateCommand.Run(a),
                "scaffold" => ScaffoldCommand.Run(a),
                "render" => RenderCommand.Run(a),
                "terms" => TermsCommand.Run(a),
                "sources" => SourcesCommand.Run(a),
                "upstream" => await UpstreamCommand.RunAsync(a),
                "rules" => BookCommands.Rules(a),
                "verify-book" => BookCommands.VerifyBook(a),
                "gate" => GateCommands.Record(a),
                "ledger" => GateCommands.Ledger(a),
                "reference" => GateCommands.Reference(a),
                "gates" => GateCommands.GatesDef(a),
                "progress" => GateCommands.Progress(a),
                "status" => GateCommands.Status(a),
                "contract" => GateCommands.Contract(a),
                "csharp" => CSharpLintCommand.Run(a),
                "encoding" => EncodingCommand.Run(a),
                "check" => CheckCommand.Run(a),
                "selftest" => SelfTestCommand.Run(a),
                _ => Fail("알 수 없는 명령: " + args[0] + Environment.NewLine + Help),
            };
        }
        catch (ToolException e)
        {
            Console.Error.WriteLine("오류: " + e.Message);
            return 1;
        }
    }

    static int Fail(string message)
    {
        Console.Error.WriteLine(message);
        return 1;
    }

    const string Help = """
        CsCheckBook.Tools — 교재 SSOT 검증, 생성, API 인벤토리 도구 (scripts\tool.ps1로 실행)

        API 인벤토리
          snapshot [--version x]            공개 API 기준선(api.txt, manifest.json)
          release-notes [--version x]       NuGet nuspec 릴리스 노트 수집(release-notes.json)
          release-map suggest               릴리스 항목 ↔ API 패밀리 매핑 제안
          diff --from x --to y              버전 사이 공개 API 변경
          usage [--chapter Cnn]             빌드된 코드의 CsCheck API 사용(usage.json)
          coverage [--planned] [--check]    API 커버리지(coverage.json)

        SSOT
          ssot validate | ssot schema       SSOT 교차 검증 / JSON Schema 생성
          scaffold [--verify]               lab, capstone 뼈대 생성 / 자기완결 규칙 검사
          render [--verify]                 생성물 일괄 생성 / 최신성 검사
          terms [--changed|--chapter|--part] [--strict]   용어 린트
          sources rehash | sources drift    출처 해시 계산 / 드리프트 보고
          upstream fetch --version x        nuspec의 빌드 커밋으로 reference/와 upstream, 패키지 버전 갱신(rehash는 하지 않음)
          rules                             OrderFlow 규칙서 ↔ 테스트, 명세 인용문
          verify-book [--chapter Cnn] [--appendix]       본문 완성도, 링크
          encoding                          인코딩 정책(*.ps1은 UTF-8 BOM, 그 밖의 텍스트는 BOM 없음)
          csharp [--changed]                C# 15 문법 강제(CB###): goto, this 확장 메서드, new List(cap), _ => throw, null 검사 대입, 백킹 필드

        게이트
          gate record --level L --target T --results f [--promote S]   게이트 판정, 기록, 상태 승격
          ledger                            테스트 원장(삭제, Skip, Explicit)
          reference [hash]                  reference 트리 해시 기준선 대조
          gates                             게이트 정의 해시 기준선 대조
          progress [--complete]             PROGRESS 완료 표시의 근거
          status --min S [--part Pn]        장 상태 하한
          contract Cnn --trx dir            장 계약
          check [--summary] [--all]         검사 묶음
          selftest                          게이트 자기 검증(임시 복사본에 실수 주입)
        """;
}
