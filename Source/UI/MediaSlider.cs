using System;using System.Drawing;using System.Drawing.Drawing2D;using System.Windows.Forms;

sealed class MediaSlider:Control {
 int current;bool scrubbing,hover;public int Minimum,Maximum=100;public event EventHandler ValueChanged,ScrubStarted,ScrubCompleted;
 public int Value{get{return current;}set{int next=Math.Max(Minimum,Math.Min(Maximum,value));if(current==next)return;current=next;AccessibleDescription=current.ToString();Invalidate();if(ValueChanged!=null)ValueChanged(this,EventArgs.Empty);}}
 public MediaSlider(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.Selectable,true);TabStop=true;Cursor=Cursors.Hand;AccessibleRole=AccessibleRole.Slider;Size=new Size(200,30);BackColor=Color.FromArgb(22,20,40);}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.Clear(Parent==null?BackColor:Parent.BackColor);if(Width<24||Height<12)return;g.SmoothingMode=SmoothingMode.AntiAlias;int y=Height/2,left=9,right=Width-9;float x=left+(right-left)*(Value-Minimum)/(float)Math.Max(1,Maximum-Minimum);using(var p=new Pen(Color.FromArgb(58,62,86),4)){p.StartCap=p.EndCap=LineCap.Round;g.DrawLine(p,left,y,right,y);}using(var p=new Pen(Enabled?Color.FromArgb(155,112,244):Color.FromArgb(76,73,101),4)){p.StartCap=p.EndCap=LineCap.Round;g.DrawLine(p,left,y,x,y);}if(Enabled&&(hover||scrubbing))using(var b=new SolidBrush(Color.FromArgb(30,172,134,255)))g.FillEllipse(b,x-9,y-9,18,18);using(var b=new SolidBrush(Enabled?Color.FromArgb(230,217,255):Color.FromArgb(107,104,126)))g.FillEllipse(b,x-5,y-5,10,10);if(Focused&&ShowFocusCues)using(var p=new Pen(Color.FromArgb(137,113,192)))g.DrawEllipse(p,x-7,y-7,14,14);}
 void SetPosition(int x){Value=Minimum+(int)Math.Round(Math.Max(0,Math.Min(1,(x-9.0)/Math.Max(1,Width-18)))*(Maximum-Minimum));}
 protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(e.Button!=MouseButtons.Left)return;Focus();scrubbing=true;if(ScrubStarted!=null)ScrubStarted(this,EventArgs.Empty);Capture=true;SetPosition(e.X);}
 protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);if(scrubbing)SetPosition(e.X);}
 void EndScrub(){if(!scrubbing)return;scrubbing=false;Capture=false;if(ScrubCompleted!=null)ScrubCompleted(this,EventArgs.Empty);Invalidate();}
 protected override void OnMouseUp(MouseEventArgs e){base.OnMouseUp(e);if(e.Button==MouseButtons.Left){if(scrubbing)SetPosition(e.X);EndScrub();}}
 protected override void OnMouseCaptureChanged(EventArgs e){base.OnMouseCaptureChanged(e);if(!Capture)EndScrub();}
 protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
 protected override bool IsInputKey(Keys key){return key==Keys.Left||key==Keys.Right||key==Keys.Home||key==Keys.End||base.IsInputKey(key);}
 protected override void OnKeyDown(KeyEventArgs e){base.OnKeyDown(e);int step=Math.Max(1,(Maximum-Minimum)/100);if(e.KeyCode==Keys.Left)Value-=step;else if(e.KeyCode==Keys.Right)Value+=step;else if(e.KeyCode==Keys.Home)Value=Minimum;else if(e.KeyCode==Keys.End)Value=Maximum;else return;e.Handled=true;}
 protected override void OnGotFocus(EventArgs e){base.OnGotFocus(e);Invalidate();}protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);Invalidate();}protected override void OnEnabledChanged(EventArgs e){base.OnEnabledChanged(e);Invalidate();}
}
