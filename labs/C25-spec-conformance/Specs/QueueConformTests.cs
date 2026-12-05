using CsCheck;
using CsCheckBook.C25.Sut;
using CsCheckBook.Common;

namespace CsCheckBook.C25.Specs;

public class QueueConformTests
{
    // <snippet id="C25-conform">
    [Test, Property("Objective", "C25-O1")]
    public async Task Conform_drives_the_implementation_along_random_traces()
    {
        // 명세의 무작위 경로 하나마다 새 구현을 만들고, 매 단계 apply가 구현을 움직여 모델과 비교합니다.
        var report = QueueSpec.Create().Conform(() => new BoundedQueue<int>(QueueSpec.Capacity), QueueSpec.Apply, iter: 200, threads: 1);
        Out.WriteLine(report.ToString());
        await Assert.That(report.TracesWalked).IsEqualTo(200L);

        // 표본 탐색이므로 "반례를 못 찾았다"이지 "없다"가 아닙니다. 상태 단위 적합성 수는 ConformExhaustive만 셉니다.
        await Assert.That(report.Closed).IsFalse();
        await Assert.That(report.ConformedStates).IsEqualTo(0);
        await Assert.That(report.ConformedTransitions).IsEqualTo(0L);
    }
    // </snippet>

    [Test, Property("Objective", "C25-O1")]
    public async Task Transition_says_what_the_model_did()
    {
        List<Transition<QState>> seen = [];
        QueueSpec.Create().Conform(() => new BoundedQueue<int>(QueueSpec.Capacity), (queue, t) =>
        {
            seen.Add(t);
            return QueueSpec.Apply(queue, t);
        }, minSteps: 4, maxSteps: 4, iter: 50, threads: 1);

        // Action과 ActionIndex: 선언한 동작의 이름과 순서(Enqueue 0, Dequeue 1).
        await Assert.That(seen.All(t => (t.Action, t.ActionIndex) is ("Enqueue", 0) or ("Dequeue", 1))).IsTrue();
        // Arg와 ArgIndex: 인자를 문자열로, 도메인의 위치로. 인자 없는 동작은 빈 문자열입니다.
        await Assert.That(seen.Where(t => t.Action == "Enqueue").All(t => t.Arg == QueueSpec.Values[t.ArgIndex].ToString())).IsTrue();
        await Assert.That(seen.Where(t => t.Action == "Dequeue").All(t => t.Arg.Length == 0)).IsTrue();
        // Before와 After: 모델의 전후 상태. Index: 경로 안에서 몇 번째 단계인지(0부터).
        await Assert.That(seen.Where(t => t.Index == 0).All(t => t.Before == new QState("", true))).IsTrue();
        await Assert.That(seen.Select(t => t.Index).Distinct().Order()).IsEquivalentTo([0, 1, 2, 3]);
        await Assert.That(seen.All(t => t.ToString() == (t.Arg.Length == 0 ? t.Action : $"{t.Action}({t.Arg})"))).IsTrue();
    }

    [Test, Property("Objective", "C25-O1")]
    public async Task Conform_finds_the_off_by_one()
    {
        // 버그 구현은 가득 찬 큐에 하나를 더 받습니다. 반례는 가장 짧은 경로로 줄어듭니다.
        var e = ShouldFail.With(() => QueueSpec.Create().Conform(() => new BoundedQueueBug1<int>(QueueSpec.Capacity), QueueSpec.Apply, iter: 1_000));
        await Assert.That(e.Message).Contains("Implementation diverged from the specification at step 3");
        await Assert.That(e.Message).Contains("accepted=True");
    }

    // <snippet id="C25-conform-exhaustive">
    [Test, Property("Objective", "C25-O2")]
    public async Task ConformExhaustive_drives_every_transition()
    {
        // 모델의 모든 상태로 가는 가장 짧은 경로를 새 구현으로 따라간 뒤, 그 상태의 모든 전이를 한 단계씩 해 봅니다.
        var report = QueueSpec.Create().ConformExhaustive(() => new BoundedQueue<int>(QueueSpec.Capacity), QueueSpec.Apply);
        Out.WriteLine(report.ToString());
        await Assert.That(report.Closed).IsTrue();
        await Assert.That(report.ConformedStates).IsEqualTo(report.States);
        await Assert.That(report.ConformedTransitions).IsEqualTo(report.Transitions);

        // clone: 상태마다 그 상태에 온 구현을 복사해 다음 전이를 합니다. 경로를 다시 밟지 않으므로 전이당 한 단계입니다.
        var cloned = QueueSpec.Create().ConformExhaustive(() => new BoundedQueue<int>(QueueSpec.Capacity), QueueSpec.Apply,
            clone: q => q.Clone());
        await Assert.That(cloned.ConformedTransitions).IsEqualTo(report.ConformedTransitions);
    }
    // </snippet>

