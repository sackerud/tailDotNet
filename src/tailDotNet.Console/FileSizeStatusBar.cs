namespace tailDotNet.Console;

internal sealed class FileSizeStatusBar
{
    private readonly FileInfo _fileInfo;

    public FileSizeStatusBar(string fileName)
    {
        _fileInfo = new FileInfo(fileName);
    }

    public void Refresh()
    {
        if (System.Console.IsOutputRedirected) return;

        var status = FormatStatus(GetFileSize(), System.Console.WindowWidth);
        if (status.Length == 0) return;

        var cursorLeft = System.Console.CursorLeft;
        var cursorTop = System.Console.CursorTop;
        try
        {
            System.Console.SetCursorPosition(0, System.Console.WindowTop);
            System.Console.Write(status);
        }
        finally
        {
            System.Console.SetCursorPosition(cursorLeft, cursorTop);
        }
    }

    internal static string FormatStatus(long fileSize, int terminalWidth)
    {
        var availableWidth = terminalWidth - 1;
        if (availableWidth <= 0) return string.Empty;

        var status = $"File size: {fileSize.ToString("N0", CultureInfo.InvariantCulture)} bytes";
        if (status.Length > availableWidth)
        {
            status = status.Substring(status.Length - availableWidth);
        }

        return status.PadLeft(availableWidth);
    }

    private long GetFileSize()
    {
        _fileInfo.Refresh();
        return _fileInfo.Length;
    }
}
