using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using CsCheckBook.Tools.Api;
using CsCheckBook.Tools.Content;
using CsCheckBook.Tools.Gates;
using CsCheckBook.Tools.Generation;
using CsCheckBook.Tools.Model;
using CsCheckBook.Tools.Policy;
using CsCheckBook.Tools.Sources;
using CsCheckBook.Tools.Tasks;

namespace CsCheckBook.Tools.Core;

internal static class Cli
{
    public static async Task<int> RunAsync(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        if (RuntimeProblem(RuntimeFeature.IsDynamicCodeSupported, JsonSerializer.IsReflectionEnabledByDefault) is { } problem)
        {
            Console.Error.WriteLine("오류: " + problem);
            return 1;
        }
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
                "usage" when a.Has("refresh") => await RunCommands.UsageRefreshAsync(a),
                "usage" => UsageCommand.Run(a),
                "coverage" => CoverageCommand.Run(a),
                "ssot" => ValidateCommand.Run(a),
                "scaffold" => ScaffoldCommand.Run(a),
                "render" => RenderCommand.Run(a),
                "terms" => TermsCommand.Run(a),
                "sources" => SourcesCommand.Run(a),
                "upstream" when a.Sub() == "update" => await RunCommands.UpstreamUpdateAsync(a),
                "upstream" => await UpstreamCommand.RunAsync(a),
                "rules" => BookCommands.Rules(a),
                "verify-book" => BookCommands.VerifyBook(a),
                "gate" when a.Sub() == "record" => GateCommands.Record(a),
                "gate" => await GateRunCommand.RunAsync(a),
                "ledger" => GateCommands.Ledger(a),
                "reference" => GateCommands.Reference(a),
                "gates" => GateCommands.GatesDef(a),
                "progress" => GateCommands.Progress(a),
                "status" => GateCommands.Status(a),
                "contract" => GateCommands.Contract(a),
                "csharp" => CSharpLintCommand.Run(a),
                "encoding" => EncodingCommand.Run(a),
                "scripts" => ScriptsCommand.Run(a),
                "check" when a.Has("full") => await RunCommands.CheckFullAsync(a),
                "check" => CheckCommand.Run(a),
                "build" => RunCommands.Build(a),
                "test" => RunCommands.Test(a),
                "exercise" => RunCommands.Exercise(a),
                "list" => RunCommands.List(a),
                "clean" => RunCommands.Clean(a),
                "api" => await RunCommands.ApiAsync(a),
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

    /// <summary>
    /// 파일 기반 앱의 기본값(PublishAot=true)은 동적 코드와 리플렉션 JSON을 끕니다. 그 상태로 돌면 명령 중간에 처리되지 않은 예외로 끝나므로
    /// 시작할 때 확인합니다. SDK가 바뀌어 기본값이 달라져도 여기서 드러납니다(D-042).
    /// </summary>
    internal static string? RuntimeProblem(bool dynamicCode, bool jsonReflection) =>
        dynamicCode && jsonReflection ? null
        : "실행 환경에서 동적 코드나 리플렉션 JSON이 꺼져 있습니다. tasks.cs의 #:property PublishAot=false가 빠졌거나 SDK 기본값이 바뀌었습니다";

    static int Fail(string message)
    {
        Console.Error.WriteLine(message);
        return 1;
    }

    const string Help = """
        CsCheckBook.Tools: 교재 저장소 작업(빌드, 테스트, 과제), SSOT 검증, 생성, API 인벤토리 도구
        실행: dotnet tasks.cs -- <명령>   (Linux, macOS: ./tasks.cs <명령>)
        외부 명령을 돌리는 명령은 실행할 명령을 먼저 출력하고, --dry-run이면 출력만 합니다.

        빌드와 테스트
          build [--chapter Cnn | --part Pn | --capstone | --tools] [--config C]           빌드(기본 전체, Release)
          test [--chapter Cnn | --part Pn | --capstone | --tools] [--kind K] [--slow]
               [--filter F] [--coverage] [--list] [--skip-build] [--results-dir d]   테스트(과제 스텁과 Slow 제외가 기본), TRX 합계
          exercise Cnn-Ek [--solution] [--skip-build] | exercise --chapter Cnn --list   과제 하나 실행 / 장의 과제 목록
          list [--part Pn | --chapter Cnn]                장, 과제, 상태 목록
          clean [--chapter Cnn]                           bin, obj, TestResults 삭제
          check --full [--slow]                           빌드, 테스트, check --all을 차례로

        API 인벤토리
          snapshot [--version x]            공개 API 기준선(api.txt, manifest.json)
          release-notes [--version x]       NuGet nuspec 릴리스 노트 수집(release-notes.json)
          release-map suggest               릴리스 항목 ↔ API 패밀리 매핑 제안
          diff --from x --to y              버전 사이 공개 API 변경
          usage [--chapter Cnn] [--config C]  빌드된 코드의 CsCheck API 사용(usage.json)
          usage --verify                    usage.json이 지금 코드에서 모은 것인지(원본 해시)
          usage --refresh [--dry-run]       바뀐 프로젝트만 빌드하고 usage, coverage를 다시 모음
          coverage [--planned] [--check]    API 커버리지(coverage.json)
          coverage --verify                 coverage.json이 지금 usage.json, ssot와 맞는지
          api [--refresh] [--planned] [--skip-build] | api --version x [--diff-from y]   빌드, usage, coverage 묶음 / 새 버전 기준선과 차이

        SSOT
          ssot validate | ssot schema       SSOT 교차 검증 / JSON Schema 생성
          scaffold [--verify]               lab, capstone 뼈대 생성 / 자기완결 규칙 검사
          render [--verify]                 생성물 일괄 생성 / 최신성 검사
          terms [--changed|--chapter|--part] [--strict]   용어 린트
          sources rehash | sources drift    출처 해시 계산 / 드리프트 보고
          upstream fetch --version x        nuspec의 빌드 커밋으로 reference/와 upstream, 패키지 버전 갱신(rehash는 하지 않음)
          upstream restore                  sources.yaml에 기록된 upstream 커밋으로 reference/CsCheck 받기(CI, 새 클론)
          upstream update --version x       fetch 뒤 ssot validate, sources drift와 사람이 할 다음 단계 안내(D-037)
          rules                             OrderFlow 규칙서 ↔ 테스트, 명세 인용문
          verify-book [--chapter Cnn] [--appendix]       본문 완성도, 링크
          scripts                           스크립트 정책(셸 스크립트 금지, 옮기는 중인 목록만 허용)
          encoding                          인코딩 정책(*.ps1은 UTF-8 BOM, 그 밖의 텍스트는 BOM 없음)
          csharp [--changed]                C# 15 문법 강제(CB###): goto, this 확장 메서드, new List(cap), _ => throw, null 검사 대입, 백킹 필드

        게이트
          gate --turn | --chapter Cnn [--promote verified|written] | --part Pn | --stage n [--dry-run]
                                            ssot/gates.yaml의 단계를 실행하고 기록, 승격(book/gate-log.jsonl)
          gate record --level L --target T --results f [--promote S]   단계 결과 파일로 게이트 판정, 기록, 상태 승격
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
