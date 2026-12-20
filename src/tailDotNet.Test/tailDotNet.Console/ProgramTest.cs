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
