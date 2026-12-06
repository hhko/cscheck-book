using System.Text;

namespace CsCheckBook.Tools.Tasks;

/// <summary>
/// 콘솔 출력을 화면에 그대로 쓰면서 줄 단위로 모읍니다. 게이트가 단계마다 마지막 줄들과 테스트 합계 줄을 기록에 남길 때 씁니다.
/// 수집하는 동안 <see cref="Proc"/>는 자식 프로세스(dotnet build, dotnet test)의 출력도 이 수집기로 넘깁니다.
/// </summary>
internal sealed class OutputCapture : IDisposable
{
    readonly TextWriter _out = Console.Out;
    readonly TextWriter _error = Console.Error;
    readonly Tee _tee;

    public OutputCapture()
    {
        _tee = new Tee(_out);
        Console.SetOut(_tee);
        Console.SetError(_tee);
        Proc.Forward = true;
    }

    public IReadOnlyList<string> Lines
    {
        get
        {
            _tee.Flush();
            return _tee.Snapshot();
        }
    }

    public void Dispose()
    {
        _tee.Flush();
        Proc.Forward = false;
        Console.SetOut(_out);
        Console.SetError(_error);
    }

    sealed class Tee(TextWriter inner) : TextWriter
    {
        readonly Lock _gate = new();
        readonly StringBuilder _line = new();
        readonly List<string> _lines = [];

        public override Encoding Encoding => inner.Encoding;

        public List<string> Snapshot()
        {
            lock (_gate) return [.. _lines];
        }

        public override void Write(char value)
        {
            lock (_gate)
            {
                inner.Write(value);
                Collect(value);
            }
        }

        public override void Write(string? value)
        {
            if (value is null) return;
            lock (_gate)
            {
                inner.Write(value);
                foreach (var ch in value) Collect(ch);
            }
        }

        public override void Flush()
        {
            lock (_gate)
            {
                if (_line.Length > 0)
                {
                    _lines.Add(_line.ToString());
                    _line.Clear();
                }
                inner.Flush();
            }
        }

        void Collect(char ch)
        {
            if (ch == '\n')
            {
                _lines.Add(_line.ToString().TrimEnd('\r'));
                _line.Clear();
            }
            else _line.Append(ch);
        }
    }
}
