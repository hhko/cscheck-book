namespace CsCheckBook.C09.Sut;

/// <summary>정수 수식 트리입니다. 변형은 닫힌 계층이라 switch가 모든 경우를 다루는지 컴파일러가 확인합니다.</summary>
public closed record class Expr;

public sealed record Num(int Value) : Expr
{
    public override string ToString() => Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
}

public sealed record Var : Expr
{
    public override string ToString() => "x";
}

public sealed record Add(Expr Left, Expr Right) : Expr
{
    public override string ToString() => $"({Left} + {Right})";
}

public sealed record Mul(Expr Left, Expr Right) : Expr
{
    public override string ToString() => $"({Left} * {Right})";
}

/// <summary>평가와 단순화입니다. 산술은 int 범위에서 되돌아(unchecked) 계산합니다.</summary>
public static class ExprTree
{
    public static int Eval(Expr e, int x) => unchecked(e switch
    {
        Num n => n.Value,
        Var => x,
        Add a => Eval(a.Left, x) + Eval(a.Right, x),
        Mul m => Eval(m.Left, x) * Eval(m.Right, x),
    });

    public static int Size(Expr e) => e switch
    {
        Num or Var => 1,
        Add a => 1 + Size(a.Left) + Size(a.Right),
        Mul m => 1 + Size(m.Left) + Size(m.Right),
    };

    public static Expr Simplify(Expr e) => Simplify(e, zeroTimesKeepsOther: false);

    internal static Expr Simplify(Expr e, bool zeroTimesKeepsOther) => e switch
    {
        Num or Var => e,
        Add a => (Simplify(a.Left, zeroTimesKeepsOther), Simplify(a.Right, zeroTimesKeepsOther)) switch
        {
            (Num { Value: 0 }, var r) => r,
            (var l, Num { Value: 0 }) => l,
            (Num l, Num r) => new Num(unchecked(l.Value + r.Value)),
            var (l, r) => new Add(l, r),
        },
        Mul m => (Simplify(m.Left, zeroTimesKeepsOther), Simplify(m.Right, zeroTimesKeepsOther)) switch
        {
            (Num { Value: 0 } z, var r) => zeroTimesKeepsOther ? r : z,
            (var l, Num { Value: 0 } z) => zeroTimesKeepsOther ? l : z,
            (Num { Value: 1 }, var r) => r,
            (var l, Num { Value: 1 }) => l,
            (Num l, Num r) => new Num(unchecked(l.Value * r.Value)),
            var (l, r) => new Mul(l, r),
        },
    };
}

/// <summary>0을 곱하는 식을 0이 아니라 다른 쪽 식으로 바꿉니다.</summary>
public static class ExprTreeBug1
{
    public static Expr Simplify(Expr e) => ExprTree.Simplify(e, zeroTimesKeepsOther: true);
}
