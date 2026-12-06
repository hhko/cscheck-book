using System.Text.RegularExpressions;
using CsCheckBook.Tools.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace CsCheckBook.Tools.Policy;

/// <summary>
/// C# 15 문법 강제(D-017). IDE 분석기가 다루지 않는 C# 14, 15 규칙을 구문 트리로 검사한다.
/// 대상: labs, capstone, ssot/templates, tools의 .cs와 .csproj (bin, obj 제외), 저장소 루트의 .cs(진입점 tasks.cs, D-042).
/// #!로 시작하는 파일은 파일 기반 앱으로 파싱합니다(#: 지시문 허용).
/// </summary>
internal static partial class CSharpLintCommand
{
    public static readonly CSharpParseOptions Parse = new(LanguageVersion.CSharp15);

    /// <summary>파일 기반 앱(#!, #: 지시문)용 파싱 옵션입니다.</summary>
    public static readonly CSharpParseOptions FileBased = Parse.WithFeatures([new("FileBasedProgram", "true")]);

    /// <summary>파일 기반 앱에서 허용하는 #:property입니다. 규칙을 끄거나 언어 버전, 경고 처리를 바꾸는 속성은 막습니다(CB105).</summary>
    static readonly HashSet<string> AllowedFileProperties = [with(StringComparer.Ordinal), "PublishAot=false"];

    static readonly string[] Roots = ["labs", "capstone", "ssot/templates", "tools"];

    /// <summary>with(...) 인자를 받는 컬렉션 식 대상 타입(Add가 있는 컬렉션).</summary>
    static readonly HashSet<string> WithTargets = [with(StringComparer.Ordinal), "List", "HashSet", "SortedSet", "ConcurrentBag", "Dictionary", "SortedDictionary", "ConcurrentDictionary"];

    public static int Run(Args a)
    {
        var files = a.Has("changed") ? (Git.ChangedFiles() ?? []).Where(f => f.EndsWith(".cs", StringComparison.Ordinal) || f.EndsWith(".csproj", StringComparison.Ordinal)).Select(f => Repo.P(f)).Where(File.Exists) : AllFiles();
        return Check(files).Report("csharp", a.Has("quiet"));
    }

    public static IEnumerable<string> AllFiles() =>
        Directory.EnumerateFiles(Repo.Root, "*.cs", SearchOption.TopDirectoryOnly).Concat(
        Roots.Select(r => Repo.P(r)).Where(Directory.Exists)
            .SelectMany(d => Directory.EnumerateFiles(d, "*.*", SearchOption.AllDirectories))
            .Where(f => (f.EndsWith(".cs", StringComparison.Ordinal) || f.EndsWith(".csproj", StringComparison.Ordinal) || f.EndsWith(".template", StringComparison.Ordinal))
                && !Excluded().IsMatch(f.Replace('\\', '/'))));

    public static Diagnostics Check(IEnumerable<string> files)
    {
        var d = new Diagnostics();
        foreach (var full in files)
        {
            var path = Repo.Rel(full);
            var text = File.ReadAllText(full);
            if (full.EndsWith(".cs", StringComparison.Ordinal)) CheckSource(d, path, text);
            else CheckProject(d, path, text);
        }
        return d;
    }

    internal static void CheckProject(Diagnostics d, string path, string text)
    {
        if (LangVersionProp().IsMatch(text)) d.Error(path, "CB100 프로젝트에서 LangVersion을 바꾸지 않습니다(Directory.Build.props의 15 고정)");
        if (Regex.IsMatch(text, @"<NoWarn>[^<]*\bIDE\d", RegexOptions.IgnoreCase)) d.Error(path, "CB101 NoWarn으로 IDE 규칙을 끄지 않습니다");
        if (Regex.IsMatch(text, @"<EnforceCodeStyleInBuild>\s*false", RegexOptions.IgnoreCase)) d.Error(path, "CB102 EnforceCodeStyleInBuild를 끄지 않습니다");
        if (Regex.IsMatch(text, @"<TargetFrameworks?>(?!net11\.0<)", RegexOptions.IgnoreCase)) d.Error(path, "CB103 대상 프레임워크는 net11.0입니다(Directory.Build.props 상속)");
    }

