namespace tailDotNet.Test.tailDotNet.Console.Overlay;

[TestClass]
public class StatusBarTest
{
    [TestMethod]
    public void FormatStatus_right_aligns_the_live_file_size()
    {
        var status = StatusBar.FormatStatus(TimeSpan.FromMilliseconds(10_001), 12345, 80);

        Assert.AreEqual(80, status.Length);
        Assert.AreEqual("Total tailing time: 00:00:10 | File size: 12.06 KB", status.TrimStart());
        Assert.IsTrue(status.EndsWith("12.06 KB", StringComparison.Ordinal));
        Assert.AreEqual(' ', status[0]);
    }

    [TestMethod]
    [DataRow(0L, "0 bytes")]
    [DataRow(1023L, "1,023 bytes")]
    [DataRow(1024L, "1 KB")]
    [DataRow(1536L, "1.5 KB")]
    [DataRow(1048576L, "1 MB")]
    [DataRow(1073741824L, "1 GB")]
    [DataRow(1099511627776L, "1 TB")]
    public void FormatFileSize_uses_the_largest_applicable_unit(long bytes, string expected)
    {
        Assert.AreEqual(expected, StatusBar.FormatFileSize(bytes));
    }

    [TestMethod]
    [DataRow(0, "")]
    [DataRow(1, "s")]
    [DataRow(2, "es")]
    public void FormatStatus_handles_terminal_widths_that_cannot_fit_the_full_status(int width, string expected)
        => Assert.AreEqual(expected, StatusBar.FormatStatus(TimeSpan.Zero, 0, width));

    [TestMethod]
    public void FormatStatus_truncates_to_the_rightmost_characters_when_status_is_too_wide()
        => Assert.AreEqual(" bytes", StatusBar.FormatStatus(TimeSpan.Zero, 0, 6));

    [TestMethod]
    public void FormatElapsedTime_formats_timespan_as_HH_MM_SS()
        => Assert.AreEqual("00:00:01", StatusBar.FormatElapsedTime(TimeSpan.FromMilliseconds(1001)));

    [TestMethod]
    public void FormatElapsedTime_keeps_total_hours_above_one_day()
        => Assert.AreEqual("25:02:03", StatusBar.FormatElapsedTime(TimeSpan.FromHours(25) + TimeSpan.FromMinutes(2) + TimeSpan.FromSeconds(3)));

    [TestMethod]
    public void FormatFileSize_formats_petabytes_and_caps_at_exabytes()
    {
        Assert.AreEqual("1 PB", StatusBar.FormatFileSize(1125899906842624));
        Assert.AreEqual("8 EB", StatusBar.FormatFileSize(long.MaxValue));
    }

    [TestMethod]
    public void Refresh_returns_without_reading_file_when_output_is_redirected()
    {
        var terminal = new FakeStatusBarTerminal { IsOutputRedirected = true };
        var statusBar = new StatusBar("missing-file.log", terminal);

        statusBar.Refresh();

        Assert.AreEqual(0, terminal.WriteCount);
        Assert.AreEqual(0, terminal.CursorPositions.Count);
    }

    [TestMethod]
    public void Refresh_skips_drawing_when_terminal_has_no_available_width()
    {
        var fileName = CreateTemporaryFile();
        var terminal = new FakeStatusBarTerminal { WindowWidth = 0 };
        try
        {
            new StatusBar(fileName, terminal).Refresh();

            Assert.AreEqual(0, terminal.WriteCount);
            Assert.AreEqual(0, terminal.CursorPositions.Count);
        }
        finally
        {
            File.Delete(fileName);
        }
    }

    [TestMethod]
    public void Refresh_draws_status_and_restores_the_original_cursor_position()
    {
        var fileName = CreateTemporaryFile();
        var terminal = new FakeStatusBarTerminal();
        try
        {
            File.WriteAllBytes(fileName, new byte[1024]);
            new StatusBar(fileName, terminal).Refresh();

            Assert.Contains("File size: 1 KB", terminal.LastWrittenValue);
            Assert.AreEqual(ConsoleColor.DarkGray, terminal.BackgroundColorAtWrite);
            Assert.AreEqual(ConsoleColor.Black, terminal.BackgroundColor);
            Assert.AreEqual(2, terminal.CursorPositions.Count);
            Assert.AreEqual((0, terminal.WindowTop), terminal.CursorPositions[0]);
            Assert.AreEqual((terminal.InitialCursorLeft, terminal.InitialCursorTop), terminal.CursorPositions[1]);
        }
        finally
        {
            File.Delete(fileName);
        }
    }

    [TestMethod]
    public void Refresh_restores_cursor_position_when_writing_fails()
    {
        var fileName = CreateTemporaryFile();
        var terminal = new FakeStatusBarTerminal { WriteException = new IOException("write failed") };
        try
        {
            var statusBar = new StatusBar(fileName, terminal);

            Assert.ThrowsExactly<IOException>(() => statusBar.Refresh());
            Assert.AreEqual(ConsoleColor.Black, terminal.BackgroundColor);
            Assert.AreEqual(2, terminal.CursorPositions.Count);
            Assert.AreEqual((terminal.InitialCursorLeft, terminal.InitialCursorTop), terminal.CursorPositions[1]);
        }
        finally
        {
            File.Delete(fileName);
        }
    }

    [TestMethod]
    public void Constructor_creates_status_bar_with_system_terminal()
    {
        var fileName = CreateTemporaryFile();
        try
        {
            Assert.IsNotNull(new StatusBar(fileName));
        }
        finally
        {
            File.Delete(fileName);
        }
    }

    [TestMethod]
    public void Constructor_throws_when_terminal_is_null()
        => Assert.ThrowsExactly<ArgumentNullException>(() => new StatusBar("file.log", null));

    private static string CreateTemporaryFile()
    {
        var fileName = Path.Combine(Path.GetTempPath(), $"tailDotNet-{Guid.NewGuid():N}.log");
        File.WriteAllText(fileName, string.Empty);
        return fileName;
    }

    private sealed class FakeStatusBarTerminal : IStatusBarTerminal
    {
        public bool IsOutputRedirected { get; init; }
        public int WindowWidth { get; init; } = 80;
        public int WindowTop { get; init; } = 4;
        public int InitialCursorLeft { get; } = 7;
        public int InitialCursorTop { get; } = 9;
        public int CursorLeft { get; private set; } = 7;
        public int CursorTop { get; private set; } = 9;
        public ConsoleColor BackgroundColor { get; set; } = ConsoleColor.Black;
        public ConsoleColor BackgroundColorAtWrite { get; private set; }
        public int WriteCount { get; private set; }
        public string LastWrittenValue { get; private set; }
        public Exception WriteException { get; init; }
        public List<(int Left, int Top)> CursorPositions { get; } = [];

        public void SetCursorPosition(int left, int top)
        {
            CursorPositions.Add((left, top));
            CursorLeft = left;
            CursorTop = top;
        }

        public void Write(string value)
        {
            WriteCount++;
            LastWrittenValue = value;
            BackgroundColorAtWrite = BackgroundColor;
            if (WriteException != null) throw WriteException;
        }
    }
}
