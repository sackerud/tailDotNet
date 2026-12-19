namespace tailDotNet.Test.tailDotNet.Console;

[TestClass]
[DoNotParallelize]
public class ProgramTest
{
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
