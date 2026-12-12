using CommandLine;
using CommandLine.Text;

namespace tailDotNet.Console
{
	/// <summary>
	/// TailOptions reflects the UNIX tail command options where feasable.
	/// </summary>
	public class TailOptions
	{
		[Option('e', "excludefilter", HelpText = "don't write to the console if the specified string exists in the current tail", SetName = "filtering")]
		public string ExclusionFilter {get;set;}

		[Option('f', "follow", Default = false, HelpText = "output appended data as the file grows")]
		public bool Follow { get; set; }

		[Option('i', "includefilter", HelpText = "write to the console only if the specified string exists in the current tail", SetName = "filtering")]
		public string InclusionFilter { get; set; }

		[Option('n', "lines", Default = 10, HelpText = "output the last N lines, instead of the last 10")]
		public int Lines { get; set; }

		[Option('s', "sleep-interval", Default = 1.0d, HelpText = "with -f, sleep for approximately s seconds (default 1.0) between iterations")]
		public double SleepIntervalInSeconds { get; set; }

		[Option('~', "version", Default = false, HelpText = "output version information and exit")]
		public bool Version { get; set; }

		[Value(0, MetaName = "filename")]
		public string Filename { get; set; }

		public string GetUsage()
		{
			var parser = new Parser(settings => settings.HelpWriter = null);
			var parseResult = parser.ParseArguments<TailOptions>(new[] { "--help" });
			return HelpText.AutoBuild(parseResult);
		}
	}
}
