using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

class ClipPreview : PictureBox {
 public Color Accent=Color.FromArgb(151,104,236);
 public bool IsPlaceholder=true;
 readonly UiFramePulse timer;readonly System.Diagnostics.Stopwatch animationClock=new System.Diagnostics.Stopwatch();bool loading;string stage="Получаем данные клипа";Form owner;bool foreground=true;
 public bool Loading{get{return loading;}set{if(loading==value)return;loading=value;animationClock.Reset();Sync();Invalidate();}}
 public string Stage{get{return stage;}set{stage=value;Invalidate();}}
 public ClipPreview(){SetStyle(ControlStyles.OptimizedDoubleBuffer|ControlStyles.AllPaintingInWmPaint,true);timer=new UiFramePulse(this,delegate{Invalidate(new Rectangle(20,Math.Max(0,Height-28),Math.Max(1,Width-40),14));},120);}
 void Sync(){if(timer==null)return;bool active=loading&&Visible&&IsHandleCreated&&foreground&&(owner==null||owner.WindowState!=FormWindowState.Minimized);if(active){animationClock.Start();timer.Start();}else{timer.Stop();animationClock.Stop();}}
 void ResizeOwner(object sender,EventArgs e){Sync();}void ActivateOwner(object sender,EventArgs e){foreground=true;Sync();}void DeactivateOwner(object sender,EventArgs e){foreground=false;Sync();}
 protected override void OnParentChanged(EventArgs e){Detach();base.OnParentChanged(e);owner=FindForm();if(owner!=null){owner.Resize+=ResizeOwner;owner.Activated+=ActivateOwner;owner.Deactivate+=DeactivateOwner;}Sync();}
 void Detach(){if(owner!=null){owner.Resize-=ResizeOwner;owner.Activated-=ActivateOwner;owner.Deactivate-=DeactivateOwner;}}
 protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);Sync();}protected override void OnVisibleChanged(EventArgs e){base.OnVisibleChanged(e);Sync();}
 protected override void OnPaintBackground(PaintEventArgs e){BackdropPaint.Behind(this,e.Graphics);}
 protected override void OnPaint(PaintEventArgs e){
  if(!loading){if(!IsPlaceholder){base.OnPaint(e);return;}var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;using(var path=DayTwoVisuals.Round(new Rectangle(1,1,Width-3,Height-3),18))using(var fill=new SolidBrush(Color.FromArgb(20,Accent)))g.FillPath(fill,path);int cx=Width/2,cy=Height/2-35;using(var pen=new Pen(Color.FromArgb(160,Accent),2)){g.DrawEllipse(pen,cx-30,cy-30,60,60);g.DrawLines(pen,new[]{new Point(cx-7,cy-13),new Point(cx-7,cy+13),new Point(cx+13,cy),new Point(cx-7,cy-13)});}using(var font=new Font("Segoe UI",11,FontStyle.Bold))TextRenderer.DrawText(g,"Здесь появится твой клип",font,new Rectangle(8,cy+44,Width-16,28),Color.FromArgb(228,220,244),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);using(var font=new Font("Segoe UI",9))TextRenderer.DrawText(g,"Вставь ссылку — подготовим превью",font,new Rectangle(8,cy+76,Width-16,24),Color.FromArgb(174,161,196),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);return;}
  // Loading is a separate scene: never paint the idle placeholder text beneath it.
  using(var fill=new LinearGradientBrush(ClientRectangle,BackColor,Color.FromArgb(17,18,30),45f))e.Graphics.FillRectangle(fill,ClientRectangle);
  e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
  int center=Width/2;using(var pen=new Pen(Color.FromArgb(142,Accent),2)){e.Graphics.DrawEllipse(pen,center-29,44,58,58);e.Graphics.DrawLines(pen,new[]{new Point(center-7,60),new Point(center-7,86),new Point(center+12,73),new Point(center-7,60)});}
  var textRect=new Rectangle(16,Height-62,Width-32,28);TextRenderer.DrawText(e.Graphics,stage+"…",Font,textRect,Color.FromArgb(224,211,248),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix);
  var rail=new Rectangle(24,Height-23,Math.Max(1,Width-48),4);using(var back=new SolidBrush(Color.FromArgb(50,Accent)))e.Graphics.FillRectangle(back,rail);double phase=(animationClock.Elapsed.TotalMilliseconds%1600)/1600.0;int x=(int)((.5-.5*Math.Cos(phase*Math.PI*2))*Math.Max(1,rail.Width-48));using(var beam=new LinearGradientBrush(new Rectangle(rail.X+x,rail.Y,48,4),Accent,ThemeColors.Mix(Accent,Color.White,.5f),0f))e.Graphics.FillRectangle(beam,rail.X+x,rail.Y,48,4);
 }
 protected override void Dispose(bool disposing){if(disposing){Detach();timer.Dispose();}base.Dispose(disposing);}
}
