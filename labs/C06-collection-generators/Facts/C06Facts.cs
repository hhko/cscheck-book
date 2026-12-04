using System.Reflection;
using CsCheck;

namespace CsCheckBook.C06.Facts;

[Property("Chapter", "C06")]
public class C06Facts
{
    [Test, Property("Qa", "C06-F1"), Property("Objective", "C06-O4")]
    public async Task Array_is_an_extension_property_not_a_member_of_Gen()
    {
        // Gen<T>에는 Array 프로퍼티가 없습니다. 그래서 using CsCheck;가 없으면 컴파일러가 CS1061을 냅니다.
        await Assert.That(typeof(Gen<int>).GetProperty("Array", BindingFlags.Public | BindingFlags.Instance)).IsNull();

        // Array, List, HashSet은 정적 클래스 GenExtensions의 확장 블록이 정의합니다(접근자는 정적 메서드로 컴파일됩니다).
        var accessors = typeof(GenExtensions).GetMethods(BindingFlags.Public | BindingFlags.Static).Select(m => m.Name).ToHashSet();
        await Assert.That(accessors).Contains("get_Array");
        await Assert.That(accessors).Contains("get_List");
        await Assert.That(accessors).Contains("get_HashSet");
    }
}
