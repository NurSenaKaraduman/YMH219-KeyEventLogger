namespace KeyEventLogger;
public sealed class MainForm : AppForm
{
    internal readonly KeyLogSession Session = new();
    private readonly ListBox logs = new() { Font = new Font("Consolas", 10), HorizontalScrollbar = true };
    private readonly TextBox testInput;
    private readonly Label indicator;
    private readonly Button start, stop;
    public MainForm() : base("Key Event Logger", "Eğitsel klavye olayları • Yalnızca bu pencere odaktayken kayıt yapılır.")
    {
        start = ButtonAt("Başlat", 25, 122, 145, StartRecording);
        stop = ButtonAt("Durdur", 181, 122, 145, StopRecording); stop.Enabled = false;
        ButtonAt("Temizle", 337, 122, 145, () => { Session.Clear(); logs.Items.Clear(); Report("Kayıtlar temizlendi."); });
        ButtonAt("TXT Kaydet", 493, 122, 160, SaveLogs);
        indicator = LabelAt("● KAYIT KAPALI", 690, 130, 280);
        LabelAt("Deneme alanı — buraya kişisel bilgi veya parola yazma:", 25, 182);
        testInput = TextAt(25, 215, 950);
        logs.SetBounds(25, 267, 950, 325); Controls.Add(logs);
        LabelAt("Kayıt kendiliğinden başlamaz. Ağ üzerinden veri gönderilmez. F12: ekran görüntüsü.", 25, 607);
        KeyDown += (_, e) => AddEvent("KeyDown", e.KeyData);
        KeyUp += (_, e) => AddEvent("KeyUp", e.KeyData);
        Activated += (_, _) => UpdateIndicator();
        Deactivate += (_, _) => { if (Session.IsRecording) indicator.Text = "● ODAK DIŞI • KAYIT YOK"; };
        Report("Başlat'a basıp deneme alanına yazabilirsin.");
    }
    internal void StartRecording() { Session.Start(); start.Enabled = false; stop.Enabled = true; UpdateIndicator(); testInput.Focus(); Report("Kayıt açık • Yalnızca bu formun klavye olayları listelenir."); }
    internal void StopRecording() { Session.Stop(); start.Enabled = true; stop.Enabled = false; UpdateIndicator(); Report("Kayıt durduruldu."); }
    private void UpdateIndicator() { indicator.Text = Session.IsRecording ? "● KAYIT AÇIK" : "● KAYIT KAPALI"; indicator.ForeColor = Session.IsRecording ? Pink : Navy; }
    private void AddEvent(string name, Keys key)
    {
        var entry = Session.Record(Form.ActiveForm == this && ContainsFocus, name, key);
        if (entry == null) return;
        if (logs.Items.Count >= 5000) logs.Items.RemoveAt(0);
        logs.Items.Add(entry); logs.TopIndex = logs.Items.Count - 1;
    }
    private void SaveLogs()
    {
        using var dialog = new SaveFileDialog { Filter = "Metin dosyası|*.txt", FileName = "tus-kayitlari.txt" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        try { Session.Save(dialog.FileName); Report($"{Session.Entries.Count} olay kaydedildi."); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Report("Dosya kaydedilemedi: " + ex.Message, true); }
    }
}
