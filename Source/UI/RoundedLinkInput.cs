using System;using System.Drawing;using System.Drawing.Drawing2D;using System.Windows.Forms;
sealed class LinkInputFrame:Control {
 internal static readonly Color Fill=Color.FromArgb(20,16,38);
 public bool InputFocused;public float ThemeBlend;
 public LinkInputFrame(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);TabStop=false;}
 protected override void OnPaintBackground(PaintEventArgs e){BackdropPaint.Behind(this,e.Graphics);}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;var r=new Rectangle(3,3,Width-7,Height-7);if(r.Width<1||r.Height<1)return;Color accent=ThemeColors.Mix(Color.FromArgb(148,87,245),Color.FromArgb(37,183,194),ThemeBlend);using(var path=DayTwoVisuals.Round(r,12)){for(int i=3;i>0;i--)using(var glow=new Pen(Color.FromArgb(InputFocused?15:8,accent),i*2+1))g.DrawPath(glow,path);using(var fill=new SolidBrush(Fill))g.FillPath(fill,path);using(var border=new Pen(Color.FromArgb(InputFocused?230:150,accent),1.2f))g.DrawPath(border,path);}}
}
sealed class LinkClearButton:AccentButton {
 bool hovering;
 protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hovering=true;Invalidate();}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hovering=false;Invalidate();}
 protected override void OnPaintBackground(PaintEventArgs e){e.Graphics.Clear(LinkInputFrame.Fill);}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.Clear(LinkInputFrame.Fill);g.SmoothingMode=SmoothingMode.AntiAlias;var rect=new Rectangle(2,2,Width-5,Height-5);if(rect.Width<1||rect.Height<1)return;using(var path=DayTwoVisuals.Round(rect,8)){using(var b=new LinearGradientBrush(rect,hovering?Color.FromArgb(86,62,133):Color.FromArgb(56,42,85),Color.FromArgb(32,25,52),90f))g.FillPath(b,path);}int x=Width/2,y=Height/2;using(var p=new Pen(Enabled?Color.FromArgb(231,220,255):Color.FromArgb(115,103,135),1.6f)){p.StartCap=p.EndCap=LineCap.Round;g.DrawLine(p,x-4,y-4,x+4,y+4);g.DrawLine(p,x+4,y-4,x-4,y+4);}if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(ClientRectangle,-2,-2));}
}
partial class ClipSnap {
 LinkInputFrame linkFieldFrame;
 void InitRoundedLinkInput(){linkFieldFrame=new LinkInputFrame();Controls.Add(linkFieldFrame);linkFieldFrame.Controls.Add(links);linkFieldFrame.Controls.Add(clearLinkButton);linkFieldFrame.Controls.Add(inputCue);linkFieldFrame.SendToBack();linkFieldFrame.Click+=delegate{links.Focus();};links.SolidColor=LinkInputFrame.Fill;inputCue.BackColor=LinkInputFrame.Fill;links.Enter+=delegate{linkFieldFrame.InputFocused=true;linkFieldFrame.Invalidate();};links.Leave+=delegate{linkFieldFrame.InputFocused=false;linkFieldFrame.Invalidate();};}
 void LayoutRoundedLinkInput(HomeMetrics m){
  int left=m.Input.Left+13,right=homePaste.Left-10;
  linkFieldFrame.SetBounds(left,m.Input.Top+7,Math.Max(170,right-left),50);linkFieldFrame.ThemeBlend=themeBlend;linkFieldFrame.Invalidate();
  links.SetBounds(14,12,Math.Max(100,linkFieldFrame.Width-63),25);
  clearLinkButton.SetBounds(linkFieldFrame.Width-36,11,25,27);clearLinkButton.Enabled=links.TextLength>0;
  inputCue.Bounds=links.Bounds;links.BringToFront();clearLinkButton.BringToFront();
 }
}
