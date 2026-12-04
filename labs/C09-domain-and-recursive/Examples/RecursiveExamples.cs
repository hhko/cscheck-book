using CsCheck;
using CsCheckBook.C09.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C09.Examples;

[Property("Chapter", "C09")]
public class RecursiveExamples
{
    const int MaxDepth = 4;

    static readonly Gen<Expr> Leaf = Gen.OneOf<Expr>(Gen.Int[-3, 3].Select(i => (Expr)new Num(i)), Gen.Const<Expr>(new Var()));

    // <snippet id="C09-recursive">
    /// <summary>깊이 i가 MaxDepth에 닿으면 잎만 만듭니다. 그 전에는 자기 자신(self)으로 하위 식을 만듭니다.</summary>
    internal static readonly Gen<Expr> Exprs = Gen.Recursive<Expr>((depth, self) => depth >= MaxDepth
        ? Leaf
        : Gen.Frequency(
            (2, Leaf),
            (1, Gen.Select(self, self, (l, r) => (Expr)new Add(l, r))),
            (1, Gen.Select(self, self, (l, r) => (Expr)new Mul(l, r)))));
    // </snippet>

    static int Depth(Expr e) => e switch
    {
        Num or Var => 0,
        Add a => 1 + Math.Max(Depth(a.Left), Depth(a.Right)),
        Mul m => 1 + Math.Max(Depth(m.Left), Depth(m.Right)),
    };

    [Test, Property("Objective", "C09-O2")]
    public void Recursive_generator_respects_the_depth_limit()
    {
        Exprs.Sample(e => Depth(e) <= MaxDepth);
    }

    [Test, Property("Objective", "C09-O2")]
    public void Simplify_keeps_the_value_and_never_grows()
    {
        Exprs.Select(Gen.Int[-100, 100]).Sample((e, x) =>
            ExprTree.Eval(ExprTree.Simplify(e), x) == ExprTree.Eval(e, x)
            && ExprTree.Size(ExprTree.Simplify(e)) <= ExprTree.Size(e));
    }

    [Test, Property("Objective", "C09-O2")]
    public async Task Recursive_expressions_find_the_zero_multiplication_bug()
    {
        var e = ShouldFail.With(() => Exprs.Select(Gen.Int[-100, 100]).Sample((ex, x) =>
            ExprTree.Eval(ExprTreeBug1.Simplify(ex), x) == ExprTree.Eval(ex, x), iter: 1_000));
        await Assert.That(e.Message).IsNotEmpty();
    }

    // <snippet id="C09-genmap">
    [Test, Property("Objective", "C09-O2")]
    public void GenMap_rewrites_each_recursive_child()
    {
        // GenMap은 재귀 호출이 만든 하위 값(과 크기)을 바꿉니다. 여기서는 하위 식의 상수 0을 1로 바꿔
        // 최상위 식이 아닌 곳에는 0이 나오지 않게 합니다.
        GenMap<Expr> noZeroChildren = (Expr child, ref Size size) => child is Num { Value: 0 } ? new Num(1) : child;
        var gen = Gen.Recursive<Expr>((depth, self) => depth >= 3
            ? Leaf
            : Gen.Select(self, self, (l, r) => (Expr)new Add(l, r)), noZeroChildren);
        gen.Sample(e => e is Add a && a.Left is not Num { Value: 0 } && a.Right is not Num { Value: 0 });
    }
    // </snippet>
}
