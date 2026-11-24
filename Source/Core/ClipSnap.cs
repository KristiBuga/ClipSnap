using System;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

class AccentButton : Button {
 public bool MinimalStyle,Primary,ActionAccent,Choice,Light,Navigation,GlassSurface;public string PlatformIcon;public float ThemeBlend;bool hover,pressed;
 public AccentButton(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);Cursor=Cursors.Hand;}
 protected override void OnMouseEnter(EventArgs e){hover=true;Invalidate();base.OnMouseEnter(e);}protected override void OnMouseLeave(EventArgs e){hover=false;pressed=false;Invalidate();base.OnMouseLeave(e);}protected override void OnMouseDown(MouseEventArgs e){if(e.Button==MouseButtons.Left){pressed=true;Invalidate();}base.OnMouseDown(e);}protected override void OnMouseUp(MouseEventArgs e){pressed=false;Invalidate();base.OnMouseUp(e);}protected override void OnEnabledChanged(EventArgs e){hover=pressed=false;Invalidate();base.OnEnabledChanged(e);}protected override void OnKeyDown(KeyEventArgs e){if(e.KeyCode==Keys.Space||e.KeyCode==Keys.Enter){pressed=true;Invalidate();}base.OnKeyDown(e);}protected override void OnKeyUp(KeyEventArgs e){pressed=false;Invalidate();base.OnKeyUp(e);}protected override void OnLostFocus(EventArgs e){pressed=false;Invalidate();base.OnLostFocus(e);}
 protected override void OnPaintBackground(PaintEventArgs e){BackdropPaint.Behind(this,e.Graphics);}
 protected override void OnPaint(PaintEventArgs e){BackdropPaint.Behind(this,e.Graphics);e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;Color purple=Color.FromArgb(124,77,244),cyan=Color.FromArgb(16,139,153);Color accent=MinimalStyle?MinimalTheme.Accent:ThemeColors.Mix(purple,cyan,ThemeBlend);Color fill=!Enabled?Color.FromArgb(30,30,42):Primary||ActionAccent?accent:Light?Color.FromArgb(24,22,35):Color.FromArgb(34,30,48);if(Enabled&&hover)fill=ThemeColors.Mix(fill,Color.White,Light?.10f:.13f);if(Enabled&&pressed)fill=ThemeColors.Mix(fill,Color.Black,.24f);bool glass=!Enabled||GlassSurface||(!Primary&&!ActionAccent);if(glass)fill=Color.FromArgb(!Enabled?26:pressed?66:hover?56:32,pressed?Color.FromArgb(20,16,45):Color.FromArgb(152,174,235));if(MinimalStyle)fill=Enabled?(Primary||ActionAccent?accent:pressed?Color.FromArgb(36,31,47):hover?Color.FromArgb(48,43,59):Color.FromArgb(35,32,44)):Color.FromArgb(28,26,33);int inset=ActionAccent?5:2;var rect=new Rectangle(inset,inset,Width-inset*2-1,Height-inset*2-1);if(rect.Width<=0||rect.Height<=0)return;using(var path=DayTwoVisuals.Round(rect,Choice?rect.Height:14)){if(ActionAccent&&Enabled){for(int i=3;i>0;i--)using(var halo=new Pen(Color.FromArgb(12,accent),i*2+2))e.Graphics.DrawPath(halo,path);}Color end=Primary||ActionAccent?ThemeColors.Mix(Color.FromArgb(91,49,185),Color.FromArgb(175,34,82),ThemeBlend):fill;if(MinimalStyle)end=Enabled&&(Primary||ActionAccent)?Color.FromArgb(112,39,177):fill;if(!Enabled)end=fill;using(var brush=new System.Drawing.Drawing2D.LinearGradientBrush(rect,fill,end,0f))e.Graphics.FillPath(brush,path);using(var pen=new Pen(MinimalStyle?Color.FromArgb(hover?99:62,hover?84:55,hover?120:76):glass?Color.FromArgb(!Enabled?42:hover?150:90,195,200,240):!Enabled?Color.FromArgb(48,44,60):Primary?Color.FromArgb(155,190,163,255):hover?Color.FromArgb(118,143,120,182):Color.FromArgb(61,53,82)))e.Graphics.DrawPath(pen,path);}
 Color text=Enabled?Color.FromArgb(247,244,255):Color.FromArgb(116,111,134);var flags=TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix;int shift=pressed&&Enabled?1:0;var textBounds=new Rectangle(0,shift,Width,Height-shift);if(!String.IsNullOrEmpty(PlatformIcon)){int icon=18;int measured=TextRenderer.MeasureText(e.Graphics,Text,Font,Size.Empty,TextFormatFlags.NoPadding).Width;int left=(Width-measured-icon-8)/2;var bounds=new Rectangle(left,(Height-icon)/2+shift,icon,icon);if(PlatformIcon=="Twitch")ClipHeading.DrawTwitchMark(e.Graphics,bounds);else if(PlatformIcon=="TikTok")ClipHeading.DrawTikTokMark(e.Graphics,bounds);textBounds=new Rectangle(left+icon+8,shift,measured+2,Height-shift);}TextRenderer.DrawText(e.Graphics,Text,Font,textBounds,text,flags);if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(e.Graphics,new Rectangle(9,7,Width-18,Height-14),text,Color.Transparent);
 }
}
class AccentProgress : ProgressBar {
 public float ThemeBlend;int offset;bool requested;Form owner;UiFramePulse pulse;readonly Stopwatch motionClock=new Stopwatch();
 public AccentProgress(){SetStyle(ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer,true);pulse=new UiFramePulse(this,delegate{offset=(int)(motionClock.Elapsed.TotalSeconds*120)%Math.Max(1,Width);Invalidate();},120);}
 public void SetAnimating(bool active){requested=active;SyncAnimation();}
 void SyncAnimation(){bool active=requested&&Visible&&IsHandleCreated&&!IsDisposed&&(owner==null||owner.WindowState!=FormWindowState.Minimized);if(pulse==null)return;if(active&&!pulse.Enabled){motionClock.Restart();pulse.Start();}else if(!active&&pulse.Enabled){pulse.Stop();motionClock.Stop();}}
 void OwnerResized(object sender,EventArgs e){SyncAnimation();}
 protected override void OnParentChanged(EventArgs e){if(owner!=null)owner.Resize-=OwnerResized;base.OnParentChanged(e);owner=FindForm();if(owner!=null)owner.Resize+=OwnerResized;SyncAnimation();}
 protected override void OnVisibleChanged(EventArgs e){base.OnVisibleChanged(e);SyncAnimation();}
 protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);SyncAnimation();}
 protected override void OnHandleDestroyed(EventArgs e){pulse.Stop();base.OnHandleDestroyed(e);}
 protected override void OnPaint(PaintEventArgs e){e.Graphics.Clear(ThemeColors.Mix(Color.FromArgb(38,32,51),Color.FromArgb(28,39,42),ThemeBlend));int width=Style==ProgressBarStyle.Marquee?100:(int)(Width*(double)Value/Math.Max(1,Maximum));using(var b=new SolidBrush(ThemeColors.Mix(Color.FromArgb(146,108,255),Color.FromArgb(37,244,238),ThemeBlend)))e.Graphics.FillRectangle(b,Style==ProgressBarStyle.Marquee?offset:0,0,width,Height);}
 protected override void Dispose(bool disposing){if(disposing){if(owner!=null)owner.Resize-=OwnerResized;pulse.Dispose();}base.Dispose(disposing);}
}
partial class ClipSnap : Form {
 static void DrawCard(Graphics g,Rectangle r){using(var p=new System.Drawing.Drawing2D.GraphicsPath()){int d=22;p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);p.CloseFigure();using(var b=new System.Drawing.Drawing2D.LinearGradientBrush(r,Color.FromArgb(29,22,44),Color.FromArgb(17,15,30),90f))g.FillPath(b,p);using(var pen=new Pen(Color.FromArgb(68,46,96)))g.DrawPath(pen,p);}}
 int previewVersion=0; bool previewReady=false; Dictionary<string,string> previewHeaders=new Dictionary<string,string>();
 int platform=0; string[] platformDrafts={"",""}; AccentButton twitchToggle,tiktokToggle; Label platformHero;
 PictureBox thumbnail=new ClipPreview(); Label clipTitle,creator,platformSubtitle;
 LinkInput links=new LinkInput(); TextBox folder=new GlassTextBox(), log=new TextBox();
 int selectedQuality=0; AccentButton[] qualityButtons=new AccentButton[4]; ListView list=new ClipListView(); ProgressBar progress=new AccentProgress();
 Button start, cancel, update; Label status=new BackdropLabel();
 Queue<ListViewItem> queue=new Queue<ListViewItem>(); Process active;
 bool updating=false; string engine=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"yt-dlp.exe");
 string config=Path.Combine(ApplicationDataDirectory,"folder.txt");
 [STAThread] static void Main(string[] args) {
  if(args.Length>0 && args[0]=="--self-test") { SelfTest(); return; }
  Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);using(var instance=new SingleInstanceGate(AppDomain.CurrentDomain.BaseDirectory)){if(!instance.IsPrimary){MessageBox.Show("ClipSnap уже запущен.","ClipSnap",MessageBoxButtons.OK,MessageBoxIcon.Error);return;}System.Net.ServicePointManager.SecurityProtocol|=System.Net.SecurityProtocolType.Tls12;var form=new ClipSnap();
  if(args.Length>0 && (args[0]=="--ui-test"||args[0]=="--preview")){var timer=new System.Windows.Forms.Timer();timer.Interval=1000;timer.Tick+=delegate{timer.Stop();if(args[0]=="--preview"&&args.Length>1)using(var bitmap=new Bitmap(form.Width,form.Height)){form.DrawToBitmap(bitmap,new Rectangle(Point.Empty,bitmap.Size));bitmap.Save(args[1]);}form.Close();};timer.Start();}
  Application.Run(form);}
 }
 public static bool Valid(string value) {
  Uri u; if(!Uri.TryCreate(value,UriKind.Absolute,out u)||u.Scheme!="https"||!String.IsNullOrEmpty(u.UserInfo)||!u.IsDefaultPort) return false;
  string h=u.DnsSafeHost.ToLowerInvariant();
  if(h=="clips.twitch.tv") return Regex.IsMatch(u.AbsolutePath,@"^/[A-Za-z0-9_-]+/?$");
  if(h=="twitch.tv"||h=="www.twitch.tv"||h=="m.twitch.tv") return Regex.IsMatch(u.AbsolutePath,@"^/[A-Za-z0-9_]+/clip/[A-Za-z0-9_-]+/?$");
  if(h=="vm.tiktok.com"||h=="vt.tiktok.com") return Regex.IsMatch(u.AbsolutePath,@"^/[A-Za-z0-9]+/?$");
  if(h=="tiktok.com"||h=="www.tiktok.com"||h=="m.tiktok.com") return Regex.IsMatch(u.AbsolutePath,@"^/(@[^/]+/video/[0-9]+|t/[A-Za-z0-9]+)/?$");
  return false;
 }
 static string Quote(string s) {
  var b=new StringBuilder();b.Append('"');int slashes=0;
  foreach(char c in s){if(c=='\\'){slashes++;continue;}if(c=='"'){b.Append('\\',slashes*2+1);b.Append(c);}else{b.Append('\\',slashes);b.Append(c);}slashes=0;}
  b.Append('\\',slashes*2);b.Append('"');return b.ToString();
 }
 static void SelfTest() {
  string[] yes={"https://clips.twitch.tv/Example-Slug","https://www.twitch.tv/test/clip/Example","https://www.tiktok.com/@test/video/12345","https://vm.tiktok.com/ZM123/"};
  string[] no={"http://clips.twitch.tv/abc","https://tiktok.com.evil.org/@x/video/1","file:///C:/test","https://www.twitch.tv/test","https://user@clips.twitch.tv/abc","https://clips.twitch.tv:444/abc","https://www.tiktok.com/@x"};
  foreach(string s in yes) if(!Valid(s)) Environment.Exit(1);
  foreach(string s in no) if(Valid(s)) Environment.Exit(2);
  Environment.Exit(0);
 }
 Label LabelAt(string text,int x,int y,int w,int size) { var l=new BackdropLabel{BackColor=Color.Transparent,Text=text,Location=new Point(x,y),Size=new Size(w,32),ForeColor=Color.FromArgb(222,229,241),Font=new Font("Segoe UI",size,FontStyle.Regular)}; Controls.Add(l); return l; }
 Button ButtonAt(string text,int x,int y,int w,EventHandler action) { var b=new AccentButton{Text=text,Location=new Point(x,y),Size=new Size(w,36),FlatStyle=FlatStyle.Flat,ForeColor=Color.White}; b.FlatAppearance.BorderSize=0;b.Click+=action;Controls.Add(b);return b; }
 public ClipSnap() {
  Text="ClipSnap — Twitch + TikTok";ClientSize=new Size(980,870);FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;
  BackColor=Color.FromArgb(14,11,25);ForeColor=Color.White;Font=new Font("Segoe UI",11);DoubleBuffered=true;Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  BackgroundImage=BuildBackdrop();
  var logo=new BrandLabel{Text="ClipSnap",BackColor=Color.Transparent,Location=new Point(34,22),Size=new Size(380,32),ForeColor=Color.FromArgb(222,229,241),Font=new Font("Segoe UI",19,FontStyle.Bold)};Controls.Add(logo);
  twitchToggle=(AccentButton)ButtonAt("Twitch",468,23,134,delegate{SwitchPlatform(0);});
  tiktokToggle=(AccentButton)ButtonAt("TikTok",602,23,134,delegate{SwitchPlatform(1);});twitchToggle.Primary=true;
  formatButton=ButtonAt("Формат видео",776,23,170,delegate{ToggleOutputFormat();});
  platformHero=new ClipHeading{Text="Twitch",Bounds=new Rectangle(30,96,920,64),Font=new Font("Segoe UI",34,FontStyle.Bold)};Controls.Add(platformHero);
  platformSubtitle=LabelAt("Любимые моменты со стримов — в твоей коллекции",100,170,780,12);var sub=platformSubtitle;sub.TextAlign=ContentAlignment.MiddleCenter;sub.ForeColor=Color.FromArgb(189,179,210);
  links.SetBounds(48,237,670,60);links.Multiline=false;links.AutoSize=true;links.ScrollBars=ScrollBars.None;links.BackColor=Color.FromArgb(23,18,38);links.ForeColor=Color.White;links.BorderStyle=BorderStyle.None;links.AccessibleName="Ссылки на клипы";Controls.Add(links);
  ButtonAt("Вставить ссылку",742,245,185,42,delegate{try{links.ReplaceFromClipboard();}catch(Exception e){ShowError(e.Message);}});
  thumbnail.SetBounds(48,344,338,193);thumbnail.BackColor=Color.FromArgb(24,17,42);thumbnail.SizeMode=PictureBoxSizeMode.Zoom;thumbnail.Image=BuildPlaceholder();Controls.Add(thumbnail);
  clipTitle=LabelAt("Твой следующий клип",410,344,505,17);clipTitle.Height=62;clipTitle.Font=new Font("Segoe UI",17,FontStyle.Bold);clipTitle.AutoEllipsis=true;
  creator=new CreatorLine{Text="TWITCH",Bounds=new Rectangle(412,410,495,24)};Controls.Add(creator);creator.ForeColor=Color.FromArgb(178,131,244);creator.AutoEllipsis=true;
  string[] names={"Лучшее","1080p","720p","480p"};for(int i=0;i<4;i++){int index=i;qualityButtons[i]=(AccentButton)ButtonAt(names[i],410+i*128,450,116,delegate{SelectQuality(index);if(formatPanel!=null)SaveOutputFormat();});}SelectQuality(0);
  start=ButtonAt("↓   Скачать клип",410,499,298,StartDownloads);start.Height=47;((AccentButton)start).Primary=true;start.Font=new Font("Segoe UI",12,FontStyle.Bold);
  cancel=ButtonAt("Отменить все",722,499,188,delegate{CancelAllDownloads();});cancel.Height=47;cancel.Enabled=false;
  folder.SetBounds(48,588,570,28);folder.ReadOnly=true;folder.BorderStyle=BorderStyle.None;folder.BackColor=Color.FromArgb(23,18,38);folder.ForeColor=Color.FromArgb(202,191,223);
  folder.Text=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Downloads");try{if(File.Exists(config))folder.Text=File.ReadAllText(config);}catch{}Controls.Add(folder);
  ButtonAt("Выбрать…",646,577,130,delegate{using(var d=new FolderBrowserDialog()){d.SelectedPath=folder.Text;if(d.ShowDialog()==DialogResult.OK){folder.Text=d.SelectedPath;SaveFolder();}}});
  ButtonAt("Открыть",790,577,136,delegate{try{Directory.CreateDirectory(folder.Text);Process.Start("explorer.exe",Quote(folder.Text));}catch(Exception e){ShowError(e.Message);}});
  list.SetBounds(48,639,878,90);list.View=View.Details;list.FullRowSelect=true;list.Columns.Add("КЛИП",655);list.Columns.Add("СОСТОЯНИЕ",223);list.BorderStyle=BorderStyle.None;list.BackColor=Color.FromArgb(23,18,38);list.ForeColor=Color.FromArgb(226,215,244);list.OwnerDraw=true;list.ShowItemToolTips=true;
  list.DrawColumnHeader+=delegate(object s,DrawListViewColumnHeaderEventArgs e){((ClipListView)s).PaintHeaderSurface(e.Graphics,e.Bounds);using(var font=new Font("Segoe UI",9))TextRenderer.DrawText(e.Graphics,e.Header.Text,font,Rectangle.Inflate(e.Bounds,-4,0),ThemeHeaderText,TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);};list.DrawItem+=delegate(object s,DrawListViewItemEventArgs e){e.DrawDefault=false;};list.DrawSubItem+=DrawClipCell;
  list.DoubleClick+=delegate{if(list.SelectedItems.Count==0)return;string path=list.SelectedItems[0].Tag as string;if(!String.IsNullOrEmpty(path)&&File.Exists(path)){try{Process.Start("explorer.exe","/select,"+Quote(path));}catch(Exception ex){ShowError(ex.Message);}}};Controls.Add(list);
  progress.SetBounds(48,740,878,6);Controls.Add(progress);status.SetBounds(48,752,878,23);status.BackColor=Color.Transparent;status.ForeColor=Color.FromArgb(189,171,213);status.Text="Готово к скачиванию";Controls.Add(status);
  log.SetBounds(48,781,690,59);log.Multiline=true;log.ReadOnly=true;log.ScrollBars=ScrollBars.None;log.BackColor=Color.FromArgb(19,14,32);log.ForeColor=Color.FromArgb(148,132,171);log.BorderStyle=BorderStyle.None;log.Font=new Font("Consolas",8);Controls.Add(log);
  update=ButtonAt("Обновить модуль",758,788,168,UpdateEngine);
  InitHistory();InitInstantPreview();InitStreamSegments();InitBackgroundDownloads();InitStaticBackdrop();InitOutputFormat();InitPlatformTheme();InitDayTwoUi();InitModernHome();InitBrandComposition(logo);InitLiveWallpaper();ShowStaticBackdrop();
  FormClosing+=delegate{ClosingHistory();StopDownloadsForClose();if(active!=null){try{active.Kill();}catch{}}};
 }
 Button ButtonAt(string text,int x,int y,int w,int h,EventHandler action){var b=ButtonAt(text,x,y,w,action);b.Height=h;return b;}
 static Bitmap BuildPlaceholder(bool tiktok=false){var bitmap=new Bitmap(338,210);using(var g=Graphics.FromImage(bitmap)){g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;using(var fill=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,0,338,210),tiktok?Color.FromArgb(20,53,59):Color.FromArgb(44,31,68),Color.FromArgb(18,19,32),40f))g.FillRectangle(fill,0,0,338,210);Color accent=tiktok?Color.FromArgb(64,206,207):Color.FromArgb(171,133,243);using(var circle=new Pen(Color.FromArgb(120,accent),2)){g.DrawEllipse(circle,139,42,60,60);g.DrawLines(circle,new[]{new Point(162,58),new Point(162,86),new Point(182,72),new Point(162,58)});}using(var font=new Font("Segoe UI",11,FontStyle.Bold))TextRenderer.DrawText(g,"Здесь появится твой клип",font,new Rectangle(12,119,314,28),Color.FromArgb(222,218,237),TextFormatFlags.HorizontalCenter);using(var font=new Font("Segoe UI",9))TextRenderer.DrawText(g,"Вставь ссылку — подготовим превью",font,new Rectangle(12,150,314,28),Color.FromArgb(162,157,182),TextFormatFlags.HorizontalCenter);}return bitmap;}
 static Bitmap BuildBackdrop(){return DayTwoVisuals.Backdrop(false,false);}

 void SwitchPlatform(int index){if(streamMode)ShowClipMode();CloseOutputFormat();if(index==platform||updating)return;platformDrafts[platform]=PlatformDraft(links.Text,platform);changingLinks=true;try{SetPlatformUi(index);links.Text=platformDrafts[index];ResetPreview();clipTitle.Text="Твой следующий клип";}finally{changingLinks=false;}ScheduleInspection();}
 void SaveFolder(){try{Directory.CreateDirectory(Path.GetDirectoryName(config));File.WriteAllText(config,folder.Text);}catch{}}
 void ShowError(string s){MessageBox.Show(this,s,"ClipSnap",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
 void SelectQuality(int index){selectedQuality=index;for(int i=0;i<qualityButtons.Length;i++){qualityButtons[i].Primary=i==index;qualityButtons[i].AccessibleDescription=i==index?"Выбрано":"Не выбрано";qualityButtons[i].Invalidate();}UpdateDownloadButton();}
 void UI(Action action){if(!IsDisposed&&IsHandleCreated){try{BeginInvoke(action);}catch(InvalidOperationException){}}}
}
