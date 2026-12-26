namespace tailDotNet.Test.tailDotNet.Console;

[TestClass]
public class FileSizeStatusBarTest
{
    [TestMethod]
    public void FormatStatus_right_aligns_the_live_file_size()
    {
        var status = FileSizeStatusBar.FormatStatus(12345, 30);

        Assert.AreEqual(29, status.Length);
        Assert.AreEqual("File size: 12,345 bytes", status.TrimStart());
        Assert.AreEqual(' ', status[0]);
    }
}
