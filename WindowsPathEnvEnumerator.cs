using System.Buffers;
using System.Collections;

namespace WindowsPathEnvEnumerator;

public enum ParserMode
{
    Simple,
    EditorGui,
    Cmd
}

public ref struct PathEnvironmentVariableEnumerator : IEnumerator<Range>
{
    private readonly static SearchValues<char> _specialChars = SearchValues.Create(";\"");
    private readonly ReadOnlySpan<char> _chars;
    private int _current = 0;
    private int _start = 0;
    private bool _quoted = false;
    private bool _parsed = false;
    private bool _finished = false;

    public PathEnvironmentVariableEnumerator(ReadOnlySpan<char> chars, ParserMode mode)
    {
        if (!Enum.IsDefined(mode))
            throw new ArgumentOutOfRangeException(nameof(mode));
        _chars = chars;
        Mode = mode;
    }

    readonly object IEnumerator.Current => Current;
    public Range Current { readonly get; private set; }
    public readonly ParserMode Mode { get; }

    private bool Simple()
    {
        _start = _current;
        int next = _chars[_current..].IndexOf(';');
        if (next < 0)
            return false;
        _current += next;
        Current = _start.._current;
        ++_current;
        return true;
    }

    private bool EditorGui()
    {
        int next;
        while (_current < _chars.Length)
        {
            switch (_chars[_current])
            {
                case ';' when !_quoted:
                    if (!_parsed)
                    {
                        Current = _start.._current;
                        _start = ++_current;
                        return true;
                    }
                    else
                    {
                        _parsed = false;
                        _start = ++_current;
                        break;
                    }
                case '"' when _quoted:
                    Current = _start.._current;
                    next = _chars[_current..].IndexOf(';');
                    if (next >= 0)
                        _current += next;
                    else
                    {
                        _finished = true;
                        _current = _chars.Length;
                    }
                    _parsed = true;
                    _quoted = false;
                    return true;
                case '"':
                    _quoted = true;
                    _start = ++_current;
                    break;
                default:
                    next = _quoted ? _chars[_current..].IndexOf('"') : _chars[_current..].IndexOfAny(_specialChars);
                    if (next >= 0)
                        _current += next;
                    else
                        _current = _chars.Length;
                    break;
            }
        }
        return false;
    }

    private bool Cmd()
    {
        while (_current < _chars.Length)
        {
            switch (_chars[_current])
            {
                case ';' when !_quoted:
                    Current = _start.._current;
                    _start = ++_current;
                    return true;
                case '"':
                    _quoted = !_quoted;
                    ++_current;
                    break;
                default:
                    int next = _quoted ? _chars[_current..].IndexOf('"') : _chars[_current..].IndexOfAny(_specialChars);
                    if (next >= 0)
                        _current += next;
                    else
                        _current = _chars.Length;
                    break;
            }
        }
        return false;
    }
    public readonly PathEnvironmentVariableEnumerator GetEnumerator() => this;

    public bool MoveNext()
    {
        if (_finished)
            return false;
        switch (Mode)
        {
            case ParserMode.Simple:
                if (Simple())
                    return true;
                break;
            case ParserMode.EditorGui:
                if (EditorGui())
                    return true;
                break;
            case ParserMode.Cmd:
                if (Cmd())
                    return true;
                break;
            default:
                throw new InvalidOperationException();
        }
        _finished = true;
        Current = _start.._chars.Length;
        return true;
    }

    public void Reset()
    {
        _current = 0;
        _start = 0;
        _quoted = false;
        _parsed = false;
        _finished = false;
        Current = default;
    }

    public readonly void Dispose()
    {
    }
}
