using System.Text;
namespace KeyEventLogger;

public sealed record KeyEntry(DateTime Time, string Event, string Key)
{
    public override string ToString() => $"{Time:yyyy-MM-dd HH:mm:ss.fff}   {Event,-8}   {Key}";
}
public sealed class KeyLogSession
{
    private readonly List<KeyEntry> entries = [];
    public bool IsRecording { get; private set; }
    public IReadOnlyList<KeyEntry> Entries => entries.AsReadOnly();
    public void Start() => IsRecording = true;
    public void Stop() => IsRecording = false;
    public void Clear() => entries.Clear();
    public KeyEntry? Record(bool formActive, string eventName, Keys key)
    {
        if (!IsRecording || !formActive) return null;
        if (entries.Count >= 5000) entries.RemoveAt(0);
        var entry = new KeyEntry(DateTime.Now, eventName, key.ToString());
        entries.Add(entry); return entry;
    }
    public void Save(string path) => File.WriteAllLines(path, entries.Select(e => e.ToString()), Encoding.UTF8);
}
