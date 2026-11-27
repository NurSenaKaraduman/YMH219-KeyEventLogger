using KeyEventLogger;
using System.Windows.Forms;
static void Check(bool condition, string name) { if (!condition) throw new Exception(name); Console.WriteLine("PASS " + name); }
var session = new KeyLogSession();
Check(session.Record(true,"KeyDown",Keys.A) == null, "Baslangicta kayit kapali");
session.Start(); Check(session.Record(false,"KeyDown",Keys.A) == null, "Odak disinda kayit yok");
Check(session.Record(true,"KeyDown",Keys.A) != null, "Odakta tus adi ve zaman kaydi");
session.Stop(); Check(session.Record(true,"KeyDown",Keys.B) == null && session.Entries.Count == 1, "Durdur sonrasi kayit yok");
string file = Path.Combine(Path.GetTempPath(), "ymh219-test-" + Guid.NewGuid() + ".txt");
try { session.Save(file); Check(File.ReadAllText(file).Contains("KeyDown"), "TXT disa aktarma"); } finally { File.Delete(file); }
session.Clear(); Check(session.Entries.Count == 0, "Temizleme");
