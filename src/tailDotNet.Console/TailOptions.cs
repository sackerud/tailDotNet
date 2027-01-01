namespace tailDotNet.Console;

/// <summary>
/// TailOptions reflects the UNIX tail command options where feasible.
/// </summary>
public class TailOptions
{
    public string ExclusionFilter { get; set; }
    public string ExclusionRegExFilter { get; set; }
    public bool Follow { get; set; }
    public string InclusionFilter { get; set; }
    public string InclusionRegExFilter { get; set; }
    public int Lines { get; set; } = 10;
    public double SleepIntervalInSeconds { get; set; } = 1.0d;
    public bool ShowFileSizeStatus { get; set; }
    public bool Version { get; set; }
    internal bool VersionIncludesApplicationName { get; set; }
    public string Filename { get; set; }

    public string GetUsage()
    {
        return @$"Usage: tail [options] filename
               -e, --excludefilter <text> Don't write lines containing this text
               -er <regex>                Don't write lines matching this regular expression
               -f, --follow               Output appended data as the file grows
               -i, --includefilter <text> Write only lines containing this text
               -ir <regex>                Write only lines matching this regular expression
               -n, --lines <number>       Output the last N lines (default: 10)
               -s, --sleep-interval <s>   Poll interval in seconds with -f (default: 1.0)
                   --status               Show live file size in the terminal status bar
               -~, --version              Output version information and exit
               -h, --help                 Display this help screen";
    }
}
