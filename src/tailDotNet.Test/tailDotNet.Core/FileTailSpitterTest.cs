namespace tailDotNet.Test.tailDotNet.Core;

[TestClass]
public class FileTailSpitterTest
{
    [TestMethod]
    public void GetLastLinesFromFile_returns_requested_trailing_lines()
    {
        var actual = GetTail("one\ntwo\nthree\nfour", 2);

        Assert.AreEqual("three\nfour", actual);
    }

    [TestMethod]
    public void GetLastLinesFromFile_returns_all_lines_when_count_is_nonpositive()
    {
        const string contents = "one\ntwo\nthree";

        Assert.AreEqual(contents, GetTail(contents, 0));
        Assert.AreEqual(contents, GetTail(contents, -1));
    }

    [TestMethod]
    public void GetLastLinesFromFile_returns_all_lines_when_file_has_fewer_than_requested()
    {
        const string contents = "one\ntwo";

        Assert.AreEqual(contents, GetTail(contents, 10));
    }

    [TestMethod]
    public void GetLastLinesFromFile_allows_a_concurrent_writer_and_preserves_line_endings()
    {
        const string contents = "one\r\ntwo\r\nthree\r\nfour\r\n";
        var fileName = Path.Combine(Path.GetTempPath(), $"tailDotNet-{Guid.NewGuid():N}.log");
        File.WriteAllText(fileName, contents);

        try
        {
            using var writer = new FileStream(fileName, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);

            var actual = new FileTailSpitter().GetLastLinesFromFile(new FileWatchConfiguration
            {
                FileName = fileName,
                NumberOfLinesToOutputWhenWatchingStarts = 2
            });

            Assert.AreEqual("three\r\nfour\r\n", actual);
        }
        finally
        {
            File.Delete(fileName);
        }
    }

    private static string GetTail(string contents, int lineCount)
    {
        var fileName = Path.Combine(Path.GetTempPath(), $"tailDotNet-{Guid.NewGuid():N}.log");
        File.WriteAllText(fileName, contents);

        try
        {
            return new FileTailSpitter().GetLastLinesFromFile(new FileWatchConfiguration
            {
                FileName = fileName,
                NumberOfLinesToOutputWhenWatchingStarts = lineCount
            });
        }
        finally
        {
            File.Delete(fileName);
        }
    }
}
