using System.Reflection;
using CsCheck;

namespace CsCheckBook.C17.Facts;

[Property("Chapter", "C17")]
public class C17Facts
{
    /// <summary>
    /// C17-F1: Gen.Operation(단일 상태)에 async 람다(Func&lt;T, Task&gt;)를 넘기는 오버로드는 [Obsolete(error: true)]라 컴파일 오류입니다.
    /// 컴파일 오류는 테스트 안에서 일으킬 수 없으므로, 그 오버로드에 붙은 특성을 리플렉션으로 확인합니다.
    /// </summary>
    [Test, Property("Qa", "C17-F1")]
    public async Task Async_lambda_in_Gen_Operation_is_a_compile_error()
    {
        static bool TakesAsyncLambda(MethodInfo m) => m.GetParameters().Any(p =>
            p.ParameterType.IsGenericType && p.ParameterType.GetGenericTypeDefinition() is var d
            && (d == typeof(Func<,>) || d == typeof(Func<,,>))
            && p.ParameterType.GetGenericArguments()[^1] == typeof(Task));

        var single = typeof(Gen).GetMethods().Where(m => m.Name == "Operation" && m.GetGenericArguments().Length == 1 && TakesAsyncLambda(m)).ToArray();
        var fromGen = typeof(Gen<int>).GetMethods().Where(m => m.Name == "Operation" && m.GetGenericArguments().Length == 1 && TakesAsyncLambda(m)).ToArray();

        await Assert.That(single.Length).IsEqualTo(2);
        await Assert.That(fromGen.Length).IsEqualTo(2);
        foreach (var m in single.Concat(fromGen))
            await Assert.That(m.GetCustomAttribute<ObsoleteAttribute>()?.IsError).IsTrue();

        // 실제 상태와 모델을 함께 다루는 비동기 연산은 허용됩니다(SampleModelBasedAsync용 GenOperationAsync).
        var model = typeof(Gen).GetMethods().Where(m => m.Name == "Operation" && m.GetGenericArguments().Length == 2 && TakesAsyncLambda(m));
        await Assert.That(model.All(m => m.GetCustomAttribute<ObsoleteAttribute>() is null)).IsTrue();
    }
}
