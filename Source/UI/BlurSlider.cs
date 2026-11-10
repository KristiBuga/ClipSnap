using System;
using System.Drawing;
using System.Windows.Forms;

class BlurSlider : Control {
 int current=20;public int Minimum=1,Maximum=50;
 public event EventHandler ValueChanged;
 public int Value {get{return current;}set{int next=Math.Max(Minimum,Math.Min(Maximum,value));if(current==next)return;current=next;Invalidate();if(ValueChanged!=null)ValueChanged(this,EventArgs.Empty);}}
 public BlurSlider(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.Selectable,true);TabStop=true;Cursor=Cursors.Hand;BackColor=Color.FromArgb(29,22,40);AccessibleName="Сила размытия";}
 int TrackRight{get{return Math.Max(10,Width-66);}}
 protected override void OnPaint(PaintEventArgs e){BackdropPaint.Behind(this,e.Graphics);int left=10,right=TrackRight,y=Height/2,x=left+(right-left)*(current-Minimum)/Math.Max(1,Maximum-Minimum);e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;using(var track=new Pen(Color.FromArgb(67,55,86),6)){track.StartCap=track.EndCap=System.Drawing.Drawing2D.LineCap.Round;e.Graphics.DrawLine(track,left,y,right,y);}using(var active=new Pen(Enabled?Color.FromArgb(151,95,244):Color.FromArgb(83,66,106),6)){active.StartCap=active.EndCap=System.Drawing.Drawing2D.LineCap.Round;e.Graphics.DrawLine(active,left,y,x,y);}using(var halo=new SolidBrush(Color.FromArgb(38,172,128,248)))e.Graphics.FillEllipse(halo,x-12,y-12,24,24);using(var knob=new SolidBrush(Enabled?Color.FromArgb(231,216,255):Color.FromArgb(104,89,121)))e.Graphics.FillEllipse(knob,x-9,y-9,18,18);TextRenderer.DrawText(e.Graphics,current+"%",Font,new Rectangle(Width-54,0,54,Height),Enabled?Color.FromArgb(226,210,250):Color.FromArgb(117,105,135),TextFormatFlags.Right|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);if(Focused)ControlPaint.DrawFocusRectangle(e.Graphics,ClientRectangle);}
 void SetFromMouse(int x){Value=Minimum+(int)Math.Round(Math.Max(0,Math.Min(1,(x-10.0)/Math.Max(1,TrackRight-10)))*(Maximum-Minimum));}
 protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(e.Button!=MouseButtons.Left)return;Focus();Capture=true;SetFromMouse(e.X);}
 protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);if(Capture)SetFromMouse(e.X);}
 protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);if(e.Button==MouseButtons.Left)Capture=false;}
 protected override bool IsInputKey(Keys key){return key==Keys.Left||key==Keys.Right||key==Keys.Home||key==Keys.End||base.IsInputKey(key);}
 protected override void OnKeyDown(KeyEventArgs e){base.OnKeyDown(e);if(e.KeyCode==Keys.Left)Value--;else if(e.KeyCode==Keys.Right)Value++;else if(e.KeyCode==Keys.Home)Value=Minimum;else if(e.KeyCode==Keys.End)Value=Maximum;else return;e.Handled=true;}
 protected override void OnEnabledChanged(EventArgs e){base.OnEnabledChanged(e);Invalidate();}
}
