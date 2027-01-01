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
    public void Status_option_should_enable_file_size_overlay()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["--status", "app.log"],
            out var options,
            out var showHelp,
            out var error);

        Assert.IsTrue(parsed, error);
        Assert.IsFalse(showHelp);
        Assert.IsTrue(options.ShowFileSizeStatus);
    }

    [TestMethod]
    public void Status_option_should_not_accept_a_value()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["--status=true", "app.log"],
            out _,
            out _,
            out var error);

        Assert.IsFalse(parsed);
        Assert.AreEqual("Option --status does not accept a value.", error);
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
    [DataRow("--excludefilter")]
    [DataRow("--includefilter")]
    [DataRow("--lines")]
    [DataRow("--sleep-interval")]
    public void Long_options_require_a_value(string optionName)
    {
        var parsed = CommandLineOptionsParser.TryParse(
            [optionName],
            out _,
            out _,
            out var error);
        Assert.AreEqual($"Option {optionName} requires a value.", error);
        Assert.IsFalse(parsed);
    }

    [TestMethod]
    [DataRow("-e")]
    [DataRow("-er")]
    [DataRow("-i")]
    [DataRow("-ir")]
    [DataRow("-n")]
    [DataRow("-s")]
    public void Short_options_require_a_value(string optionName)
    {
        var parsed = CommandLineOptionsParser.TryParse(
            [optionName],
            out _,
            out _,
            out var error);
        Assert.AreEqual($"Option {optionName} requires a value.", error);
        Assert.IsFalse(parsed);
    }

    [TestMethod]
    public void Number_of_lines_to_output_should_be_parsed_from_short_option()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["-n", "5", "app.log"],
            out var options,
            out _,
            out _);

        Assert.AreEqual(5, options.Lines);
    }

    [TestMethod]
    public void Number_of_lines_to_output_should_be_parsed_from_attached_short_option_value()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["-n5", "app.log"],
            out var options,
            out _,
            out var error);

        Assert.IsTrue(parsed, error);
        Assert.AreEqual(5, options.Lines);
        Assert.AreEqual("app.log", options.Filename);
    }

    [TestMethod]
    public void Number_of_lines_should_be_a_valid_integer()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["-n", "notanumber", "app.log"],
            out _,
            out _,
            out var error);
        Assert.IsFalse(parsed);
        Assert.AreEqual("Invalid line count: 'notanumber'", error);
    }

    [TestMethod]
    public void Version_should_be_parsed_from_short_option()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["-~", "app.log"],
            out _,
            out _,
            out var error);
        Assert.IsNull(error);
        Assert.IsTrue(parsed);
    }

    [TestMethod]
    public void Version_short_option_should_not_be_followed_by_an_inline_value()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["-~=nonsense"],
            out _,
            out _,
            out var error);
        Assert.AreEqual("Option -~ does not accept a value.", error);
        Assert.IsFalse(parsed);
    }

    [TestMethod]
    public void Version_long_option_should_not_be_followed_by_an_inline_value()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["--version=nonsense"],
            out _,
            out _,
            out var error);
        Assert.AreEqual("Option --version does not accept a value.", error);
        Assert.IsFalse(parsed);
    }

    [TestMethod]
    public void Follow_short_option_should_not_be_followed_by_an_inline_value()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["-f=nonsense"],
            out _,
            out _,
            out var error);
        Assert.AreEqual("Option -f does not accept a value.", error);
        Assert.IsFalse(parsed);
    }

    [TestMethod]
    public void Follow_long_option_should_not_be_followed_by_an_inline_value()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["--follow=nonsense"],
            out _,
            out _,
            out var error);
        Assert.AreEqual("Option --follow does not accept a value.", error);
        Assert.IsFalse(parsed);
    }

    [TestMethod]
    public void Follow_option_should_be_parsed_from_long_option()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["--follow", "app.log"],
            out var options,
            out _,
            out _);
        Assert.IsTrue(options.Follow);
    }

    [TestMethod]
    public void Excludefilter_option_should_be_parsed_from_long_option()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["--excludefilter", "debug", "app.log"],
            out var options,
            out _,
            out _);
        Assert.AreEqual("debug", options.ExclusionFilter);
    }

    [TestMethod]
    public void Includefilter_option_should_be_parsed_from_long_option()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["--includefilter", "error", "app.log"],
            out var options,
            out _,
            out _);
        Assert.AreEqual("error", options.InclusionFilter);
    }

    [TestMethod]
    public void Sleep_interval_option_should_be_parsed_from_long_option()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["--sleep-interval", "0.5", "app.log"],
            out var options,
            out _,
            out _);
        Assert.AreEqual(0.5d, options.SleepIntervalInSeconds);
    }

    [TestMethod]
    public void Sleep_interval_option_should_not_allow_non_double_value()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["--sleep-interval", "notadouble", "app.log"],
            out _,
            out _,
            out var error);
        Assert.IsFalse(parsed);
        Assert.AreEqual("Invalid sleep interval: 'notadouble'", error);
    }

    [TestMethod]
    public void End_of_options_marker_allows_a_dash_prefixed_filename()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["--", "-app.log"],
            out var options,
            out _,
            out var error);

        Assert.IsTrue(parsed, error);
        Assert.IsNull(error);
        Assert.AreEqual("-app.log", options.Filename);
    }

    [TestMethod]
    public void Unexpected_positional_argument_should_be_parsed_as_error()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["app.log", "unexpected.txt"],
            out _,
            out _,
            out var error);

        Assert.IsFalse(parsed);
        Assert.AreEqual("Unexpected argument: unexpected.txt", error);
    }

    [TestMethod]
    public void Unknown_option_should_be_parsed_as_error()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["--unknown", "5", "app.log"],
            out _,
            out _,
            out var error);
        Assert.IsFalse(parsed);
        Assert.AreEqual("Unknown option: --unknown", error);
    }

    [TestMethod]
    public void Unknown_short_option_should_be_parsed_as_error()
    {
        var parsed = CommandLineOptionsParser.TryParse(
            ["-%", "5", "app.log"],
            out _,
            out _,
            out var error);

        Assert.IsFalse(parsed);
        Assert.AreEqual("Unknown option: -%", error);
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
            out _,
            out var error);

        Assert.IsFalse(parsed);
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
