using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

class ClipHeading : Label {
 public float ThemeBlend;
 public string Prefix {get;set;}
 public bool Centered {get;set;}
 public bool SoftPlatformGlow {get;set;}
 public ClipHeading(){Centered=true;SetStyle(ControlStyles.OptimizedDoubleBuffer|ControlStyles.AllPaintingInWmPaint|ControlStyles.UserPaint,true);BackColor=Color.Transparent;}
 protected override void OnPaintBackground(PaintEventArgs e){BackdropPaint.Behind(this,e.Graphics);}
 protected override void OnPaint(PaintEventArgs e){DrawHeading(e.Graphics);}
 internal void DrawHeading(Graphics graphics){
  string prefix=Prefix??"Скачай клип с";
  var flags=TextFormatFlags.NoPadding|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix;
  Size first=TextRenderer.MeasureText(graphics,prefix,Font,Size.Empty,flags);
  Size second=TextRenderer.MeasureText(graphics,Text,Font,Size.Empty,flags);
  int gap=TextRenderer.MeasureText(graphics,"x x",Font,Size.Empty,flags).Width-2*TextRenderer.MeasureText(graphics,"x",Font,Size.Empty,flags).Width;
  bool twitch=String.Equals(Text,"Twitch",StringComparison.OrdinalIgnoreCase);
  bool tiktok=String.Equals(Text,"TikTok",StringComparison.OrdinalIgnoreCase);
  int iconSize=twitch||tiktok?Math.Min(Height-12,Math.Max(18,(int)Math.Round(Font.Height*.66))):0;
  int iconGap=twitch||tiktok?7:0;
  int x=Centered?(Width-first.Width-second.Width-gap-iconSize-iconGap)/2:0,y=(Height-Math.Max(first.Height,second.Height))/2;
  TextRenderer.DrawText(graphics,prefix,Font,new Point(x,y),Color.FromArgb(242,238,250),flags);
  int platformX=x+first.Width+gap;
  if(twitch)DrawTwitchMark(graphics,new Rectangle(platformX,(Height-iconSize)/2+Math.Max(2,(int)Math.Round(Font.SizeInPoints*.10)),iconSize,iconSize));
  if(tiktok)DrawTikTokMark(graphics,new Rectangle(platformX,(Height-iconSize)/2+Math.Max(2,(int)Math.Round(Font.SizeInPoints*.10)),iconSize,iconSize));
  if(SoftPlatformGlow){var state=graphics.Save();graphics.SmoothingMode=SmoothingMode.AntiAlias;using(var path=new GraphicsPath()){path.AddString(Text,Font.FontFamily,(int)Font.Style,Font.SizeInPoints*graphics.DpiY/72f,new PointF(platformX+iconSize+iconGap,y),StringFormat.GenericTypographic);Color start=tiktok?Color.FromArgb(81,222,240):Color.FromArgb(187,116,255),end=tiktok?Color.FromArgb(167,119,255):Color.FromArgb(103,129,255);foreach(int width in new[]{9,6,3})using(var glow=new Pen(Color.FromArgb(width==9?5:width==6?9:17,start),width)){glow.LineJoin=LineJoin.Round;graphics.DrawPath(glow,path);}var bounds=path.GetBounds();if(bounds.Width>0&&bounds.Height>0)using(var fill=new LinearGradientBrush(bounds,start,end,0f))graphics.FillPath(fill,path);}graphics.Restore(state);}else TextRenderer.DrawText(graphics,Text,Font,new Point(platformX+iconSize+iconGap,y),tiktok?Color.FromArgb(245,249,250):Color.FromArgb(175,91,255),flags);
 }
 internal static void DrawTikTokMark(Graphics graphics,Rectangle bounds){var state=graphics.Save();graphics.TranslateTransform(bounds.X,bounds.Y);graphics.ScaleTransform(bounds.Width/26f,bounds.Height/26f);graphics.SmoothingMode=SmoothingMode.AntiAlias;using(var note=new GraphicsPath()){note.StartFigure();note.AddLine(13.5f,1,17,1);note.AddBezier(17,1,17,4.5f,19.5f,6.6f,22,6.7f);note.AddLine(22,6.7f,22,10.3f);note.AddBezier(22,10.3f,20,10.2f,18.4f,9.7f,17,8.7f);note.AddLine(17,8.7f,17,16.7f);note.AddBezier(17,16.7f,17,20.8f,13.8f,24,9.8f,24);note.AddBezier(9.8f,24,5.8f,24,2.6f,20.8f,2.6f,16.8f);note.AddBezier(2.6f,16.8f,2.6f,12.8f,5.8f,9.6f,9.8f,9.6f);note.AddLine(9.8f,9.6f,11,9.8f);note.AddLine(11,9.8f,11,13.4f);note.AddBezier(11,13.4f,6,11.9f,4.7f,20.4f,9.8f,20.4f);note.AddBezier(9.8f,20.4f,12,20.4f,13.5f,18.8f,13.5f,16.7f);note.AddLine(13.5f,16.7f,13.5f,1);note.CloseFigure();foreach(var offset in new[]{new PointF(-.9f,-.5f),new PointF(.9f,.6f),PointF.Empty}){var layer=graphics.Save();graphics.TranslateTransform(offset.X+1,offset.Y+.5f);Color color=offset.X<0?Color.FromArgb(37,244,238):offset.X>0?Color.FromArgb(254,44,85):Color.FromArgb(248,249,250);using(var brush=new SolidBrush(color))graphics.FillPath(brush,note);graphics.Restore(layer);}}graphics.Restore(state);}
 internal static void DrawTwitchMark(Graphics graphics,Rectangle bounds){
  var state=graphics.Save();graphics.TranslateTransform(bounds.X,bounds.Y);graphics.ScaleTransform(bounds.Width/24f,bounds.Height/24f);graphics.SmoothingMode=SmoothingMode.AntiAlias;
  using(var path=new GraphicsPath(FillMode.Alternate))using(var fill=new SolidBrush(Color.FromArgb(175,91,255))){
   path.AddPolygon(new[]{new PointF(6,0),new PointF(1.714f,4.286f),new PointF(1.714f,19.714f),new PointF(6.857f,19.714f),new PointF(6.857f,24),new PointF(11.143f,19.714f),new PointF(14.571f,19.714f),new PointF(22.286f,12),new PointF(22.286f,0)});
   path.AddPolygon(new[]{new PointF(20.571f,11.143f),new PointF(17.143f,14.571f),new PointF(13.714f,14.571f),new PointF(10.714f,17.571f),new PointF(10.714f,14.571f),new PointF(6.857f,14.571f),new PointF(6.857f,1.714f),new PointF(20.571f,1.714f)});
   graphics.FillPath(fill,path);graphics.FillRectangle(fill,11.571f,4.714f,1.715f,5.143f);graphics.FillRectangle(fill,16.286f,4.714f,1.714f,5.143f);
  }graphics.Restore(state);
 }
}
