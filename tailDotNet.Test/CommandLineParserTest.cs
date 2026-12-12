using System;
using CommandLine;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace tailDotNet.Test
{
	[TestClass]
	public class CommandLineParserTest
	{
		[TestMethod]
		public void ParseInclusionFilterFromArguments()
		{
			var result = Parser.Default.ParseArguments<Console.TailOptions>(new[] { "-i", "boing" });
			var options = ((Parsed<Console.TailOptions>)result).Value;

			Assert.AreEqual("boing", options.InclusionFilter);
		}

		[TestMethod]
		public void Inclusion_and_exclusion_filter_should_be_mutually_exclusive()
		{
			var args = new[]
			{
				"-e", "Exclude this",
				"-i", "Include this"
			};

			Assert.ThrowsExactly<NotSupportedException>(() => Console.Program.Main(args));
		}
	}
}