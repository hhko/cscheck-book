using System.Text;
using System.Text.Json;
using CsCheck;

namespace CsCheckBook.C13.Examples;

[Property("Chapter", "C13")]
public class LoggingExamples
{
    // <snippet id="C13-tyche">
    [Test, Property("Objective", "C13-O4")]
    public async Task Tyche_logger_writes_one_json_line_per_test_case()
    {
        // Tyche(표본 시각화 도구) 형식으로 표본마다 JSON 한 줄을 씁니다. 기본은 파일이고, 여기서는 메모리에 씁니다.
        using var stream = new MemoryStream();
        var writer = new StreamWriter(stream) { AutoFlush = true };
        var logger = Logging.CreateTycheLogger(writer: writer);
        Gen.Int[0, 9].Sample(i => i < 10, iter: 20, logger: logger);
        logger.Dispose(); // 남은 기록을 모두 씁니다.

        var lines = Encoding.UTF8.GetString(stream.ToArray()).Split('\n', StringSplitOptions.RemoveEmptyEntries);
        var cases = lines.Select(l => JsonDocument.Parse(l).RootElement)
            .Where(e => e.GetProperty("type").GetString() == "test_case").ToArray();
        await Assert.That(cases.Length).IsEqualTo(20);
        await Assert.That(cases.All(e => e.GetProperty("status").GetString() == "passed")).IsTrue();
    }
    // </snippet>

    [Test, Property("Objective", "C13-O4")]
    public async Task Custom_logger_wraps_the_assert()
    {
        var logger = new CountingLogger();
        // Sample은 logger.WrapAssert로 검사 함수를 감쌉니다. 직접 감싸 써도 같습니다.
        Gen.Int[0, 99].Sample(i => i < 100, iter: 50, logger: logger);
        ISampleLogger asInterface = logger;
        var wrapped = asInterface.WrapAssert<int>(i => i % 2 == 0);
        _ = wrapped(1);
        await Assert.That(logger.Passed).IsEqualTo(50);
        await Assert.That(logger.Failed).IsEqualTo(1);
    }
}
