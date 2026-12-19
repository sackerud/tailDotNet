namespace tailDotNet.Test.tailDotNet.Core.Watchers;

[TestClass]
public class FileWatcherTest
{
    [TestMethod]
    public void Constructor_should_throw_when_streamReader_is_null()
        => Assert.ThrowsExactly<ArgumentNullException>(() => new FileWatcher(null, new FakeSleeper(), new FileWatchConfiguration()));

    [TestMethod]
    public void Constructor_should_throw_when_sleeper_is_null()
        => Assert.ThrowsExactly<ArgumentNullException>(() => new FileWatcher(new FakeStreamReader(), null, new FileWatchConfiguration()));

    [TestMethod]
    public void Constructor_should_throw_when_configuration_is_null()
        => Assert.ThrowsExactly<ArgumentNullException>(() => new FileWatcher(new FakeStreamReader(), new FakeSleeper(), null));

    [TestMethod]
    public void Tail_should_not_be_considered_as_grown_when_exclusion_filter_matches_the_payload()
    {
        var sut = CreateSut();
        var watchConf = new FileWatchConfiguration
        {
            WatchFilter = new WatchFilter { ExclusionFilter = new Filter { SimpleFilter = "splunk" } }
        };

        var actual = sut.TailHasGrownButShallObserversBeNotified(watchConf, "I'm a splunk!");

        Assert.IsFalse(actual);
    }

    [TestMethod]
    public void Tail_should_be_considered_as_grown_when_exclusion_filter_does_not_match_the_payload()
    {
        var sut = CreateSut();
        var watchConf = new FileWatchConfiguration
        {
            WatchFilter = new WatchFilter { ExclusionFilter = new Filter { SimpleFilter = "hello" } }
        };

        var actual = sut.TailHasGrownButShallObserversBeNotified(watchConf, "I'm a splunk!");

        Assert.IsTrue(actual);
    }

    [TestMethod]
    public void Inclusion_filter_should_be_case_insensetive()
    {
        var sut = CreateSut();
        var watchConf = new FileWatchConfiguration
        {
            WatchFilter = new WatchFilter { InclusionFilter = new Filter { SimpleFilter = "hello" } }
        };

        var actual = sut.TailHasGrownButShallObserversBeNotified(watchConf, "HELLO!");

        Assert.IsTrue(actual);
    }

    [TestMethod]
    public void Exclusion_filter_should_be_case_insensetive()
    {
        var sut = CreateSut();
        var watchConf = new FileWatchConfiguration
        {
            WatchFilter = new WatchFilter { ExclusionFilter = new Filter { SimpleFilter = "hello" } }
        };

        var actual = sut.TailHasGrownButShallObserversBeNotified(watchConf, "HELLO!");

        Assert.IsFalse(actual);
    }

    [TestMethod]
    public void Regex_inclusion_filter_should_match_case_insensitively()
    {
        var sut = CreateSut();
        var watchConf = new FileWatchConfiguration
        {
            WatchFilter = new WatchFilter { InclusionFilter = new Filter { RegExFilter = @"error\s+\d+" } }
        };

        var actual = sut.TailHasGrownButShallObserversBeNotified(watchConf, "ERROR 42");

        Assert.IsTrue(actual);
    }

    [TestMethod]
    public void Regex_inclusion_filter_should_match_structured_server_error_logs_only()
    {
        var sut = CreateSut();
        var watchConf = new FileWatchConfiguration
        {
            WatchFilter = new WatchFilter
            {
                InclusionFilter = new Filter
                {
                    RegExFilter = @"^\[(ERROR|FATAL)\]\s+\d{4}-\d{2}-\d{2}\s+request=[a-f0-9]{8}\s+status=5\d{2}$"
                }
            }
        };

        Assert.IsTrue(sut.TailHasGrownButShallObserversBeNotified(
            watchConf, "[error] 2026-12-19 request=ab12cd34 status=503"));
        Assert.IsTrue(sut.TailHasGrownButShallObserversBeNotified(
            watchConf, "[FATAL] 2026-12-19 request=00ff1234 status=500"));
        Assert.IsFalse(sut.TailHasGrownButShallObserversBeNotified(
            watchConf, "[INFO] 2026-12-19 request=ab12cd34 status=503"));
        Assert.IsFalse(sut.TailHasGrownButShallObserversBeNotified(
            watchConf, "[ERROR] 2026-12-19 request=ab12cd34 status=404"));
        Assert.IsFalse(sut.TailHasGrownButShallObserversBeNotified(
            watchConf, "prefix [ERROR] 2026-12-19 request=ab12cd34 status=503"));
    }

    [TestMethod]
    public void Regex_exclusion_filter_should_reject_matching_payloads_case_insensitively()
    {
        var sut = CreateSut();
        var watchConf = new FileWatchConfiguration
        {
            WatchFilter = new WatchFilter { ExclusionFilter = new Filter { RegExFilter = @"debug\s+\d+" } }
        };

        var actual = sut.TailHasGrownButShallObserversBeNotified(watchConf, "DEBUG 42");

        Assert.IsFalse(actual);
    }

    private static FileWatcher CreateSut() => new FileWatcher(new FakeStreamReader(), new FakeSleeper(), new FileWatchConfiguration());
}
