namespace tailDotNet.Core.Observers;

/// <summary>
/// Simple observer that outputs changes to the console.
/// </summary>
public class ConsoleObserver : IObserver<TailPayload>
{
    private readonly IConsoleOutput _consoleOutput;
    private readonly Action _afterWrite;
    private bool _firstPayloadWrittenToConsole = false;

    public ConsoleObserver() : this(new SystemConsoleOutput(), null)
    {
    }

    public ConsoleObserver(Action afterWrite) : this(new SystemConsoleOutput(), afterWrite)
    {
    }

    internal ConsoleObserver(IConsoleOutput consoleOutput) : this(consoleOutput, null)
    {
    }

    internal ConsoleObserver(IConsoleOutput consoleOutput, Action afterWrite)
    {
        ArgumentNullException.ThrowIfNull(consoleOutput);
        _consoleOutput = consoleOutput;
        _afterWrite = afterWrite;
    }

    public void OnNext(TailPayload value)
    {
        if (value.TailEvent != FileEvent.TailGrown) return;
        if (string.IsNullOrEmpty(value.TailString)) return;

        ChangeConsoleForegroundColorIfStringContainsWarningOrError(value.TailString);

        _consoleOutput.Write(value.TailString);
        _firstPayloadWrittenToConsole = true;
        _afterWrite?.Invoke();
    }

    public void OnError(Exception error)
    {
        throw error;
    }

    public void OnCompleted()
    {
        throw new NotImplementedException();
    }

    private void ChangeConsoleForegroundColorIfStringContainsWarningOrError(string s)
    {
        if (!_firstPayloadWrittenToConsole) return;

        var hasWarning = false;
        var hasError = false;

        if (s.ToLower().Contains("warn")) hasWarning = true;

        if (s.ToLower().Contains("error")) hasError = true;

        if (!hasWarning && !hasError)
        {
            _consoleOutput.ResetColor();
            return;
        }

        if (hasWarning) _consoleOutput.ForegroundColor = ConsoleColor.Yellow;
        if (hasError) _consoleOutput.ForegroundColor = ConsoleColor.Red;
    }
}
