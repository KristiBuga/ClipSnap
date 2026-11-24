using System.Windows.Forms;

partial class ClipSnap
{
    void ShowTrayNotice()
    {
        if (completionNotice == null || !downloadPreferences.Notifications ||
            downloadPreferences.HideTrayNotice || closingApp)
            return;

        // A click on this message restores the window, without opening a previous download.
        lastNotifiedRecord = null;
        completionNotice.ShowBalloonTip(5000, "ClipSnap работает в трее",
            "Окно скрыто. Загрузки продолжаются.", ToolTipIcon.Info);
    }
}
