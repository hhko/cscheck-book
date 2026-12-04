using CsCheck;

namespace CsCheckBook.C01.Examples;

[Property("Chapter", "C01")]
public class TestStyleExamples
{
    // <snippet id="C01-test-styles">
    /// <summary>CsCheck가 지원하는 테스트 스타일과 진입점, 다루는 장입니다.</summary>
    static readonly (string Style, Type Owner, string Entry, string Chapters)[] Styles =
    [
        ("random", typeof(Check), nameof(Check.Sample), "C02~C13"),
        ("model-based", typeof(Check), nameof(Check.SampleModelBased), "C14"),
        ("metamorphic", typeof(Check), nameof(Check.SampleMetamorphic), "C15"),
        ("parallel", typeof(Check), nameof(Check.SampleParallel), "C16"),
        ("regression", typeof(Check), nameof(Check.Hash), "C18"),
        ("equality", typeof(Check), nameof(Check.Equality), "C19"),
        ("performance", typeof(Check), nameof(Check.Faster), "C20"),
        ("causal profiling", typeof(Causal), nameof(Causal.Profile), "C21"),
        ("spec", typeof(Spec), nameof(Spec.From), "C22~C26"),
    ];
    // </snippet>

    [Test, Property("Objective", "C01-O5")]
    public async Task Each_test_style_has_a_public_entry_point()
    {
        foreach (var (style, owner, entry, _) in Styles)
        {
            var found = owner.GetMethods().Any(m => m.IsPublic && m.IsStatic && m.Name == entry);
            await Assert.That(found).IsTrue().Because(style + " 스타일의 진입점 " + owner.Name + "." + entry + "가 있어야 합니다");
        }
    }
}
