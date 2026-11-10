using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;

// A short-lived, non-activating notice. Moving the cached surface does not repaint the app.
sealed class TrayNotice : Form {
 readonly Timer animation=new Timer{Interval=100};
 TrayLayerSurface layer;TrayFrameWait frameWait;bool resourcesReleased;
 internal int SubmittedFrames{get{return layer!=null?layer.Presentations:submittedFrames;}}int submittedFrames;
 internal double LastMotionFps{get;private set;}internal bool HighResolutionClock{get{return frameWait!=null&&frameWait.HighResolution;}}
 readonly Stopwatch clock=new Stopwatch();
 readonly ClipContextMenu options=new ClipContextMenu{Compact=true,DrawIcons=false};
 readonly ToolStripMenuItem neverShow=new ToolStripMenuItem("Больше не показывать");
 readonly Image logo;
 Bitmap surface;Rectangle workArea;Point resting,lastLayerPosition;int phase;long previousTick;double visibleMilliseconds;bool hovered,menuHovered,closeHovered;
 public event EventHandler NeverShowAgain;
 internal bool IsDismissing{get{return phase==2;}}
 internal ContextMenuStrip OptionsMenu{get{return options;}}
 internal Rectangle MenuHitBounds{get{return ScaleRect(new Rectangle(399,16,30,30));}}
 internal Rectangle CloseHitBounds{get{return ScaleRect(new Rectangle(438,16,26,30));}}
 internal Point RestingLocation{get{return resting;}}
 protected override bool ShowWithoutActivation{get{return true;}}
 protected override CreateParams CreateParams{get{var cp=base.CreateParams;cp.ExStyle|=0x08000000|0x80|0x00080000;return cp;}}
 public TrayNotice(Image appLogo){
  logo=appLogo;
  FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;ShowInTaskbar=false;TopMost=true;AutoScaleMode=AutoScaleMode.None;
  BackColor=Color.FromArgb(13,20,41);DoubleBuffered=true;Text="ClipSnap · уведомление";AccessibleName="ClipSnap работает в трее";
  using(var graphics=Graphics.FromHwnd(IntPtr.Zero)){float scale=Math.Max(1,graphics.DpiX/96f);ClientSize=new Size((int)(420*scale),(int)(182*scale));}
  options.Items.Add(neverShow);options.Opened+=delegate{hovered=true;ResetDismissTimer();};options.Closed+=delegate{hovered=ClientRectangle.Contains(PointToClient(MousePosition));ResetDismissTimer();};
  neverShow.Click+=delegate{if(NeverShowAgain!=null)NeverShowAgain(this,EventArgs.Empty);Dismiss();};
  animation.Tick+=delegate{AdvanceAnimation();};
 }
 Rectangle ScaleRect(Rectangle rect){return new Rectangle((int)(rect.X*Width/480f),(int)(rect.Y*Height/208f),(int)(rect.Width*Width/480f),(int)(rect.Height*Height/208f));}
 internal void Present(Rectangle area){
  workArea=area;int margin=16;
  if(Width>area.Width-margin*2){float scale=(area.Width-margin*2)/480f;ClientSize=new Size(Math.Max(240,(int)(480*scale)),Math.Max(104,(int)(208*scale)));}
  resting=new Point(area.Right-Width-margin,Math.Max(area.Top+margin,area.Bottom-Height-margin));
  phase=0;Location=new Point(area.Right+8,resting.Y);
  BuildSurface();RebuildLayer();frameWait=new TrayFrameWait();
  PresentSurface(Left,Top);Show();
  RunMotion(true);
  if(IsDisposed||phase!=0)return;
  phase=1;clock.Restart();previousTick=0;animation.Start();
 }
 void RebuildLayer(){using(var image=new Bitmap(Width,Height,PixelFormat.Format32bppPArgb)){using(var g=Graphics.FromImage(image))PaintCard(g);if(layer==null)layer=new TrayLayerSurface(image);else layer.Upload(image);}}
 // UpdateLayeredWindow moves the HWND without updating WinForms cached Left/Top.
 void PresentSurface(int x,int y){lastLayerPosition=new Point(x,y);layer.Present(Handle,x,y);}
 void RefreshLayer(){if(layer==null||IsDisposed)return;RebuildLayer();PresentSurface(lastLayerPosition.X,lastLayerPosition.Y);}
 void RunMotion(bool entering){
  int expected=entering?0:2,from=entering?workArea.Right+8:lastLayerPosition.X,to=entering?resting.X:workArea.Right+8;
  double duration=entering?280:260,period=1000.0/120;int before=layer.Presentations;
  var motion=Stopwatch.StartNew();
  while(!IsDisposed&&phase==expected){
   double elapsed=motion.Elapsed.TotalMilliseconds,t=Math.Min(1,elapsed/duration);
   double eased=entering?1-Math.Pow(1-t,3):t*t*(3-2*t);
   PresentSurface((int)Math.Round(from+(to-from)*eased),resting.Y);
   if(t>=1)break;
   Application.DoEvents();if(IsDisposed||phase!=expected)return;
   double next=(Math.Floor(motion.Elapsed.TotalMilliseconds/period)+1)*period;
   frameWait.Wait(Math.Min(duration,next)-motion.Elapsed.TotalMilliseconds);
  }
  if(!IsDisposed)LastMotionFps=Math.Max(0,layer.Presentations-before-1)/Math.Max(.001,motion.Elapsed.TotalSeconds);
 }
 internal void Dismiss(){
  if(IsDisposed||phase==2)return;options.Close();phase=2;animation.Stop();
  RunMotion(false);if(!IsDisposed)Close();
 }
 internal void DismissImmediately(){if(!IsDisposed){animation.Stop();Close();}}
 void ResetDismissTimer(){visibleMilliseconds=0;previousTick=clock.ElapsedMilliseconds;}
 void AdvanceAnimation(){if(IsDisposed||phase!=1)return;long now=clock.ElapsedMilliseconds;long elapsed=Math.Max(0,now-previousTick);previousTick=now;if(hovered||options.Visible)return;visibleMilliseconds+=elapsed;if(visibleMilliseconds>=6500)Dismiss();}
 protected override void WndProc(ref Message message){if(message.Msg==0x21){message.Result=new IntPtr(3);return;}base.WndProc(ref message);}
 protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hovered=true;ResetDismissTimer();Cursor=Cursors.Hand;}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hovered=options.Visible;ResetDismissTimer();menuHovered=closeHovered=false;RefreshLayer();}
 protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);if(!hovered){hovered=true;ResetDismissTimer();}bool menu=MenuHitBounds.Contains(e.Location),close=CloseHitBounds.Contains(e.Location);if(menu!=menuHovered||close!=closeHovered){menuHovered=menu;closeHovered=close;RefreshLayer();}}
 protected override void OnMouseClick(MouseEventArgs e){base.OnMouseClick(e);if(e.Button!=MouseButtons.Left||phase==2)return;if(MenuHitBounds.Contains(e.Location)){options.Show(this,new Point(MenuHitBounds.Right-options.PreferredSize.Width,MenuHitBounds.Bottom+4));return;}Dismiss();}
 static GraphicsPath Shape(RectangleF r,float radius){float d=radius*2;var p=new GraphicsPath();p.AddArc(r.X,r.Y,d,d,180,90);p.AddArc(r.Right-d,r.Y,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.X,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;}
 static void TextLine(Graphics g,string text,RectangleF rect,float size,bool bold,Color color){using(var font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))using(var brush=new SolidBrush(color))using(var format=new StringFormat{Trimming=StringTrimming.EllipsisWord,LineAlignment=StringAlignment.Center})g.DrawString(text,font,brush,rect,format);}
 void BuildSurface(){
  if(surface!=null)surface.Dispose();surface=new Bitmap(Width,Height,PixelFormat.Format32bppPArgb);
  using(var g=Graphics.FromImage(surface)){g.ScaleTransform(Width/480f,Height/208f);g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
   var body=new RectangleF(1.5f,1.5f,477,205);using(var path=Shape(body,18)){
    using(var fill=new LinearGradientBrush(body,Color.FromArgb(32,27,74),Color.FromArgb(10,29,47),24f))g.FillPath(fill,path);
    var save=g.Save();g.SetClip(path);
    using(var glow=new LinearGradientBrush(new Rectangle(0,0,480,62),Color.FromArgb(70,131,106,255),Color.FromArgb(0,79,142,221),90f))g.FillRectangle(glow,0,0,480,62);
    using(var glow=new LinearGradientBrush(new Rectangle(0,139,480,69),Color.FromArgb(0,95,51,190),Color.FromArgb(44,98,49,194),90f))g.FillRectangle(glow,0,139,480,69);
    g.Restore(save);
    using(var edge=new LinearGradientBrush(body,Color.FromArgb(186,149,255),Color.FromArgb(51,215,234),0f))using(var pen=new Pen(edge,1.5f))g.DrawPath(pen,path);
   }
   if(logo!=null)g.DrawImage(logo,new Rectangle(21,18,32,32));else{using(var b=new SolidBrush(Color.FromArgb(151,94,255)))g.FillEllipse(b,22,19,30,30);}
   TextLine(g,"ClipSnap",new RectangleF(64,19,250,30),18,true,Color.FromArgb(238,240,255));
   using(var glowPath=new GraphicsPath()){glowPath.AddEllipse(13,66,44,44);using(var glow=new PathGradientBrush(glowPath)){glow.CenterColor=Color.FromArgb(108,153,80,255);glow.SurroundColors=new[]{Color.FromArgb(0,153,80,255)};g.FillPath(glow,glowPath);}}if(logo!=null){var interpolation=g.InterpolationMode;g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(logo,new Rectangle(23,76,24,24));g.InterpolationMode=interpolation;}else using(var mark=new SolidBrush(Color.FromArgb(173,104,255)))g.FillEllipse(mark,25,78,20,20);
   TextLine(g,"ClipSnap работает в трее",new RectangleF(60,69,400,38),20,true,Color.FromArgb(244,245,255));
   TextLine(g,"Окно скрыто, загрузки продолжаются.",new RectangleF(22,113,436,29),14,false,Color.FromArgb(222,227,244));
   TextLine(g,"Открыть приложение можно через значок возле часов.",new RectangleF(22,144,433,45),13,false,Color.FromArgb(184,200,227));
  }
  
 }
 protected override void OnPaint(PaintEventArgs e){PaintCard(e.Graphics);}
 void PaintCard(Graphics graphics){if(surface==null)BuildSurface();graphics.DrawImageUnscaled(surface,0,0);var save=graphics.Save();graphics.ScaleTransform(Width/480f,Height/208f);graphics.SmoothingMode=SmoothingMode.AntiAlias;
  if(menuHovered||options.Visible)using(var b=new SolidBrush(Color.FromArgb(52,166,151,241)))graphics.FillEllipse(b,399,16,30,30);
  if(closeHovered)using(var b=new SolidBrush(Color.FromArgb(52,166,151,241)))graphics.FillEllipse(b,436,16,30,30);
  using(var b=new SolidBrush(Color.FromArgb(214,221,242)))for(int i=0;i<3;i++)graphics.FillEllipse(b,406+i*6,29,3,3);
  using(var p=new Pen(Color.FromArgb(196,210,235),1.7f)){p.StartCap=p.EndCap=LineCap.Round;graphics.DrawLine(p,445,26,455,36);graphics.DrawLine(p,455,26,445,36);}
  graphics.Restore(save);
 }
 protected override void Dispose(bool disposing){if(disposing&&!resourcesReleased){resourcesReleased=true;animation.Stop();animation.Dispose();clock.Stop();options.Dispose();if(frameWait!=null){frameWait.Dispose();frameWait=null;}if(layer!=null){submittedFrames=layer.Presentations;layer.Dispose();layer=null;}if(surface!=null){surface.Dispose();surface=null;}}base.Dispose(disposing);}
}
