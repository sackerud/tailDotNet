using System.Text.RegularExpressions;

namespace tailDotNet.Watchers;

public class FileWatcher : IWatcher, IObservable<TailPayload>
{
    private readonly ISleeper _sleeper;
    private readonly IWatchConfiguration _configuration;
    private readonly IStreamReader _streamReader;
    private long _lastMaxOffset;

    /// <summary>
    /// Internal constructor to enable adding the configuration after the instance has been created
    /// </summary>
    public FileWatcher(IStreamReader streamReader, ISleeper sleeper, IWatchConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(streamReader);
        ArgumentNullException.ThrowIfNull(sleeper);
        ArgumentNullException.ThrowIfNull(configuration);

        _sleeper = sleeper;
        _streamReader = streamReader;
        _configuration = configuration;
    }

    public bool IsPaused { get; private set; }
    public void Pause() { IsPaused = true; }
    public void Resume() { IsPaused = false; }

    /// <summary>
    /// Starts tailing a file. If changes are detected in the tailed file, the
    /// <see cref="IObserver{T}.OnNext"/> will be called. The subscription to this
    /// observable class will be started an observer exists in the <see cref="FileWatchConfiguration"/>
    /// sent to this class. 
    /// </summary>
    public void Start()
    {
        IsPaused = false;
        StartSubscriptionIfObserverExists(_configuration);
        _lastMaxOffset = _streamReader.BaseStream.Length;

        while (!IsPaused)
        {
            var tailString = GetTail();

            if (tailString != string.Empty)
                NotifyObserversThatTailHasGrown(tailString);

            _sleeper.Sleep(_configuration.PollIntervalInMs);
        }
    }

    private void NotifyObserversThatTailHasGrown(string tailString)
    {
        if (TailHasGrownButShallObserversBeNotified(_configuration, tailString) == false) return;

        var payload = new TailPayload { TailString = tailString, TailEvent = FileEvent.TailGrown };

        foreach (var observer in _observers)
        {
            observer.OnNext(payload);
        }
    }

    internal bool TailHasGrownButShallObserversBeNotified(IWatchConfiguration conf, string tailString)
    {
        if (conf.HasWatchFilter == false) return true;

        if (conf.WatchFilter.InclusionFilter != null)
            return FilterMatches(conf.WatchFilter.InclusionFilter, tailString);

        if (conf.WatchFilter.ExclusionFilter != null)
            return !FilterMatches(conf.WatchFilter.ExclusionFilter, tailString);

        return true;
    }

    private static bool FilterMatches(Filter filter, string tailString)
    {
        var simpleFilterMatches = filter.SimpleFilter != null
            && tailString.ToLower().Contains(filter.SimpleFilter.ToLower());

        var regExFilterMatches = filter.RegExFilter != null
            && Regex.IsMatch(tailString, filter.RegExFilter, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        return simpleFilterMatches || regExFilterMatches;
    }

    private string GetTail()
    {
        //if the file size has not changed, idle
        if (_streamReader.BaseStream.Length == _lastMaxOffset) return string.Empty;

        var stringBuffer = new StringBuilder();

        //seek to the last max offset
        _streamReader.BaseStream.Seek(_lastMaxOffset, SeekOrigin.Begin);

        //read out of the file until the EOF
        stringBuffer.Append(_streamReader.ReadToEnd());

        //update the last max offset
        _lastMaxOffset = _streamReader.BaseStream.Position;

        return stringBuffer.ToString();
    }

    /// <summary>
    /// If an observer exists in the configuration sent to this class, its
    /// <see cref="IObservable{T}.Subscribe"/> method is called.
    /// </summary>
    private void StartSubscriptionIfObserverExists(IWatchConfiguration conf)
    {
        if (conf?.Observer == null) return;

        Subscribe(conf.Observer);
    }

    /// <summary>
    /// Disposes the internal <see cref="StreamReader"/> and removes all observers.
    /// </summary>
    public void Dispose()
    {
        Pause();

        if (_streamReader == null) return;

        _streamReader.Dispose();
        _observers.Clear();
    }

    private readonly List<IObserver<TailPayload>> _observers = [];
    public IDisposable Subscribe(IObserver<TailPayload> observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
        return new ObserverSubscription(_observers, observer);
    }

    private sealed class ObserverSubscription : IDisposable
    {
        private readonly List<IObserver<TailPayload>> _observers;
        private readonly IObserver<TailPayload> _observer;

        public ObserverSubscription(List<IObserver<TailPayload>> observers, IObserver<TailPayload> observer)
        {
            _observers = observers;
            _observer = observer;
        }

        public void Dispose() => _observers.Remove(_observer);
    }
}
