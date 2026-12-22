namespace tailDotNet.Core.Observers;

internal sealed class SystemConsoleOutput : IConsoleOutput
{
    public ConsoleColor ForegroundColor
    {
        get => Console.ForegroundColor;
        set => Console.ForegroundColor = value;
    }

    public void ResetColor() => Console.ResetColor();

    public void Write(string value) => Console.Write(value);
}