    public static void CheckSource(Diagnostics d, string path, string text)
    {
        var fileBased = text.StartsWith("#!", StringComparison.Ordinal);
        var tree = CSharpSyntaxTree.ParseText(text, fileBased ? FileBased : Parse, path);
        var root = tree.GetRoot();
        string At(SyntaxNode n) => $"{path}:{n.GetLocation().GetLineSpan().StartLinePosition.Line + 1}";
        if (fileBased)
            foreach (var property in FileProperty().Matches(text).Select(m => m.Groups[1].Value).Where(p => !AllowedFileProperties.Contains(p)))
                d.Error(path, $"CB105 파일 기반 앱에서 #:property {property}는 쓰지 않습니다(허용: {string.Join(", ", AllowedFileProperties)}). 규칙, 언어 버전, 경고 처리는 Directory.Build.props가 정합니다");
        foreach (var e in tree.GetDiagnostics().Where(x => x.Severity == DiagnosticSeverity.Error))
            d.Error($"{path}:{e.Location.GetLineSpan().StartLinePosition.Line + 1}", "CB000 C# 15로 파싱되지 않습니다(preview 문법 금지): " + e.GetMessage(System.Globalization.CultureInfo.InvariantCulture));
        foreach (var t in root.DescendantTrivia().Where(t => t.IsKind(SyntaxKind.PragmaWarningDirectiveTrivia)))
            if (t.ToString().Contains("disable", StringComparison.Ordinal) && Regex.IsMatch(t.ToString(), @"\bIDE\d")) d.Error(path, "CB104 #pragma로 IDE 규칙을 끄지 않습니다");
        foreach (var attr in root.DescendantNodes().OfType<AttributeSyntax>())
            if (attr.Name.ToString().EndsWith("SuppressMessage", StringComparison.Ordinal) && attr.ToString().Contains("IDE", StringComparison.Ordinal)) d.Error(At(attr), "CB104 SuppressMessage로 IDE 규칙을 끄지 않습니다");

        // CB001 goto → 레이블 break/continue (C# 15)
        foreach (var g in root.DescendantNodes().OfType<GotoStatementSyntax>().Where(g => g.IsKind(SyntaxKind.GotoStatement)))
            d.Error(At(g), "CB001 goto 대신 레이블 break/continue를 씁니다(C# 15)");

        // CB002 this 매개변수 확장 메서드 → extension 블록 (C# 14)
        foreach (var m in root.DescendantNodes().OfType<MethodDeclarationSyntax>())
            if (m.ParameterList.Parameters.FirstOrDefault()?.Modifiers.Any(SyntaxKind.ThisKeyword) == true)
                d.Error(At(m), $"CB002 확장 메서드 {m.Identifier.Text}는 extension(...) 블록으로 선언합니다(C# 14)");

        // CB003 용량, 비교자 생성자 → 컬렉션 식 with(...) (C# 15)
        foreach (var o in root.DescendantNodes().OfType<BaseObjectCreationExpressionSyntax>())
        {
            var name = o switch
            {
                ObjectCreationExpressionSyntax { Type: GenericNameSyntax gn } => gn.Identifier.Text,
                ObjectCreationExpressionSyntax { Type: QualifiedNameSyntax { Right: GenericNameSyntax qn } } => qn.Identifier.Text,
                ImplicitObjectCreationExpressionSyntax => TargetTypeName(o),
                _ => null,
            };
            if (name is not null && WithTargets.Contains(name))
                d.Error(At(o), $"CB003 new {name}<…>(…) 대신 컬렉션 식 [], [with(…), …], [.. source]를 씁니다(C# 15)");
        }

        // CB004 타입 패턴 switch의 _ => throw → union, closed 계층으로 완전성 (C# 15)
        foreach (var sw in root.DescendantNodes().OfType<SwitchExpressionSyntax>())
        {
            var typed = sw.Arms.Count(arm => arm.Pattern is DeclarationPatternSyntax or TypePatternSyntax or RecursivePatternSyntax { Type: not null });
            var throwingDiscard = sw.Arms.Any(arm => arm.Pattern is DiscardPatternSyntax && arm.Expression is ThrowExpressionSyntax);
            if (typed >= 2 && throwingDiscard)
                d.Error(At(sw), "CB004 타입별 분기에 _ => throw를 두지 말고 union 또는 closed 계층으로 완전성을 컴파일러가 확인하게 합니다(C# 15)");
        }

        // CB005 if (x != null) x.P = v; → x?.P = v; (C# 14)
        foreach (var ifs in root.DescendantNodes().OfType<IfStatementSyntax>().Where(i => i.Else is null))
        {
            var checkedExpr = NullChecked(ifs.Condition);
            if (checkedExpr is null) continue;
            var stmt = ifs.Statement is BlockSyntax { Statements.Count: 1 } b ? b.Statements[0] : ifs.Statement;
            if (stmt is ExpressionStatementSyntax { Expression: AssignmentExpressionSyntax asg }
                && asg.Left is MemberAccessExpressionSyntax ma && ma.Expression.ToString() == checkedExpr)
                d.Error(At(ifs), $"CB005 null 검사 뒤 대입은 {checkedExpr}?.{ma.Name} = … 로 씁니다(C# 14 null 조건 대입)");
        }

        // CB006 프로퍼티 하나만 쓰는 백킹 필드 → field 키워드 (C# 14)
        foreach (var type in root.DescendantNodes().OfType<TypeDeclarationSyntax>())
            foreach (var field in type.Members.OfType<FieldDeclarationSyntax>())
            {
                if (field.Modifiers.Any(m => m.Kind() is SyntaxKind.PublicKeyword or SyntaxKind.InternalKeyword or SyntaxKind.ProtectedKeyword or SyntaxKind.ConstKeyword)) continue;
                if (field.Declaration.Variables.Count != 1) continue;
                var fname = field.Declaration.Variables[0].Identifier.Text;
                var uses = type.DescendantNodes().OfType<IdentifierNameSyntax>().Where(i => i.Identifier.Text == fname).ToList();
                if (uses.Count == 0) continue;
                var owners = uses.Select(u => u.FirstAncestorOrSelf<PropertyDeclarationSyntax>()).ToList();
                if (owners.Any(o => o is null) || owners.Distinct().Count() != 1) continue;
                var prop = owners[0]!;
                if (prop.AccessorList is null || prop.Modifiers.Any(SyntaxKind.StaticKeyword) != field.Modifiers.Any(SyntaxKind.StaticKeyword)) continue;
                d.Error(At(field), $"CB006 {fname}은 {prop.Identifier.Text}에서만 쓰이므로 field 키워드로 바꿉니다(C# 14)");
            }
    }

