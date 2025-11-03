namespace Mma.Client.Infrastructures.Utility;

public interface IFileStore
{
    bool Exists(string path);

    string ReadAllText(string path);

    void WriteAllText(string path, string contents);
}

public sealed class FileStore : IFileStore
{
    public bool Exists(string path) => File.Exists(path);

    public string ReadAllText(string path) => File.ReadAllText(path);

    public void WriteAllText(string path, string contents) => File.WriteAllText(path, contents);
}
