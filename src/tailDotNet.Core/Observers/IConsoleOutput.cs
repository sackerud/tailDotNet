namespace tailDotNet.Core.Observers;

internal interface IConsoleOutput
{
    ConsoleColor ForegroundColor { get; set; }
    void ResetColor();
    void Write(string value);
}
