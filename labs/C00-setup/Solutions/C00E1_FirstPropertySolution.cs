using CsCheck;

namespace CsCheckBook.C00.Solutions;

public class C00E1_FirstPropertySolution
{
    [Test, Property("Exercise", "C00-E1"), Property("Objective", "C00-O1")]
    public void Adding_zero_is_identity()
    {
        Gen.Int.Sample(x => x + 0 == x);
    }
}
