namespace tailDotNet.Console.Overlay;

internal interface IStatusBarTerminal
{
    bool IsOutputRedirected { get; }
    int WindowWidth { get; }
    int WindowTop { get; }
    int CursorLeft { get; }
    int CursorTop { get; }
    ConsoleColor BackgroundColor { get; set; }
    void SetCursorPosition(int left, int top);
    void Write(string value);
}
