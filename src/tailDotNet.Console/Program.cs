namespace tailDotNet.Console;

public static class Program
{
    internal static TailOptions Options = new();
    internal static IEnvironment CurrentEnvironment { get; set; } = new RealEnvironment();

    public static void Main(string[] args)
    {
        System.Console.OutputEncoding = new UTF8Encoding(false);
        AppDomain.CurrentDomain.UnhandledException += UnhandledExceptionHandler;
        System.Console.CancelKeyPress += ConsoleOnCancelKeyPress;

        try
        {
            if (PopulateOptionsFromCommandArgs(args))
            {
                if (Options.Version)
                {
                    SpitVersionInfoAndExit(Options);

                    // XXX: Dirty trick to emulate that FakeEnvironment prevents further execution
                    if (CurrentEnvironment is not RealEnvironment) return;
                }

                var statusBar = Options.ShowFileSizeStatus ? new FileSizeStatusBar(Options.Filename) : null;
                var configuration = TailOptionsToFileWatchConfiguration(Options, statusBar);
                if (configuration == null) return;

                System.Console.WriteLine(new FileTailSpitter().GetLastLinesFromFile(configuration));
                statusBar?.Refresh();

                if (Options.Follow) StartFileWatch(Options, statusBar);
            }
        }
        finally
        {
            ResetColorInConsole();
        }
    }

    internal static void UnhandledExceptionHandler(object sender, UnhandledExceptionEventArgs e)
    {
        System.Console.WriteLine($"An unexpected exception occured. Stack trace:{Environment.NewLine}{e.ExceptionObject.ToString()}");
        System.Console.WriteLine("Terminating...");
        ResetColorInConsole();
        CurrentEnvironment.Exit(1);
    }

    private static bool PopulateOptionsFromCommandArgs(string[] args)
    {
        if (!CommandLineOptionsParser.TryParse(args, out var options, out var showHelp, out var error))
        {
            if (showHelp)
            {
                System.Console.WriteLine(options.GetUsage());
            }
            else if (error != null)
            {
                System.Console.Error.WriteLine(error);
                System.Console.Error.WriteLine(options.GetUsage());
            }

            return false;
        }

        Options = options;
        return true;
    }

    private static void StartFileWatch(TailOptions options, FileSizeStatusBar statusBar)
    {
        if (options.Version) SpitVersionInfoAndExit(options);

        var conf = TailOptionsToFileWatchConfiguration(options, statusBar);
        if (conf == null) return;

        var sleeper = new ThreadSleeper();
        var streamReader = new TailStreamReader(conf.FileName);
        var fileWatcher = new FileWatcher(streamReader, sleeper, conf);
        fileWatcher.Start();
    }

    private static void SpitVersionInfoAndExit(TailOptions options)
    {
        var version = GetAssemblyVersion();
        var versionText = options.VersionIncludesApplicationName
            ? $"{Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyTitleAttribute>().Title} {version}"
            : version.ToString();
        System.Console.WriteLine(versionText);
        CurrentEnvironment.Exit(0);
    }

    private static Version GetAssemblyVersion()
    {
        return Assembly.GetExecutingAssembly().GetName().Version;
    }

    private static FileWatchConfiguration TailOptionsToFileWatchConfiguration(
        TailOptions options,
        FileSizeStatusBar statusBar = null)
    {
        var assertionResult = AssertFileExists(options);
        if (!assertionResult.FileExists)
        {
            System.Console.WriteLine(assertionResult.AssertionFailedReason);
            CurrentEnvironment.Exit(0);
            return null;
        }

        var conf = new FileWatchConfiguration
        {
            PollIntervalInMs = (int)options.SleepIntervalInSeconds * 1000,
            Observer = statusBar == null
                ? new ConsoleObserver()
                : new ConsoleObserver(statusBar.Refresh),
            FileName = options.Filename,
            NumberOfLinesToOutputWhenWatchingStarts = options.Lines
        };

        if (!string.IsNullOrWhiteSpace(options.InclusionFilter)
            || !string.IsNullOrWhiteSpace(options.InclusionRegExFilter))
        {
            conf.WatchFilter = new WatchFilter
            {
                InclusionFilter = new Filter
                {
                    SimpleFilter = options.InclusionFilter,
                    RegExFilter = options.InclusionRegExFilter
                }
            };
        }

        if (!string.IsNullOrWhiteSpace(options.ExclusionFilter)
            || !string.IsNullOrWhiteSpace(options.ExclusionRegExFilter))
        {
            conf.WatchFilter = new WatchFilter
            {
                ExclusionFilter = new Filter
                {
                    SimpleFilter = options.ExclusionFilter,
                    RegExFilter = options.ExclusionRegExFilter
                }
            };
        }

        return conf;
    }

    private static FileExistsAssertionResult AssertFileExists(TailOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.Filename))
        {
            return new FileExistsAssertionResult
            {
                AssertionFailedReason = $"You must specify a file to tail. Example: 'tail someLogFile.log'{Environment.NewLine}{options.GetUsage()}"
            };
        }

        var fileName = options.Filename;

        if (!File.Exists(fileName)) return new FileExistsAssertionResult
        {
            AssertionFailedReason = $"{fileName} does not exist"
        };

        return new FileExistsAssertionResult { FileExists = true };
    }

    private static void ConsoleOnCancelKeyPress(object sender, ConsoleCancelEventArgs consoleCancelEventArgs)
    {
        ResetColorInConsole();
    }

    private static void ResetColorInConsole()
    {
        System.Console.ResetColor();
    }
}

internal class FileExistsAssertionResult
{
    public bool FileExists { get; set; }
    public string AssertionFailedReason { get; set; }
}