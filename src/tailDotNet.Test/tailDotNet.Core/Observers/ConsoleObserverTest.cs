namespace tailDotNet.Test.tailDotNet.Core.Observers;

[TestClass]
public class ConsoleObserverTest
{
    [TestMethod]
    public void OnNext_writes_only_nonempty_tail_growth_payloads()
    {
        var originalOutput = System.Console.Out;
        var originalColor = System.Console.ForegroundColor;
        using var output = new StringWriter();

        try
        {
            System.Console.SetOut(output);
            var observer = new ConsoleObserver();

            observer.OnNext(new TailPayload { TailEvent = FileEvent.NotFound, TailString = "ignored" });
            observer.OnNext(new TailPayload { TailEvent = FileEvent.TailGrown, TailString = string.Empty });
            observer.OnNext(new TailPayload { TailEvent = FileEvent.TailGrown, TailString = "ready" });
            observer.OnNext(new TailPayload { TailEvent = FileEvent.TailGrown, TailString = "warning" });
            observer.OnNext(new TailPayload { TailEvent = FileEvent.TailGrown, TailString = "healthy" });

            Assert.AreEqual("readywarninghealthy", output.ToString());
        }
        finally
        {
            System.Console.SetOut(originalOutput);
            System.Console.ForegroundColor = originalColor;
        }
    }

    [TestMethod]
    public void OnNext_changes_console_color_for_warning_and_error_strings()
    {
        var consoleOutput = new FakeConsoleOutput();
        var observer = new ConsoleObserver(consoleOutput);

        observer.OnNext(new TailPayload { TailEvent = FileEvent.TailGrown, TailString = "ready" });
        Assert.AreEqual(ConsoleColor.Gray, consoleOutput.ForegroundColor);
        observer.OnNext(new TailPayload { TailEvent = FileEvent.TailGrown, TailString = "warning" });
        Assert.AreEqual(ConsoleColor.Yellow, consoleOutput.ForegroundColor);
        observer.OnNext(new TailPayload { TailEvent = FileEvent.TailGrown, TailString = "healthy" });
        Assert.AreEqual(ConsoleColor.Gray, consoleOutput.ForegroundColor);
        observer.OnNext(new TailPayload { TailEvent = FileEvent.TailGrown, TailString = "error" });
        Assert.AreEqual(ConsoleColor.Red, consoleOutput.ForegroundColor);
    }

    [TestMethod]
    public void OnError_and_OnCompleted_throw_their_errors()
    {
        var observer = new ConsoleObserver();
        var expected = new InvalidOperationException("observer error");

        var actual = Assert.ThrowsExactly<InvalidOperationException>(() => observer.OnError(expected));
        Assert.AreSame(expected, actual);
        Assert.ThrowsExactly<NotImplementedException>(observer.OnCompleted);
    }

    private sealed class FakeConsoleOutput : IConsoleOutput
    {
        private readonly ConsoleColor _defaultForegroundColor = ConsoleColor.Gray;

        public ConsoleColor ForegroundColor { get; set; } = ConsoleColor.Gray;

        public void ResetColor() => ForegroundColor = _defaultForegroundColor;

        public void Write(string value) { }
    }
}
