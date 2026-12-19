namespace tailDotNet.Test.tailDotNet.Console;

[TestClass]
public class CommandLineOptionsParserTest
{
    [TestMethod]
    public void Should_parse_options_and_defaults_from_arguments()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["-f", "--lines=3", "-i", "error", "-s", "0.5", "app.log"],
            out var options,
            out var showHelp,
            out var error);

        Assert.IsTrue(parsed, error);
        Assert.IsFalse(showHelp);
        Assert.IsNull(error);
        Assert.IsTrue(options.Follow);
        Assert.AreEqual(3, options.Lines);
        Assert.AreEqual("error", options.InclusionFilter);
        Assert.AreEqual(0.5d, options.SleepIntervalInSeconds);
        Assert.AreEqual("app.log", options.Filename);
        Assert.IsFalse(options.VersionIncludesApplicationName);
        Assert.AreEqual(10, new TailOptions().Lines);
    }

    [TestMethod]
    public void Regex_filters_should_be_parsed_from_short_options()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["-ir", "error\\d+", "app.log"],
            out var options,
            out var showHelp,
            out var error);

        Assert.IsTrue(parsed, error);
        Assert.IsFalse(showHelp);
        Assert.AreEqual("error\\d+", options.InclusionRegExFilter);
        Assert.IsNull(options.ExclusionRegExFilter);

        parsed = CommandLineOptionsParser.TryParse(
            ["-er=debug.*", "app.log"],
            out options,
            out showHelp,
            out error);

        Assert.IsTrue(parsed, error);
        Assert.IsFalse(showHelp);
        Assert.AreEqual("debug.*", options.ExclusionRegExFilter);
        Assert.IsNull(options.InclusionRegExFilter);
    }

    [TestMethod]
    public void Number_of_lines_to_should_default_to_10_if_not_specified()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["app.log"],
            out var options,
            out var showHelp,
            out var error);
        Assert.IsTrue(parsed, error);
        Assert.IsFalse(showHelp);
        Assert.IsNull(error);
        Assert.AreEqual(10, options.Lines);
    }

    [TestMethod]
    public void Help_argument_requests_help_without_parsing_remaining_arguments()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["--help"],
            out var options,
            out var showHelp,
            out var error);

        Assert.IsFalse(parsed);
        Assert.IsTrue(showHelp);
        Assert.IsNull(error);
        Assert.Contains("Usage: tail", options.GetUsage());
    }

    [TestMethod]
    public void Missing_option_value_for_lines_should_raise_error()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["--lines"],
            out _,
            out var showHelp,
            out var error);

        Assert.IsFalse(parsed);
        Assert.IsFalse(showHelp);
        Assert.AreEqual("Option --lines requires a value.", error);
    }

    [TestMethod]
    public void Inclusion_and_exclusion_filter_should_be_mutually_exclusive()
    {
        var args = new[]
        {
            "-e", "Exclude this",
            "-i", "Include this"
        };
        Assert.ThrowsExactly<NotSupportedException>(() => CommandLineOptionsParser.TryParse(
            args, out _, out _, out _));

        var regexArgs = new[]
        {
            "-er", "Exclude this",
            "-i", "Include this"
        };
        Assert.ThrowsExactly<NotSupportedException>(() => CommandLineOptionsParser.TryParse(
            regexArgs, out _, out _, out _));
    }
}
