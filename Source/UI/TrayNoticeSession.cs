using System;using System.Drawing;using System.Threading;using System.Windows.Forms;
// Notifications have their own STA/message loop: the main app cannot starve their animation.
sealed class TrayNoticeSession:IDisposable {
 readonly Thread thread;readonly object gate=new object();TrayNotice notice;bool stopped;
 internal int Frames{get;private set;}internal double EntryFps{get;private set;}internal Exception Failure{get;private set;}internal bool Running{get{return thread.IsAlive;}}
 public TrayNoticeSession(Rectangle area,Image logo,Action disable,Action closed){
  Image ownedLogo=logo!=null?new Bitmap(logo):null;
  thread=new Thread(delegate(){try{using(ownedLogo)using(var card=new TrayNotice(ownedLogo)){lock(gate){if(stopped)return;notice=card;}card.NeverShowAgain+=delegate{disable();};card.FormClosed+=delegate{Frames=card.SubmittedFrames;Application.ExitThread();};card.Present(area);EntryFps=card.LastMotionFps;bool stop;lock(gate)stop=stopped;if(stop&&!card.IsDisposed)card.DismissImmediately();if(!card.IsDisposed)Application.Run(card);}}catch(Exception ex){Failure=ex;}finally{lock(gate)notice=null;closed();}}){IsBackground=true,Name="ClipSnap notification 120 Hz"};
  thread.SetApartmentState(ApartmentState.STA);thread.Start();
 }
 public void Dispose(){TrayNotice card;lock(gate){stopped=true;card=notice;}if(card!=null&&!card.IsDisposed)try{card.BeginInvoke(new Action(delegate{if(!card.IsDisposed)card.DismissImmediately();}));}catch(InvalidOperationException){}if(Thread.CurrentThread!=thread)thread.Join(500);}
}
