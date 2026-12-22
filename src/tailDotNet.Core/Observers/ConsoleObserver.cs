namespace tailDotNet.Core.Observers;

/// <summary>
/// Simple observer that outputs changes to the console.
/// </summary>
public class ConsoleObserver : IObserver<TailPayload>
{
    private readonly IConsoleOutput _consoleOutput;
    private bool _firstPayloadWrittenToConsole = false;

    public ConsoleObserver() : this(new SystemConsoleOutput())
    {
    }

    internal ConsoleObserver(IConsoleOutput consoleOutput)
    {
        ArgumentNullException.ThrowIfNull(consoleOutput);
        _consoleOutput = consoleOutput;
    }

    public void OnNext(TailPayload value)
    {
        if (value.TailEvent != FileEvent.TailGrown) return;
        if (string.IsNullOrEmpty(value.TailString)) return;

        ChangeConsoleForegroundColorIfStringContainsWarningOrError(value.TailString);

        _consoleOutput.Write(value.TailString);

        _firstPayloadWrittenToConsole = true;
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
