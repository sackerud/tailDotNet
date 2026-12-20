namespace tailDotNet.Test.tailDotNet.Console;

[TestClass]
public class VersionArgumentTest
{
    [TestMethod]
    public void Sending_version_argument_should_exit_cleanly_with_exitCode_0()
    {
        // Arrange
        var fakeEnvironment = new FakeEnvironment();
        Program.CurrentEnvironment = fakeEnvironment;

        // Act
        Program.Main(new[] { "--version" });

        // Assert
        Assert.AreEqual(0, fakeEnvironment.LastExitCode);
    }

    [TestMethod]
    public void Utf8_output_encoding_should_be_set_when_starting_the_application()
    {
        // Arrange
        var fakeEnvironment = new FakeEnvironment();
        Program.CurrentEnvironment = fakeEnvironment;

        // Act

        Program.Main(new[] { "--version" });

        // Assert
        Assert.AreEqual(Encoding.UTF8.CodePage, System.Console.OutputEncoding.CodePage);
    }

    [TestMethod]
    public void Version_number_should_be_1_2_0()
    {
        var originalEnvironment = Program.CurrentEnvironment;
        var originalOutput = System.Console.Out;
        using var output = new StringWriter();

        try
        {
            Program.CurrentEnvironment = new FakeEnvironment();
            System.Console.SetOut(output);

            Program.Main(new[] { "--version" });
        }
        finally
        {
            System.Console.SetOut(originalOutput);
            Program.CurrentEnvironment = originalEnvironment;
        }

        Assert.AreEqual($"tailDotNet.Console 1.2.0.0{Environment.NewLine}", output.ToString());
    }
}