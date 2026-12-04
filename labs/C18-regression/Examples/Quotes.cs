using CsCheck;
using CsCheckBook.C18.Sut;

namespace CsCheckBook.C18.Examples;

/// <summary>회귀 고정용 입력: 고정 시드로 만든 견적 목록입니다. 시드가 같으면 실행마다 같은 목록입니다.</summary>
public static class Quotes
{
    public static readonly Gen<Quote> Gen =
        CsCheck.Gen.Select(CsCheck.Gen.Int[1, 100], CsCheck.Gen.Int[1, 100_000], CsCheck.Gen.Int[0, 50], CsCheck.Gen.Int[0, 25],
            (qty, cents, discount, tax) => new Quote(qty, cents / 100m, discount / 100m, tax / 100m));

    public static Quote[] Fixed(int count = 1_000)
    {
        var pcg = PCG.Parse("5a7zcxHI4Eg0");
        Gen<Quote> gen = Gen;
        return [.. Enumerable.Range(0, count).Select(i => gen.Generate(pcg, null, out _))];
    }
}
