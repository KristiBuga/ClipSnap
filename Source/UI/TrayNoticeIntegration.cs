using System;using System.Drawing;using System.IO;using System.Windows.Forms;
partial class ClipSnap {
 TrayNoticeSession trayNotice;Image trayNoticeLogo;
 void ShowTrayNotice(){
  if(!downloadPreferences.Notifications||downloadPreferences.HideTrayNotice||closingApp)return;
  CloseTrayNotice();
  if(trayNoticeLogo==null){string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Logo.png");if(File.Exists(path))try{using(var image=Image.FromFile(path))trayNoticeLogo=new Bitmap(image);}catch(Exception ex){AppendLog(ex.Message);}}
  TrayNoticeSession session=null;
  session=new TrayNoticeSession(Screen.FromControl(this).WorkingArea,trayNoticeLogo,
   delegate{UI(delegate{downloadPreferences.HideTrayNotice=true;SaveDownloadPreferences();});},
   delegate{UI(delegate{if(Object.ReferenceEquals(trayNotice,session))trayNotice=null;if(session!=null&&session.Failure!=null)AppendLog("Уведомление: "+session.Failure.Message);});});
  trayNotice=session;
 }
 void CloseTrayNotice(){var notice=trayNotice;trayNotice=null;if(notice!=null)notice.Dispose();}
 void DisposeTrayNotice(){CloseTrayNotice();if(trayNoticeLogo!=null){trayNoticeLogo.Dispose();trayNoticeLogo=null;}}
}
