namespace tailDotNet.Console.Overlay;

internal sealed class SystemStatusBarTerminal : IStatusBarTerminal
{
    public bool IsOutputRedirected => System.Console.IsOutputRedirected;
    public int WindowWidth => System.Console.WindowWidth;
    public int WindowTop => System.Console.WindowTop;
    public int CursorLeft => System.Console.CursorLeft;
    public int CursorTop => System.Console.CursorTop;
    public ConsoleColor BackgroundColor
    {
        get => System.Console.BackgroundColor;
        set => System.Console.BackgroundColor = value;
    }

    public void SetCursorPosition(int left, int top) => System.Console.SetCursorPosition(left, top);

    public void Write(string value) => System.Console.Write(value);
}
