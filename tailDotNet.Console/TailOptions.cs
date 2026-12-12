namespace tailDotNet.Console;

/// <summary>
/// TailOptions reflects the UNIX tail command options where feasible.
/// </summary>
public class TailOptions
{
    public string ExclusionFilter { get; set; }
    public bool Follow { get; set; }
    public string InclusionFilter { get; set; }
    public int Lines { get; set; } = 10;
    public double SleepIntervalInSeconds { get; set; } = 1.0d;
    public bool Version { get; set; }
    internal bool VersionIncludesApplicationName { get; set; }
    public string Filename { get; set; }

    public string GetUsage()
    {
        return "Usage: tail [options] filename" + Environment.NewLine +
               "  -e, --excludefilter <text>  Don't write lines containing this text" + Environment.NewLine +
               "  -f, --follow               Output appended data as the file grows" + Environment.NewLine +
               "  -i, --includefilter <text> Write only lines containing this text" + Environment.NewLine +
               "  -n, --lines <number>       Output the last N lines (default: 10)" + Environment.NewLine +
               "  -s, --sleep-interval <s>   Poll interval in seconds with -f (default: 1.0)" + Environment.NewLine +
               "  -~, --version              Output version information and exit" + Environment.NewLine +
               "  -h, --help                 Display this help screen";
    }
}
