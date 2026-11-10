using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

class SegmentTrack : Control {
 public SegmentTrack(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);TabStop=false;}
 protected override void OnPaint(PaintEventArgs e){BackdropPaint.Behind(this,e.Graphics);e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;using(var path=DayTwoVisuals.Round(new Rectangle(0,0,Width-1,Height-1),14)){using(var brush=new SolidBrush(Color.FromArgb(29,25,41)))e.Graphics.FillPath(brush,path);using(var pen=new Pen(Color.FromArgb(63,52,82)))e.Graphics.DrawPath(pen,path);}}
}
class SegmentButton : AccentButton {
 bool down;protected override void OnMouseDown(MouseEventArgs e){if(e.Button==MouseButtons.Left){down=true;Invalidate();}base.OnMouseDown(e);}protected override void OnMouseUp(MouseEventArgs e){down=false;Invalidate();base.OnMouseUp(e);}protected override void OnMouseLeave(EventArgs e){down=false;Invalidate();base.OnMouseLeave(e);}

 protected override void OnPaint(PaintEventArgs e){BackdropPaint.Behind(this,e.Graphics);e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;var r=new Rectangle(2,2,Width-5,Height-5);using(var path=DayTwoVisuals.Round(r,12)){using(var brush=new SolidBrush(down&&Enabled?Color.FromArgb(80,52,131):Primary?Color.FromArgb(105,66,188):ClientRectangle.Contains(PointToClient(MousePosition))&&Enabled?Color.FromArgb(48,40,65):Color.FromArgb(29,25,41)))e.Graphics.FillPath(brush,path);if(Primary)using(var pen=new Pen(Color.FromArgb(157,120,217)))e.Graphics.DrawPath(pen,path);}TextRenderer.DrawText(e.Graphics,Text,Font,ClientRectangle,Enabled?Primary?Color.White:Color.FromArgb(199,191,215):Color.FromArgb(111,104,127),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(e.Graphics,Rectangle.Inflate(ClientRectangle,-6,-6));}
}
class FormatToggle : AccentButton {
 public FormatToggle(){AccessibleRole=AccessibleRole.CheckButton;}
 protected override void OnPaint(PaintEventArgs e){BackdropPaint.Behind(this,e.Graphics);e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;TextRenderer.DrawText(e.Graphics,"Размытый фон",Font,new Rectangle(0,0,Width-68,Height),Enabled?Color.FromArgb(236,230,246):Color.FromArgb(117,107,134),TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);var track=new Rectangle(Width-56,(Height-26)/2,48,26);using(var path=DayTwoVisuals.Round(track,26)){using(var brush=new SolidBrush(Primary?Color.FromArgb(126,73,232):Color.FromArgb(60,53,74)))e.Graphics.FillPath(brush,path);using(var pen=new Pen(Focused?Color.FromArgb(205,170,255):Color.FromArgb(111,88,149)))e.Graphics.DrawPath(pen,path);}int x=Primary?track.Right-22:track.Left+4;using(var brush=new SolidBrush(Primary?Color.White:Color.FromArgb(175,166,189)))e.Graphics.FillEllipse(brush,x,track.Top+4,18,18);if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(e.Graphics,new Rectangle(1,3,Width-3,Height-7));}
}