    static string? TargetTypeName(SyntaxNode n) => n.Parent switch
    {
        EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax { Type: GenericNameSyntax g } } } => g.Identifier.Text,
        EqualsValueClauseSyntax { Parent: PropertyDeclarationSyntax { Type: GenericNameSyntax g } } => g.Identifier.Text,
        _ => null,
    };

    static string? NullChecked(ExpressionSyntax condition) => condition switch
    {
        BinaryExpressionSyntax { RawKind: (int)SyntaxKind.NotEqualsExpression, Right: LiteralExpressionSyntax { RawKind: (int)SyntaxKind.NullLiteralExpression } } b => b.Left.ToString(),
        IsPatternExpressionSyntax { Pattern: UnaryPatternSyntax { Pattern: ConstantPatternSyntax { Expression: LiteralExpressionSyntax { RawKind: (int)SyntaxKind.NullLiteralExpression } } } } p => p.Expression.ToString(),
        _ => null,
    };

    [GeneratedRegex(@"^#:property[ \t]+(\S+)[ \t]*\r?$", RegexOptions.Multiline)]
    private static partial Regex FileProperty();

    [GeneratedRegex(@"/(bin|obj|TestResults|artifacts)/")]
    private static partial Regex Excluded();

    [GeneratedRegex(@"<LangVersion>", RegexOptions.IgnoreCase)]
    private static partial Regex LangVersionProp();
}
