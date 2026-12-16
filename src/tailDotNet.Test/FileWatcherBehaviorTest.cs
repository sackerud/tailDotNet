namespace tailDotNet.Test;

[TestClass]
public class FileWatcherBehaviorTest
{
    [TestMethod]
    public void Start_notifies_observers_of_new_file_content_and_stops_when_paused()
    {
        var fileName = Path.Combine(Path.GetTempPath(), $"tailDotNet-{Guid.NewGuid():N}.log");
        File.WriteAllText(fileName, "initial");
        var observer = new RecordingObserver();
        FileWatcher watcher = null;
        var sleepCount = 0;
        var sleeper = new CallbackSleeper(_ =>
        {
            sleepCount++;
            if (sleepCount == 1)
                File.AppendAllText(fileName, " added");
            else
                watcher.Pause();
        });

        try
        {
            watcher = new FileWatcher(new TailStreamReader(fileName), sleeper)
            {
                Configuration = new FileWatchConfiguration
                {
                    FileName = fileName,
                    PollIntervalInMs = 25,
                    Observer = observer
                }
            };
            watcher.Subscribe(observer);

            watcher.Start();

            Assert.IsTrue(watcher.IsPaused);
            Assert.AreEqual(2, sleepCount);
            Assert.AreEqual(" added", observer.TailText);
            Assert.AreEqual(1, observer.PayloadCount);
        }
        finally
        {
            watcher?.Dispose();
            File.Delete(fileName);
        }
    }

    private sealed class CallbackSleeper : ISleeper
    {
        private readonly Action<int> _onSleep;

        public CallbackSleeper(Action<int> onSleep)
        {
            _onSleep = onSleep;
        }

        public void Sleep(int milliSecondsTimeout) => _onSleep(milliSecondsTimeout);
    }

    private sealed class RecordingObserver : IObserver<TailPayload>
    {
        public string TailText { get; private set; } = string.Empty;
        public int PayloadCount { get; private set; }

        public void OnNext(TailPayload value)
        {
            PayloadCount++;
            TailText += value.TailString;
        }

        public void OnError(Exception error) => throw error;
        public void OnCompleted() { }
    }
}
