using CsCheck;
using CsCheckBook.Common;

namespace CsCheckBook.C00.Examples;

[Property("Chapter", "C00")]
public class FirstSampleExamples
{
    // <snippet id="C00-first-sample">
    [Test, Property("Objective", "C00-O1")]
    public void Adding_zero_does_not_change_an_integer()
    {
        Gen.Int.Sample(value => value + 0 == value);
    }
    // </snippet>

    [Test, Property("Objective", "C00-O2")]
    public void WriteLine_goes_to_the_test_output()
    {
        Gen.Int[0, 9].Sample(i => i is >= 0 and <= 9, writeLine: Out.WriteLine, iter: 10);
    }
}
