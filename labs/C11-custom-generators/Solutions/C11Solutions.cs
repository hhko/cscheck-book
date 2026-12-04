using System.Globalization;
using CsCheck;
using CsCheckBook.C11.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C11.Solutions;

public class C11Solutions
{
    /// <summary>식별자 수 → 코어 → 식별자 순으로 크기를 쌓는 SemVer 생성기입니다.</summary>
    sealed class Versions : Gen<SemVer>
    {
        public override SemVer Generate(PCG pcg, Size? min, out Size size)
        {
            var count = (int)pcg.Next(3);
            size = new Size((ulong)count);
            if (Size.IsLessThan(min, size)) return default!;
            int major = (int)pcg.Next(3), minor = (int)pcg.Next(3), patch = (int)pcg.Next(12);
            size.Append(new Size((ulong)(major * 1_000 + minor * 100 + patch)));
            if (Size.IsLessThan(min, size)) return default!;
            var ids = new Size(0);
            var pre = new string[count];
            for (var i = 0; i < count; i++)
            {
                var n = pcg.Next(15);
                // 0~11은 숫자 식별자, 12~14는 문자 식별자입니다.
                pre[i] = n < 12 ? n.ToString(CultureInfo.InvariantCulture) : ((string[])["alpha", "beta", "rc"])[n - 12];
                ids.Add(new Size(n));
            }
            size.Append(ids);
            return new SemVer(major, minor, patch, pre);
        }
    }

    static readonly Versions Gen1 = new();

    [Test, Property("Exercise", "C11-E1"), Property("Objective", "C11-O1"), Property("Objective", "C11-O3")]
    public void Custom_semver_generator()
    {
        Gen1.Sample(v => SemVer.Parse(v.ToString()).ToString() == v.ToString());
    }

    [Test, Property("Exercise", "C11-E2"), Property("Objective", "C11-O2"), Property("Objective", "C11-O4")]
    public async Task Pcg_replays_from_its_seed()
    {
        var pcg = new PCG(3, 42);
        var copy = PCG.Parse(pcg.ToString());
        uint[] a = [.. Enumerable.Range(0, 5).Select(_ => pcg.Next(1_000))];
        uint[] b = [.. Enumerable.Range(0, 5).Select(_ => copy.Next(1_000))];
        await Assert.That(b).IsEquivalentTo(a);

        Gen.Seed.Sample(seed =>
        {
            var (x, y) = (PCG.Parse(seed), PCG.Parse(seed));
            return x.Next64() == y.Next64() && x.Stream == y.Stream;
        });
    }

    static int Sign(int c) => Math.Sign(c);

    [Test, Property("Exercise", "C11-E3"), Property("Objective", "C11-O1")]
    public void Properties_kill_all_semver_mutants()
    {
        MutantAssert.KillsAll<Func<SemVer, SemVer, int>>(compare =>
        {
            // 반대칭과 규칙별 성질을 같은 생성기로 검사합니다.
            Gen1.Select(Gen1).Sample((a, b) => Sign(compare(a, b)) == -Sign(compare(b, a)));
            Gen1.Sample(v => v.PreRelease.Length == 0 || compare(v with { PreRelease = [] }, v) > 0);
            Gen1.Sample(v => v.PreRelease.Length == 0 || compare(v, v with { PreRelease = [.. v.PreRelease, "1"] }) < 0);
            Gen.Select(Gen.Int[0, 20], Gen.Int[0, 20]).Sample((n, m) =>
                Sign(compare(SemVer.Parse($"1.0.0-{n}"), SemVer.Parse($"1.0.0-{m}"))) == Sign(n.CompareTo(m)));
            Gen.Int[0, 20].Sample(n => compare(SemVer.Parse($"1.0.0-{n}"), SemVer.Parse("1.0.0-alpha")) < 0);
        }, SemVer.Compare, SemVerMutants.All);
    }
}
