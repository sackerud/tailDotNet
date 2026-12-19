namespace tailDotNet.Core.Readers;

public interface IWatcher : IDisposable
{
    bool IsPaused { get; }
    void Pause();
    void Resume();
    void Start();
    IDisposable Subscribe(IObserver<TailPayload> observer);
}