using System.Globalization;
using System.Xml.Linq;

namespace CsCheckBook.Tools.Tasks;

/// <summary>TRX 합계입니다. 실패에는 error, timeout, aborted를 더합니다.</summary>
internal sealed record TrxCounts(int Total, int Passed, int Failed, int Skipped, int Files)
{
    /// <summary>게이트가 이 줄을 읽어 테스트 합계를 기록합니다(GateCommands.TestSummary). 형식을 바꾸지 않습니다.</summary>
    public override string ToString() => $"total: {Total} succeeded: {Passed} failed: {Failed} skipped: {Skipped}";

    public static TrxCounts Read(string dir)
    {
        TrxCounts sum = new(0, 0, 0, 0, 0);
        if (!Directory.Exists(dir)) return sum;
        foreach (var file in Directory.EnumerateFiles(dir, "*.trx", SearchOption.AllDirectories))
        {
            var counters = XDocument.Load(file).Descendants().FirstOrDefault(e => e.Name.LocalName == "Counters");
            int N(string name) => int.TryParse(counters?.Attribute(name)?.Value, CultureInfo.InvariantCulture, out var v) ? v : 0;
            sum = new(sum.Total + N("total"), sum.Passed + N("passed"), sum.Failed + N("failed") + N("error") + N("timeout") + N("aborted"), sum.Skipped + N("notExecuted"), sum.Files + 1);
        }
        return sum;
    }
}
