namespace tailDotNet.Console;

internal static class CommandLineOptionsParser
{
    public static bool TryParse(string[] args, out TailOptions options, out bool showHelp, out string error)
    {
        options = new TailOptions();
        showHelp = false;
        error = null;
        var endOfOptions = false;

        for (var index = 0; index < args.Length; index++)
        {
            var argument = args[index];

            if (!endOfOptions && argument == "--")
            {
                endOfOptions = true;
                continue;
            }

            if (endOfOptions || argument == "-" || !argument.StartsWith("-", StringComparison.Ordinal))
            {
                if (options.Filename != null)
                {
                    error = $"Unexpected argument: {argument}";
                    return false;
                }

                options.Filename = argument;
                continue;
            }

            if (argument == "--help" || argument == "-h")
            {
                showHelp = true;
                return false;
            }

            var separator = argument.IndexOf('=');
            var option = separator >= 0 ? argument.Substring(0, separator) : argument;
            var inlineValue = separator >= 0 ? argument.Substring(separator + 1) : null;

            if (argument.StartsWith("--", StringComparison.Ordinal))
            {
                if (!TryParseLongOption(option, inlineValue, args, ref index, options, out error)) return false;
                continue;
            }

            var shortOption = argument.Substring(1, 1);
            if (argument == "-ir" || argument == "-er")
            {
                option = argument;
            }
            else if (argument.Length > 2 && separator < 0)
            {
                inlineValue = argument.Substring(2);
                option = "-" + shortOption;
            }
            else
            {
                option = separator >= 0 ? argument.Substring(0, separator) : argument;
            }

            if (!TryParseShortOption(option, inlineValue, args, ref index, options, out error)) return false;
        }

        var hasExclusionFilter = !string.IsNullOrWhiteSpace(options.ExclusionFilter)
            || !string.IsNullOrWhiteSpace(options.ExclusionRegExFilter);
        var hasInclusionFilter = !string.IsNullOrWhiteSpace(options.InclusionFilter)
            || !string.IsNullOrWhiteSpace(options.InclusionRegExFilter);
        if (hasExclusionFilter && hasInclusionFilter)
        {
            throw new NotSupportedException("Exclusion filter and inclusion filter are mutually exclusive");
        }

        return true;
    }

    private static bool TryParseLongOption(
        string option,
        string inlineValue,
        string[] args,
        ref int index,
        TailOptions options,
        out string error)
    {
        error = null;

        switch (option)
        {
            case "--follow":
                if (inlineValue != null) return UnexpectedValue(option, out error);
                options.Follow = true;
                return true;
            case "--version":
                if (inlineValue != null) return UnexpectedValue(option, out error);
                options.Version = true;
                options.VersionIncludesApplicationName = true;
                return true;
            case "--status":
                if (inlineValue != null) return UnexpectedValue(option, out error);
                options.ShowFileSizeStatus = true;
                return true;
            case "--excludefilter":
                if (!TryReadValue(option, inlineValue, args, ref index, out var exclusionFilter, out error)) return false;
                options.ExclusionFilter = exclusionFilter;
                return true;
            case "--includefilter":
                if (!TryReadValue(option, inlineValue, args, ref index, out var inclusionFilter, out error)) return false;
                options.InclusionFilter = inclusionFilter;
                return true;
            case "--lines":
                if (!TryReadValue(option, inlineValue, args, ref index, out var lines, out error)) return false;
                return TryParseLines(lines, options, out error);
            case "--sleep-interval":
                if (!TryReadValue(option, inlineValue, args, ref index, out var interval, out error)) return false;
                return TryParseSleepInterval(interval, options, out error);
            default:
                error = $"Unknown option: {option}";
                return false;
        }
    }

    private static bool TryParseShortOption(
        string option,
        string inlineValue,
        string[] args,
        ref int index,
        TailOptions options,
        out string error)
    {
        error = null;

        switch (option)
        {
            case "-f":
                if (inlineValue != null) return UnexpectedValue(option, out error);
                options.Follow = true;
                return true;
            case "-~":
                if (inlineValue != null) return UnexpectedValue(option, out error);
                options.Version = true;
                return true;
            case "-e":
                if (!TryReadValue(option, inlineValue, args, ref index, out var exclusionFilter, out error)) return false;
                options.ExclusionFilter = exclusionFilter;
                return true;
            case "-er":
                if (!TryReadValue(option, inlineValue, args, ref index, out var exclusionRegExFilter, out error)) return false;
                options.ExclusionRegExFilter = exclusionRegExFilter;
                return true;
            case "-i":
                if (!TryReadValue(option, inlineValue, args, ref index, out var inclusionFilter, out error)) return false;
                options.InclusionFilter = inclusionFilter;
                return true;
            case "-ir":
                if (!TryReadValue(option, inlineValue, args, ref index, out var inclusionRegExFilter, out error)) return false;
                options.InclusionRegExFilter = inclusionRegExFilter;
                return true;
            case "-n":
                if (!TryReadValue(option, inlineValue, args, ref index, out var lines, out error)) return false;
                return TryParseLines(lines, options, out error);
            case "-s":
                if (!TryReadValue(option, inlineValue, args, ref index, out var interval, out error)) return false;
                return TryParseSleepInterval(interval, options, out error);
            default:
                error = $"Unknown option: {option}";
                return false;
        }
    }

    private static bool TryReadValue(
        string option,
        string inlineValue,
        string[] args,
        ref int index,
        out string value,
        out string error)
    {
        error = null;
        if (inlineValue != null)
        {
            value = inlineValue;
            return true;
        }

        if (index + 1 >= args.Length || args[index + 1] == "--")
        {
            value = null;
            error = $"Option {option} requires a value.";
            return false;
        }

        value = args[++index];
        return true;
    }

    private static bool TryParseLines(string value, TailOptions options, out string error)
    {
        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var lines))
        {
            options.Lines = lines;
            error = null;
            return true;
        }

        error = $"Invalid line count: '{value}'";
        return false;
    }

    private static bool TryParseSleepInterval(string value, TailOptions options, out string error)
    {
        if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var interval))
        {
            options.SleepIntervalInSeconds = interval;
            error = null;
            return true;
        }

        error = $"Invalid sleep interval: '{value}'";
        return false;
    }

    private static bool UnexpectedValue(string option, out string error)
    {
        error = $"Option {option} does not accept a value.";
        return false;
    }
}
