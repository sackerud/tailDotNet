namespace tailDotNet.Test;

internal class FakeEnvironment : IEnvironment
{
    public int LastExitCode { get; private set; }

    public void Exit(int exitCode)
    {
        LastExitCode = exitCode;
    }
}