namespace tailDotNet.Test.tailDotNet.Core.Watchers;

[TestClass]
public class FileWatcherTest
{
    [TestMethod]
    public void Constructor_should_throw_when_streamReader_is_null()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new FileWatcher(null, new FakeSleeper(), new FileWatchConfiguration()));
    }

    [TestMethod]
    public void Constructor_should_throw_when_sleeper_is_null()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new FileWatcher(new FakeStreamReader(), null, new FileWatchConfiguration()));
    }

    [TestMethod]
    public void Constructor_should_throw_when_configuration_is_null()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new FileWatcher(new FakeStreamReader(), new FakeSleeper(), null));
    }

    [TestMethod]
    public void IsPaused_should_return_after_calling_pause()
    {
        IWatcher fileWatcher = new FakeFileWatcher();

        var observer = new FileWatchObserver();
        fileWatcher.Subscribe(observer);
        fileWatcher.Start();

        fileWatcher.Pause();
        Assert.IsTrue(fileWatcher.IsPaused);
    }

    [TestMethod]
    public void Adding_new_string_to_fileWatcher_can_be_observed()
    {
        var fileWatcher = new FakeFileWatcher();
        var observer = new FileWatchObserver();

        fileWatcher.Subscribe(observer);
        fileWatcher.Start();

        var expectedTailString = $"This is a string with a newline{Environment.NewLine}This is the next row";
        fileWatcher.AddTextToFile(expectedTailString);

        Assert.AreEqual(expectedTailString, observer.GetObservedStrings());
    }

    [TestMethod]
    public void Tail_should_not_be_considered_as_grown_when_exclusion_filter_matches_the_payload()
    {
        var target = new FileWatcher(new FakeStreamReader(), new FakeSleeper(), new FileWatchConfiguration());
        var watchConf = new FileWatchConfiguration
        {
            WatchFilter = new WatchFilter { ExclusionFilter = new Filter { SimpleFilter = "splunk" } }
        };

        var actual = target.TailHasGrownButShallObserversBeNotified(watchConf, "I'm a splunk!");
        Assert.IsFalse(actual);
    }

    [TestMethod]
    public void Tail_should_be_considered_as_grown_when_exclusion_filter_does_not_match_the_payload()
    {
        var target = new FileWatcher(new FakeStreamReader(), new FakeSleeper(), new FileWatchConfiguration());
        var watchConf = new FileWatchConfiguration
        {
            WatchFilter = new WatchFilter { ExclusionFilter = new Filter { SimpleFilter = "hello" } }
        };

        var actual = target.TailHasGrownButShallObserversBeNotified(watchConf, "I'm a splunk!");
        Assert.IsTrue(actual);
    }

    [TestMethod]
    public void Inclusion_filter_should_be_case_insensetive()
    {
        var target = new FileWatcher(new FakeStreamReader(), new FakeSleeper(), new FileWatchConfiguration());
        var watchConf = new FileWatchConfiguration
        {
            WatchFilter = new WatchFilter { InclusionFilter = new Filter { SimpleFilter = "hello" } }
        };

        var actual = target.TailHasGrownButShallObserversBeNotified(watchConf, "HELLO!");
        Assert.IsTrue(actual);
    }

    [TestMethod]
    public void Exclusion_filter_should_be_case_insensetive()
    {
        var target = new FileWatcher(new FakeStreamReader(), new FakeSleeper(), new FileWatchConfiguration());
        var watchConf = new FileWatchConfiguration
        {
            WatchFilter = new WatchFilter { ExclusionFilter = new Filter { SimpleFilter = "hello" } }
        };

        var actual = target.TailHasGrownButShallObserversBeNotified(watchConf, "HELLO!");
        Assert.IsFalse(actual);
    }

    [TestMethod]
    public void Regex_inclusion_filter_should_match_case_insensitively()
    {
        var target = new FileWatcher(new FakeStreamReader(), new FakeSleeper(), new FileWatchConfiguration());
        var watchConf = new FileWatchConfiguration
        {
            WatchFilter = new WatchFilter { InclusionFilter = new Filter { RegExFilter = @"error\s+\d+" } }
        };

        var actual = target.TailHasGrownButShallObserversBeNotified(watchConf, "ERROR 42");

        Assert.IsTrue(actual);
    }

    [TestMethod]
    public void Regex_inclusion_filter_should_match_structured_server_error_logs_only()
    {
        var target = new FileWatcher(new FakeStreamReader(), new FakeSleeper(), new FileWatchConfiguration());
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

        Assert.IsTrue(target.TailHasGrownButShallObserversBeNotified(
            watchConf, "[error] 2026-12-19 request=ab12cd34 status=503"));
        Assert.IsTrue(target.TailHasGrownButShallObserversBeNotified(
            watchConf, "[FATAL] 2026-12-19 request=00ff1234 status=500"));
        Assert.IsFalse(target.TailHasGrownButShallObserversBeNotified(
            watchConf, "[INFO] 2026-12-19 request=ab12cd34 status=503"));
        Assert.IsFalse(target.TailHasGrownButShallObserversBeNotified(
            watchConf, "[ERROR] 2026-12-19 request=ab12cd34 status=404"));
        Assert.IsFalse(target.TailHasGrownButShallObserversBeNotified(
            watchConf, "prefix [ERROR] 2026-12-19 request=ab12cd34 status=503"));
    }

    [TestMethod]
    public void Regex_exclusion_filter_should_reject_matching_payloads_case_insensitively()
    {
        var target = new FileWatcher(new FakeStreamReader(), new FakeSleeper(), new FileWatchConfiguration());
        var watchConf = new FileWatchConfiguration
        {
            WatchFilter = new WatchFilter { ExclusionFilter = new Filter { RegExFilter = @"debug\s+\d+" } }
        };

        var actual = target.TailHasGrownButShallObserversBeNotified(watchConf, "DEBUG 42");

        Assert.IsFalse(actual);
    }

    internal class FileWatchObserver : IObserver<TailPayload>
    {
        private StringBuilder StringBuilder { get; } = new StringBuilder();

        internal string GetObservedStrings()
        {
            return StringBuilder.ToString();
        }

        public void OnCompleted() { throw new NotImplementedException(); }

        public void OnError(Exception error) { throw error; }

        public void OnNext(TailPayload value)
        {
            if (value.TailEvent == FileEvent.TailGrown)
                StringBuilder.Append(value.TailString);
        }
    }

    private class FakeFileWatcher : IWatcher
    {

        public FakeFileWatcher()
        {
            _observers = [];
        }

        public IWatchConfiguration Configuration { get; set; }

        public bool IsPaused { get; private set; }

        public void Pause() { IsPaused = true; }
        public void Resume() { IsPaused = false; }

        public void Start() { }

        internal void AddTextToFile(string text)
        {
            var payload = new TailPayload { TailString = text, TailEvent = FileEvent.TailGrown };

            foreach (var observer in _observers)
            {
                observer.OnNext(payload);
            }
        }

        public void Dispose() { }

        private List<IObserver<TailPayload>> _observers;
        public IDisposable Subscribe(IObserver<TailPayload> observer)
        {
            if (!_observers.Contains(observer))
                _observers.Add(observer);
            return new System.Threading.CancellationTokenSource();
        }
    }
}
