namespace tailDotNet.Test.tailDotNet.Console;

[TestClass]
[DoNotParallelize]
public class ProgramTest
{
    [TestMethod]
    public void Cancel_key_press_resets_the_console_foreground_color()
    {
        var originalColor = System.Console.ForegroundColor;
        var cancelHandler = typeof(Program).GetMethod(
            "ConsoleOnCancelKeyPress",
            BindingFlags.NonPublic | BindingFlags.Static);
        Assert.IsNotNull(cancelHandler);

        try
        {
            System.Console.ForegroundColor = originalColor == ConsoleColor.Red ? ConsoleColor.Blue : ConsoleColor.Red;

            cancelHandler.Invoke(null, [null, null]);

            Assert.AreEqual(originalColor, System.Console.ForegroundColor);
        }
        finally
        {
            System.Console.ResetColor();
        }
    }

    [TestMethod]
    public void Unhandled_exception_handler_writes_exception_and_exits_with_error_code()
    {
        var originalEnvironment = Program.CurrentEnvironment;
        var originalOutput = System.Console.Out;
        using var output = new StringWriter();
        var fakeEnvironment = new FakeEnvironment();
        var exception = new InvalidOperationException("test failure");

        try
        {
            Program.CurrentEnvironment = fakeEnvironment;
            System.Console.SetOut(output);

            Program.UnhandledExceptionHandler(null, new UnhandledExceptionEventArgs(exception, false));
        }
        finally
        {
            System.Console.SetOut(originalOutput);
            Program.CurrentEnvironment = originalEnvironment;
        }

        Assert.Contains("An unexpected exception occured.", output.ToString());
        Assert.Contains(exception.ToString(), output.ToString());
        Assert.Contains("Terminating...", output.ToString());
        Assert.AreEqual(1, fakeEnvironment.LastExitCode);
    }

    [TestMethod]
    public void Main_writes_the_requested_trailing_lines_from_the_named_file()
    {
        var fileName = Path.Combine(Path.GetTempPath(), $"tailDotNet-{Guid.NewGuid():N}.log");
        var originalOutput = System.Console.Out;
        var originalEncoding = System.Console.OutputEncoding;
        using var output = new StringWriter();

        try
        {
            File.WriteAllText(fileName, string.Join(Environment.NewLine, "older", "keep me", "and me"));
            System.Console.SetOut(output);

            Program.Main(["--lines=2", fileName]);
        }
        finally
        {
            System.Console.SetOut(originalOutput);
            System.Console.OutputEncoding = originalEncoding;
            File.Delete(fileName);
        }

        Assert.AreEqual($"keep me{Environment.NewLine}and me{Environment.NewLine}", output.ToString());
    }
}
