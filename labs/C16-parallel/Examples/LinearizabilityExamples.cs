using CsCheck;
using CsCheckBook.C16.Sut;

namespace CsCheckBook.C16.Examples;

[Property("Chapter", "C16")]
public class LinearizabilityExamples
{
    // <snippet id="C16-linearizability">
    [Test, Property("Objective", "C16-O1")]
    public async Task Linearizable_means_some_sequential_order_explains_the_result()
    {
        // 선형화 가능: 동시에 실행한 결과가, 각 스레드의 연산 순서를 지키는 어떤 순차 실행 결과와 같습니다.
        // Inc 두 번을 어떤 순서로 순차 실행해도 결과는 2입니다.
        int[] sequentialResults = [2];

        // 두 스레드가 모두 0을 읽은 뒤 각각 1을 쓰면(읽기, 읽기, 쓰기, 쓰기) 결과는 1입니다.
        var value = 0;
        var readByFirst = value;
        var readBySecond = value;
        value = readByFirst + 1;
        value = readBySecond + 1;

        // 어떤 순차 실행으로도 1이 나오지 않으므로 이 실행은 선형화할 수 없습니다. SampleParallel이 찾는 것이 이것입니다.
        await Assert.That(sequentialResults).DoesNotContain(value);
    }
    // </snippet>
}
