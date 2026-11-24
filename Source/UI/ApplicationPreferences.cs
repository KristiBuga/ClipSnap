using System;using System.Drawing;using System.Windows.Forms;
partial class ClipSnap {
 void ShowApplicationPreferences(){using(var dialog=new Form{Text="ClipSnap · Параметры",ClientSize=new Size(480,542),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,BackColor=Color.FromArgb(21,24,43),ForeColor=Color.White,Font=new Font("Segoe UI",10),Icon=Icon}){
  var title=new Label{Text="Параметры приложения",Bounds=new Rectangle(24,20,430,36),Font=new Font("Segoe UI",18,FontStyle.Bold)};dialog.Controls.Add(title);
  var minimize=PreferenceSwitch(dialog,"Сворачивать в трей",72,downloadPreferences.MinimizeToTray);var close=PreferenceSwitch(dialog,"Крестик скрывает окно в трей",122,downloadPreferences.CloseToTray);var economy=PreferenceSwitch(dialog,"Статичный фон при просмотре видео",172,downloadPreferences.PauseWallpaperForVideo);var inactive=PreferenceSwitch(dialog,"Пауза видео при потере фокуса",222,downloadPreferences.PauseVideoWhenInactive);
  var trayNoticeSwitch=PreferenceSwitch(dialog,"Уведомление о сворачивании в трей",272,!downloadPreferences.HideTrayNotice);
  var parallel = new PreferencePicker("Одновременных загрузок",
      downloadPreferences.ParallelDownloads > 1 ? 1 : 0, "По одной", "Две сразу")
      { Name = "ParallelPicker", Bounds = new Rectangle(232, 324, 218, 38) };
  bool originalTheme = UsesMinimalTheme;
  var theme = new PreferencePicker("Тема", originalTheme ? 1 : 0, "System Default", "Тёмный минимализм")
      { Name = "ThemePicker", Bounds = new Rectangle(232, 372, 218, 38) };
  theme.SelectionChanged += delegate
  {
      downloadPreferences.DarkMinimalism = theme.SelectedIndex == 1;
      SaveDownloadPreferences();
      ShowStaticBackdrop();
  };
  dialog.Controls.AddRange(new Control[] {
      new Label { Text = "Одновременных загрузок", Bounds = new Rectangle(28, 331, 200, 28) },

      new Label { Text = "Тема", Bounds = new Rectangle(28,380,145,28) },
      theme, parallel
  });
  dialog.Controls.Add(new Label{Text="Настройки применяются к следующим действиям.",Bounds=new Rectangle(28,428,420,26),ForeColor=Color.FromArgb(170,186,217),Font=new Font("Segoe UI",9)});var save=new AccentButton{Text="Сохранить",Primary=true,Bounds=new Rectangle(242,476,208,42)};var back=new AccentButton{Text="Отмена",Light=true,Bounds=new Rectangle(26,476,204,42)};dialog.Controls.AddRange(new Control[]{save,back});back.DialogResult=DialogResult.Cancel;dialog.CancelButton=back;save.Click+=delegate{downloadPreferences.HideTrayNotice=!trayNoticeSwitch.Checked;downloadPreferences.MinimizeToTray=minimize.Checked;downloadPreferences.CloseToTray=close.Checked;downloadPreferences.PauseWallpaperForVideo=economy.Checked;downloadPreferences.PauseVideoWhenInactive=inactive.Checked;downloadPreferences.ParallelDownloads=parallel.SelectedIndex + 1;SaveDownloadPreferences();dialog.DialogResult=DialogResult.OK;};
  var result = dialog.ShowDialog(this);
  if (result == DialogResult.OK)
      ShowStaticBackdrop();
  else if (UsesMinimalTheme != originalTheme)
  {
      downloadPreferences.DarkMinimalism = originalTheme;
      SaveDownloadPreferences();
      ShowStaticBackdrop();
  }
  SyncLiveWallpaper();}}
 SettingsSwitch PreferenceSwitch(Form dialog,string text,int y,bool value){dialog.Controls.Add(new Label{Text=text,Bounds=new Rectangle(28,y+9,350,30)});var toggle=new SettingsSwitch{Checked=value,Bounds=new Rectangle(396,y,56,40),BackColor=dialog.BackColor,AccessibleName=text};toggle.Click+=delegate{toggle.Checked=!toggle.Checked;toggle.Invalidate();};dialog.Controls.Add(toggle);return toggle;}
}
