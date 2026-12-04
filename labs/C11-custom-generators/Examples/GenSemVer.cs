using CsCheck;
using CsCheckBook.C11.Sut;

namespace CsCheckBook.C11.Examples;

// <snippet id="C11-custom-gen">
/// <summary>
/// Gen&lt;T&gt;를 직접 구현한 SemVer 생성기입니다. 규약은 셋입니다.
/// (1) 난수는 넘겨받은 pcg에서만 뽑습니다(결정론). (2) 값과 함께 크기(size)를 내보냅니다. 크기가 작을수록 단순한 값입니다.
/// (3) min보다 이미 커졌으면 남은 작업을 건너뛰고 default를 돌려줍니다(조기 중단). 축소 중에 엔진이 min을 넘깁니다.
/// </summary>
public sealed class GenSemVer : Gen<SemVer>
{
    static readonly string[] Alphas = ["alpha", "beta", "rc"];

    public override SemVer Generate(PCG pcg, Size? min, out Size size)
    {
        // 첫째 기준: 프리릴리스 식별자 수. 릴리스(0개)가 가장 단순합니다.
        var count = (int)pcg.Next(3);
        size = new Size((ulong)count);
        if (Size.IsLessThan(min, size)) return default!;

        // 둘째 기준: 코어 버전의 크기.
        int major = (int)pcg.Next(4), minor = (int)pcg.Next(4), patch = (int)pcg.Next(10);
        size.Append(new Size((ulong)(major * 100 + minor * 10 + patch)));
        if (Size.IsLessThan(min, size)) return default!;

        // 셋째 기준: 식별자 크기의 합. 숫자 식별자가 문자 식별자보다 단순합니다.
        var ids = new Size(0);
        var pre = new string[count];
        for (var i = 0; i < count; i++)
        {
            if (pcg.Next(2) == 0)
            {
                var n = pcg.Next(12);
                pre[i] = n.ToString(System.Globalization.CultureInfo.InvariantCulture);
                ids.Add(new Size(n));
            }
            else
            {
                var a = pcg.Next((uint)Alphas.Length);
                pre[i] = Alphas[a];
                ids.Add(new Size(100 + a));
            }
        }
        size.Append(ids);
        return new SemVer(major, minor, patch, pre);
    }
}
// </snippet>
