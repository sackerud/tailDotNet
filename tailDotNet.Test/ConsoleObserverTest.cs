namespace tailDotNet.Test;

[TestClass]
public class ConsoleObserverTest
{
    [TestMethod]
    public void OnNext_writes_only_nonempty_tail_growth_payloads()
    {
        var originalOutput = System.Console.Out;
        var originalColor = System.Console.ForegroundColor;
        using var output = new StringWriter();

        try
        {
            System.Console.SetOut(output);
            var observer = new tailDotNet.Observers.ConsoleObserver();

            observer.OnNext(new TailPayload { TailEvent = FileEvent.NotFound, TailString = "ignored" });
            observer.OnNext(new TailPayload { TailEvent = FileEvent.TailGrown, TailString = string.Empty });
            observer.OnNext(new TailPayload { TailEvent = FileEvent.TailGrown, TailString = "ready" });
            observer.OnNext(new TailPayload { TailEvent = FileEvent.TailGrown, TailString = "warning" });
            observer.OnNext(new TailPayload { TailEvent = FileEvent.TailGrown, TailString = "healthy" });

            Assert.AreEqual("readywarninghealthy", output.ToString());
        }
        finally
        {
            System.Console.SetOut(originalOutput);
            System.Console.ForegroundColor = originalColor;
        }
    }

    [TestMethod]
    public void OnError_and_OnCompleted_throw_their_errors()
    {
        var observer = new tailDotNet.Observers.ConsoleObserver();
        var expected = new InvalidOperationException("observer error");

        var actual = Assert.ThrowsExactly<InvalidOperationException>(() => observer.OnError(expected));
        Assert.AreSame(expected, actual);
        Assert.ThrowsExactly<NotImplementedException>(() => observer.OnCompleted());
    }
}
