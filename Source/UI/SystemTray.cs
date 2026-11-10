using System;using System.Drawing;using System.Windows.Forms;
partial class ClipSnap {
 bool trayExitRequested;DownloadRecord lastNotifiedRecord;FormWindowState trayRestoreState=FormWindowState.Normal;ContextMenuStrip trayMenu;
 void InitSystemTray(){trayMenu=new TrayActionMenu();trayMenu.Items.Add("Открыть ClipSnap",null,delegate{RestoreFromTray();});
 var pasteItem=trayMenu.Items.Add("Вставить ссылку из буфера",null,delegate{try{RestoreFromTray();if(formatOpen)CloseOutputFormat();if(streamMode)ShowClipMode();links.ReplaceFromClipboard();links.Focus();}catch(Exception ex){ShowError(ex.Message);}});
 trayMenu.Items.Add("Открыть папку загрузок",null,delegate{try{System.IO.Directory.CreateDirectory(folder.Text);System.Diagnostics.Process.Start("explorer.exe",Quote(folder.Text));}catch(Exception ex){ShowError(ex.Message);}});
 trayMenu.Items.Add(new ToolStripSeparator());
 trayMenu.Items.Add("Параметры приложения…",null,delegate{RestoreFromTray();ShowApplicationPreferences();});
 var wallpaperItem=trayMenu.Items.Add("",null,delegate{SetLiveWallpaper(!liveEnabled,true);});
 var notificationsItem=trayMenu.Items.Add("",null,delegate{downloadPreferences.Notifications=!downloadPreferences.Notifications;if(downloadPreferences.Notifications)downloadPreferences.HideTrayNotice=false;SaveDownloadPreferences();});
 trayMenu.Items.Add(new ToolStripSeparator());trayMenu.Items.Add("Выход",null,delegate{trayExitRequested=true;Close();});
 trayMenu.Opening+=delegate{wallpaperItem.Text="Живой фон: "+(liveEnabled?"включён":"выключен");notificationsItem.Text="Уведомления: "+(downloadPreferences.Notifications?"включены":"выключены");try{pasteItem.Enabled=Clipboard.ContainsText();}catch{pasteItem.Enabled=false;}};
 completionNotice=new NotifyIcon{Icon=Icon,Text="ClipSnap",ContextMenuStrip=trayMenu,Visible=true};completionNotice.BalloonTipClicked+=delegate{RestoreFromTray();if(lastNotifiedRecord!=null)OpenSavedRecord(lastNotifiedRecord);};completionNotice.MouseDoubleClick+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left)RestoreFromTray();};Resize+=delegate{if(closingApp||IsDisposed)return;if(WindowState==FormWindowState.Minimized){if(downloadPreferences.MinimizeToTray)Hide();}else trayRestoreState=WindowState;};Disposed+=delegate{DisposeTrayNotice();completionNotice.Visible=false;completionNotice.Dispose();trayMenu.Dispose();};}
 protected override void OnFormClosing(FormClosingEventArgs e){if(!trayExitRequested&&e.CloseReason==CloseReason.UserClosing&&downloadPreferences.CloseToTray){e.Cancel=true;bool wasVisible=Visible;Hide();PauseLiveLayers();PauseCropPlayback();if(wasVisible)NotifyHiddenToTray();return;}base.OnFormClosing(e);}
 void NotifyHiddenToTray(){ShowTrayNotice();}
 void RestoreFromTray(){if(IsDisposed||closingApp)return;CloseTrayNotice();var restore=trayRestoreState;Show();WindowState=restore;Activate();}
}
