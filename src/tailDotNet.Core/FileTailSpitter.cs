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

        var lineCount = 0;
        while (streamReader.ReadLine() != null)
        {
            lineCount++;
        }

        var lineNumberToStartTailingFrom = lineCount - conf.NumberOfLinesToOutputWhenWatchingStarts;

        streamReader.BaseStream.Seek(0, SeekOrigin.Begin);
        streamReader.DiscardBufferedData();

        if (lineNumberToStartTailingFrom <= 0) return;

        for (var index = 0; index < lineNumberToStartTailingFrom; index++)
        {
            if (streamReader.ReadLine() == null) break;
        }
    }
}