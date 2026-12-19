namespace tailDotNet.Core.Configuration;

public interface IWatchConfiguration
{
    int PollIntervalInMs { get; set; }

    IObserver<TailPayload> Observer { get; set; }

    WatchFilter WatchFilter { get; set; }
    bool HasWatchFilter { get; }
}