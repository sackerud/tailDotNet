namespace tailDotNet.Test;

[TestClass]
public class TailWatcherPoolTest
{
    [TestMethod]
    public void Add_and_get_watcher_tracks_watcher_and_reports_missing_ids()
    {
        var pool = new TailWatcherPool();
        var watcher = new FakeWatcher();

        var id = pool.Add(watcher);

        Assert.AreNotEqual(Guid.Empty, id);
        Assert.AreEqual(1, pool.Count());
        Assert.AreSame(watcher, pool.GetWatcherById(id));
        Assert.IsNull(pool.GetWatcherById(Guid.NewGuid()));
    }

    [TestMethod]
    public void GetFileWatcherByFileName_returns_matching_file_watchers_only()
    {
        var pool = new TailWatcherPool();
        var matching = CreateFileWatcher("app.log");
        var other = CreateFileWatcher("other.log");
        pool.Add(new FakeWatcher());
        pool.Add(matching);
        pool.Add(other);

        var results = pool.GetFileWatcherByFileName("app.log");

        Assert.AreEqual(1, results.Count);
        Assert.AreSame(matching, results[0]);
    }

    [TestMethod]
    public void Remove_removes_the_supplied_watcher_instance()
    {
        var pool = new TailWatcherPool();
        var watcher = new FakeWatcher();
        var id = pool.Add(watcher);

        pool.Remove(watcher);

        Assert.AreEqual(0, pool.Count());
        Assert.IsNull(pool.GetWatcherById(id));
    }

    [TestMethod]
    public void Remove_does_nothing_when_watcher_is_not_in_pool()
    {
        var pool = new TailWatcherPool();
        pool.Add(new FakeWatcher());

        pool.Remove(new FakeWatcher());

        Assert.AreEqual(1, pool.Count());
    }

    [TestMethod]
    public void Suspend_resume_and_dispose_all_forward_to_each_watcher()
    {
        var pool = new TailWatcherPool();
        var first = new FakeWatcher();
        var second = new FakeWatcher();
        pool.Add(first);
        pool.Add(second);

        pool.SuspendAll();
        Assert.IsTrue(first.IsPaused);
        Assert.IsTrue(second.IsPaused);

        pool.ResumeAll();
        Assert.IsFalse(first.IsPaused);
        Assert.IsFalse(second.IsPaused);

        pool.DisposeAll();
        Assert.AreEqual(1, first.DisposeCount);
        Assert.AreEqual(1, second.DisposeCount);
    }

    private static FileWatcher CreateFileWatcher(string fileName)
    {
        return new FileWatcher(new FakeStreamReader(), new FakeSleeper())
        {
            Configuration = new FileWatchConfiguration { FileName = fileName }
        };
    }

    private sealed class FakeWatcher : IWatcher
    {
        public IWatchConfiguration Configuration { get; set; }
        public bool IsPaused { get; private set; }
        public int DisposeCount { get; private set; }

        public void Pause() => IsPaused = true;
        public void Resume() => IsPaused = false;
        public void Start() { }
        public void Dispose() => DisposeCount++;
        public IDisposable Subscribe(IObserver<TailPayload> observer) => new System.Threading.CancellationTokenSource();
    }
}
