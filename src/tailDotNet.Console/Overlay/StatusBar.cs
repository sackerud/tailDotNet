namespace tailDotNet.Console.Overlay;

internal sealed class StatusBar
{
    private readonly FileInfo _fileInfo;
    private readonly Stopwatch _stopwatch;
    private readonly IStatusBarTerminal _terminal;

    public StatusBar(string fileName) : this(fileName, new SystemStatusBarTerminal())
    {
    }

    internal StatusBar(string fileName, IStatusBarTerminal terminal)
    {
        ArgumentNullException.ThrowIfNull(terminal);
        _fileInfo = new FileInfo(fileName);
        _stopwatch = Stopwatch.StartNew();
        _terminal = terminal;
    }

    public void Refresh()
    {
        if (_terminal.IsOutputRedirected) return;

        var status = FormatStatus(_stopwatch.Elapsed, GetFileSizeInBytes(), _terminal.WindowWidth);
        if (status.Length == 0) return;

        var cursorLeft = _terminal.CursorLeft;
        var cursorTop = _terminal.CursorTop;
        var backgroundColor = _terminal.BackgroundColor;
        try
        {
            _terminal.SetCursorPosition(0, _terminal.WindowTop);
            _terminal.BackgroundColor = ConsoleColor.DarkGray;
            _terminal.Write(status);
        }
        finally
        {
            try
            {
                _terminal.BackgroundColor = backgroundColor;
            }
            finally
            {
                _terminal.SetCursorPosition(cursorLeft, cursorTop);
            }
        }
    }

    internal static string FormatStatus(TimeSpan timespan, long fileSizeInBytes, int terminalWidth)
    {
        var availableWidth = terminalWidth - 1;
        if (availableWidth <= 0) return string.Empty;

        var fileSize = $"File size: {FormatFileSize(fileSizeInBytes)}";
        var elapsed = $"Total tailing time: {FormatElapsedTime(timespan)}";
        fileSize = $"{elapsed} | {fileSize}";
        if (fileSize.Length > availableWidth)
        {
            fileSize = fileSize.Substring(fileSize.Length - availableWidth);
        }

        return fileSize.PadLeft(availableWidth);
    }

    internal static string FormatFileSize(long fileSizeInBytes)
    {
        string[] units = ["bytes", "KB", "MB", "GB", "TB", "PB", "EB"];
        var size = (double)fileSizeInBytes;
        var unitIndex = 0;

        while (size >= 1024 && unitIndex < units.Length - 1)
        {
            size /= 1024;
            unitIndex++;
        }

        return unitIndex == 0
            ? $"{fileSizeInBytes.ToString("N0", CultureInfo.InvariantCulture)} {units[unitIndex]}"
            : $"{size.ToString("0.##", CultureInfo.InvariantCulture)} {units[unitIndex]}";
    }

    internal static string FormatElapsedTime(TimeSpan timespan)
    {
        return $"{(int)timespan.TotalHours:D2}:{timespan.Minutes:D2}:{timespan.Seconds:D2}";
    }

    private long GetFileSizeInBytes()
    {
        _fileInfo.Refresh();
        return _fileInfo.Length;
    }
}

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
