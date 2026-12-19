namespace tailDotNet.Test.tailDotNet.Core.Readers;

[TestClass]
public class TailStreamReaderTest
{
    [TestMethod]
    public void Reads_lines_and_remaining_content_from_file()
    {
        var fileName = Path.Combine(Path.GetTempPath(), $"tailDotNet-{Guid.NewGuid():N}.log");
        File.WriteAllText(fileName, "first\nsecond\n");

        var reader = new TailStreamReader(fileName);
        try
        {
            Assert.IsTrue(reader.BaseStream.CanRead);
            Assert.AreEqual(new FileInfo(fileName).Length, reader.Length);
            Assert.AreEqual("first", reader.ReadLine());
            Assert.AreEqual("second\n", reader.ReadToEnd());
            Assert.IsTrue(reader.Position > 0);
        }
        finally
        {
            reader.Dispose();
            File.Delete(fileName);
        }
    }
}
