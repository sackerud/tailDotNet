namespace tailDotNet.Core.Readers;

public interface IStreamReader
{
    string ReadLine();
    string ReadToEnd();
    long Length { get; }
    long Position { get; }
    Stream BaseStream { get; }
    void Dispose();
}