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
    public void FileResourceLocator_stores_filename()
    {
        var locator = new FileResourceLocator
        {
            Filename = "app.log"
        };

        Assert.AreEqual("app.log", locator.Filename);
    }

    [TestMethod]
    public void TailPayload_stores_values()
    {
        var payload = new TailPayload
        {
            TailString = "new content",
            TailEvent = FileEvent.TailGrown
        };

        Assert.AreEqual("new content", payload.TailString);
        Assert.AreEqual(FileEvent.TailGrown, payload.TailEvent);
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
