namespace tailDotNet.Core;

public class FileTailSpitter
{
    public string GetLastLinesFromFile(FileWatchConfiguration conf)
    {
        using var streamReader = new StreamReader(new FileStream(conf.FileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
        SetStreamPosition(conf, streamReader);
        return streamReader.ReadToEnd();
    }

    private static void SetStreamPosition(FileWatchConfiguration conf, StreamReader streamReader)
    {
        if (conf.NumberOfLinesToOutputWhenWatchingStarts < 1) return;

        var lineNumberToStartTailingFrom = File.ReadLines(conf.FileName).Count() -
                                           conf.NumberOfLinesToOutputWhenWatchingStarts;

        if (lineNumberToStartTailingFrom <= 0) return;

        var index = 1;

        while (streamReader.ReadLine() != null)
        {
            if (lineNumberToStartTailingFrom == index) break;

            index++;
        }
    }
}