    /// <summary>모든 인스턴스가 저장소 하나를 같이 씁니다. 새로 만든 구현이 깨끗하지 않습니다.</summary>
    sealed class SharedQueue
    {
        static readonly List<int> items = [];
        public static void Reset() => items.Clear();
        public bool TryEnqueue(int v) { if (items.Count >= QueueSpec.Capacity) return false; items.Add(v); return true; }
        public bool TryDequeue(out int v) { v = items.Count > 0 ? items[0] : 0; if (items.Count == 0) return false; items.RemoveAt(0); return true; }
        public string Items => string.Concat(items);
    }

    [Test, Property("Objective", "C25-O2"), Property("Objective", "C25-O3")]
    public async Task Instances_that_share_state_do_not_conform()
    {
        // ConformExhaustive와 Conform은 전이마다, 경로마다 새 구현을 만듭니다. 인스턴스끼리 상태를 공유하면 앞 실행의 흔적이 남아 어긋납니다.
        SharedQueue.Reset();
        var e = ShouldFail.With(() => QueueSpec.Create().ConformExhaustive(() => new SharedQueue(), (q, t) =>
        {
            var ok = t.Action == "Enqueue" ? q.TryEnqueue(QueueSpec.Values[t.ArgIndex]) : q.TryDequeue(out _);
            return ok == t.After.Accepted && q.Items == t.After.Items ? null : $"items=[{q.Items}]";
        }, threads: 1));
        await Assert.That(e.Message).Contains("Implementation diverged from the specification");
    }

    /// <summary>채널 모델: 전달된 메시지 수. 보낸 메시지가 전달될지는 인자(kept, dropped)로 모델이 고릅니다.</summary>
    public readonly record struct Channel(int Delivered);

    static readonly string[] Outcomes = ["kept", "dropped"];

    static Spec<Channel> ChannelSpec() => Spec.From(new Channel(0))
        .Action("Send", Outcomes, (c, _) => c.Delivered < 2, (c, outcome) => outcome == "kept" ? new(c.Delivered + 1) : c);

    /// <summary>테스트가 다음 Send의 결과를 정해 구현에 넘기는 상자입니다.</summary>
    sealed class Decision { public bool Drop; }

    // <snippet id="C25-nondeterminism">
    [Test, Property("Objective", "C25-O3")]
    public async Task Nondeterminism_is_lifted_into_an_argument()
    {
        // 구현이 스스로 무작위로 고르면 모델이 고른 결과와 맞을 이유가 없습니다. 기본 채널은 어긋납니다.
        var e = ShouldFail.With(() => ChannelSpec().Conform(() => new LossyChannel(), (ch, t) =>
            ch.Send(1) == (t.Arg == "kept") && ch.Delivered.Length == t.After.Delivered));
        await Assert.That(e.Message).Contains("diverged");

        // 비결정성을 인자로 끌어올립니다. 모델이 고른 결과(t.Arg)를 구현의 선택(shouldDrop)에 넘기면 결정적이 됩니다.
        var report = ChannelSpec().ConformExhaustive(() =>
        {
            var decision = new Decision();
            return (decision, channel: new LossyChannel(() => decision.Drop));
        }, (sut, t) =>
        {
            sut.decision.Drop = t.Arg == "dropped";
            return sut.channel.Send(1) == (t.Arg == "kept") && sut.channel.Delivered.Length == t.After.Delivered;
        });
        await Assert.That(report.Closed).IsTrue();
        await Assert.That(report.ConformedTransitions).IsEqualTo(report.Transitions);
    }
    // </snippet>

    // <snippet id="C25-gentrace">
    [Test, Property("Objective", "C25-O4")]
    public async Task GenTrace_makes_traces_to_compose_with()
    {
        // 명세의 무작위 경로를 생성기로 받아 다른 속성과 조합합니다. 경로는 초기 상태와 단계 배열입니다.
        QueueSpec.Create().GenTrace(minSteps: 2, maxSteps: 5).Sample(trace =>
            trace.Initial == new QState("", true)
            && trace.Steps.Length is >= 2 and <= 5
            && !trace.NoActionEnabled
            && trace.Steps.Zip(trace.Steps.Skip(1)).All(p => p.First.After == p.Second.Before));

        // 할 일이 없는 상태에 닿으면 경로가 일찍 끝나고 NoActionEnabled가 참입니다.
        var once = Spec.From(0).Action("Step", n => n < 1, n => n + 1).Terminal(n => n == 1);
        var trace = once.GenTrace(minSteps: 3, maxSteps: 3).Single();
        await Assert.That(trace.Steps.Length).IsEqualTo(1);
        await Assert.That(trace.NoActionEnabled).IsTrue();

        // ToString은 상태와 동작을 한 줄씩 보여 줍니다.
        var text = trace.ToString();
        Out.WriteLine(text);
        await Assert.That(text).Contains("Step");
        await Assert.That(text).Contains("(no action enabled - trace ends here)");
    }
    // </snippet>
}
