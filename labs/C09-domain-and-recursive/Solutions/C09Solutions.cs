using System.Globalization;
using CsCheck;
using CsCheckBook.C09.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C09.Solutions;

public class C09Solutions
{
    sealed record Holding(string Ticker, int Quantity, decimal Price);

    [Test, Property("Exercise", "C09-E1"), Property("Objective", "C09-O1")]
    public void Portfolio_generator_meets_its_constraints()
    {
        string[] tickers = ["AAPL", "MSFT", "SMSN", "TSLA", "NVDA"];
        var price = Gen.Int[1, 1_000_000].Select(cents => cents / 100m);
        var portfolio =
            from chosen in Gen.Shuffle(tickers, 0, tickers.Length)
            from details in Gen.Select(Gen.Int[1, 1_000], price).Array[chosen.Length]
            select chosen.Zip(details, (t, d) => new Holding(t, d.Item1, d.Item2)).ToArray();

        portfolio.Sample(p =>
            p.Select(h => h.Ticker).Distinct().Count() == p.Length
            && p.All(h => h.Quantity >= 1 && h.Price >= 0.01m && decimal.Round(h.Price, 2) == h.Price));
    }

    [Test, Property("Exercise", "C09-E2"), Property("Objective", "C09-O2")]
    public async Task Recursive_generator_finds_the_simplify_bug()
    {
        var leaf = Gen.OneOf<Expr>(Gen.Int[-3, 3].Select(i => (Expr)new Num(i)), Gen.Const<Expr>(new Var()));
        var exprs = Gen.Recursive<Expr>((depth, self) => depth >= 4 ? leaf : Gen.Frequency(
            (2, leaf),
            (1, Gen.Select(self, self, (l, r) => (Expr)new Add(l, r))),
            (1, Gen.Select(self, self, (l, r) => (Expr)new Mul(l, r)))));

        var e = ShouldFail.With(() => exprs.Select(Gen.Int[-100, 100]).Sample((ex, x) =>
            ExprTree.Eval(ExprTreeBug1.Simplify(ex), x) == ExprTree.Eval(ex, x), iter: 1_000));

        // 반례: 0을 곱하는 식(예: (x * 0)과 x ≠ 0). 버그는 0 대신 다른 쪽 식을 남깁니다.
        var last = e.Message.TrimEnd().Split('\n')[^1];
        await Assert.That(last).Contains("* ");
    }

    [Test, Property("Exercise", "C09-E3"), Property("Objective", "C09-O3")]
    public async Task Same_value_different_representation_generator()
    {
        // decimal은 소수 자릿수(scale)를 값과 함께 저장합니다. 1.00m을 곱하면 값은 같고 자릿수만 2 늘어납니다.
        static decimal Scaled(decimal v, int zeros) => v * zeros switch { 0 => 1m, 1 => 1.0m, 2 => 1.00m, _ => 1.000m };
        var pairs = Gen.Select(Gen.Int[0, 10_000], Gen.Int[0, 3], Gen.Int[0, 3],
            (cents, a, b) => (A: Scaled(cents / 100m, a), B: Scaled(cents / 100m, b)));

        pairs.Sample(p => p.A == p.B);
        var differentText = pairs.Array[500].Single().Count(p => p.A.ToString(CultureInfo.InvariantCulture) != p.B.ToString(CultureInfo.InvariantCulture));
        await Assert.That(differentText).IsGreaterThan(100);
    }
}
