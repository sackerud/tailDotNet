namespace tailDotNet.Test;

[TestClass]
public class CoreMiscCoverageTest
{
    [TestMethod]
    public void ThreadSleeper_accepts_zero_delay()
    {
        new ThreadSleeper().Sleep(0);
    }

    [TestMethod]
    public void FtpWatcher_returns_file_info_for_requested_path()
    {
        var path = Path.Combine(Path.GetTempPath(), "tailDotNet.log");

        var result = new tailDotNet.Ftp.FtpWatcher().Get(path);

        Assert.AreEqual(Path.GetFullPath(path), result.FullName);
    }

    [TestMethod]
    public void FileResourceLocator_stores_filename()
    {
        var locator = new tailDotNet.Configuration.ResourceLocators.FileResourceLocator
        {
            Filename = "app.log"
        };

        Assert.AreEqual("app.log", locator.Filename);
    }

    [TestMethod]
    public void TailPayload_stores_values_and_can_be_disposed()
    {
        var payload = new TailPayload
        {
            TailString = "new content",
            TailEvent = FileEvent.TailGrown
        };

        Assert.AreEqual("new content", payload.TailString);
        Assert.AreEqual(FileEvent.TailGrown, payload.TailEvent);
        payload.Dispose();
    }

    [TestMethod]
    public void FileWatchConfiguration_reports_whether_a_filter_is_configured()
    {
        var configuration = new FileWatchConfiguration();

        Assert.IsFalse(configuration.HasWatchFilter);

        configuration.WatchFilter = new WatchFilter();
        configuration.Follow = true;

        Assert.IsTrue(configuration.HasWatchFilter);
        Assert.IsTrue(configuration.Follow);
    }

    [TestMethod]
    public void Filter_stores_regex_pattern()
    {
        var filter = new Filter { RegExFilter = "^error" };

        Assert.AreEqual("^error", filter.RegExFilter);
    }
}
