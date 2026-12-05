namespace CsCheckBook.C26.Sut;

/// <summary>
/// 철학자 셋의 단계입니다. 0은 생각 중, 1은 첫 포크를 든 상태, 2는 두 포크를 들고 먹는 중입니다.
/// 포크 f는 철학자 f의 왼쪽, 철학자 (f + 2) % 3의 오른쪽에 있습니다.
/// </summary>
public readonly record struct Table(int P0, int P1, int P2)
{
    public int this[int p] => p switch { 0 => P0, 1 => P1, _ => P2 };

    public Table With(int p, int stage) => p switch { 0 => this with { P0 = stage }, 1 => this with { P1 = stage }, _ => this with { P2 = stage } };

    public override string ToString() => $"[{P0} {P1} {P2}]";
}

/// <summary>
/// 식사하는 철학자(셋)입니다. 모두 왼쪽 포크부터 들면 셋이 동시에 왼쪽을 들고 영원히 기다립니다.
/// ordered가 참이면 마지막 철학자가 오른쪽부터 들어(자원 순서), 기다림의 고리가 생기지 않습니다.
/// </summary>
public static class DiningPhilosophers
{
    public const int Count = 3;

    public static readonly Table Initial = new(0, 0, 0);

    public static int Left(int p) => p;
    public static int Right(int p) => (p + 1) % Count;

    public static int First(int p, bool ordered) => ordered && p == Count - 1 ? Right(p) : Left(p);
    public static int Second(int p, bool ordered) => ordered && p == Count - 1 ? Left(p) : Right(p);

    /// <summary>포크 f를 든 철학자 수입니다. 1을 넘으면 안 됩니다.</summary>
    public static int Holders(Table t, int fork, bool ordered)
    {
        var n = 0;
        for (var p = 0; p < Count; p++)
            if ((t[p] >= 1 && First(p, ordered) == fork) || (t[p] == 2 && Second(p, ordered) == fork)) n++;
        return n;
    }

    public static bool CanTakeFirst(Table t, int p, bool ordered) => t[p] == 0 && Holders(t, First(p, ordered), ordered) == 0;
    public static bool CanTakeSecond(Table t, int p, bool ordered) => t[p] == 1 && Holders(t, Second(p, ordered), ordered) == 0;
    public static bool CanPutDown(Table t, int p) => t[p] == 2;

    public static Table TakeFirst(Table t, int p) => t.With(p, 1);
    public static Table TakeSecond(Table t, int p) => t.With(p, 2);
    public static Table PutDown(Table t, int p) => t.With(p, 0);
}
