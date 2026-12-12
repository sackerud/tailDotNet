namespace tailDotNet.Test;

[TestClass]
public class VersionArgumentTest : BaseTest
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
}