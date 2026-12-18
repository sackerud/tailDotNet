using System.Diagnostics;
using System.Threading.Tasks;

namespace tailDotNet.Test;

[TestClass]
public class ProgramFollowTest
{
    [TestMethod]
    public async Task Main_with_follow_argument_writes_lines_appended_after_start()
    {
        var fileName = Path.Combine(Path.GetTempPath(), $"tailDotNet-{Guid.NewGuid():N}.log");
        var initialLine = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        var followedLine = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var process = new Process();
        process.StartInfo = new ProcessStartInfo
        {
            FileName = Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            CreateNoWindow = true
        };
        process.StartInfo.ArgumentList.Add(typeof(Program).Assembly.Location);
        process.StartInfo.ArgumentList.Add("-f");
        process.StartInfo.ArgumentList.Add("-s");
        process.StartInfo.ArgumentList.Add("1");
        process.StartInfo.ArgumentList.Add(fileName);
        process.OutputDataReceived += (_, eventArgs) =>
        {
            if (eventArgs.Data == "existing line") initialLine.TrySetResult(eventArgs.Data);
            if (eventArgs.Data == "followed line") followedLine.TrySetResult(eventArgs.Data);
        };

        var processStarted = false;
        try
        {
            File.WriteAllText(fileName, "existing line");
            processStarted = process.Start();
            Assert.IsTrue(processStarted, "The tail process did not start.");
            process.BeginOutputReadLine();

            var initialOutput = await Task.WhenAny(initialLine.Task, Task.Delay(TimeSpan.FromSeconds(10)));
            Assert.AreSame(initialLine.Task, initialOutput, "The initial file contents were not written.");
            await Task.Delay(TimeSpan.FromMilliseconds(1100));

            File.AppendAllText(fileName, $"{Environment.NewLine}followed line{Environment.NewLine}");

            var appendedOutput = await Task.WhenAny(followedLine.Task, Task.Delay(TimeSpan.FromSeconds(10)));
            Assert.AreSame(followedLine.Task, appendedOutput, "The appended file contents were not followed.");
            Assert.AreEqual("followed line", await followedLine.Task);
        }
        finally
        {
            if (processStarted && !process.HasExited)
            {
                process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync();
            }

            File.Delete(fileName);
        }
    }
}
