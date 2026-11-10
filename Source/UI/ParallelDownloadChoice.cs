using System;using System.Drawing;using System.Drawing.Drawing2D;using System.Windows.Forms;

sealed class ParallelDownloadChoice:UserControl {
 int value=2,hover=-1;
 public int Value{get{return value;}set{this.value=Math.Max(1,Math.Min(2,value));AccessibleDescription=this.value==1?"По одной":"Две сразу";Invalidate();}}
 public ParallelDownloadChoice(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.Selectable,true);BackColor=Color.FromArgb(21,24,43);AccessibleName="Одновременных загрузок";AccessibleRole=AccessibleRole.Grouping;TabStop=true;Cursor=Cursors.Hand;Font=new Font("Segoe UI",10);Size=new Size(218,38);Value=2;}
 protected override void OnPaint(PaintEventArgs e){var g=e.Graphics;g.Clear(Parent==null?BackColor:Parent.BackColor);if(Width<20||Height<20)return;g.SmoothingMode=SmoothingMode.AntiAlias;using(var outer=DayTwoVisuals.Round(new Rectangle(0,0,Width-1,Height-1),Height-1)){using(var b=new SolidBrush(Color.FromArgb(29,33,53)))g.FillPath(b,outer);using(var p=new Pen(Color.FromArgb(60,67,92)))g.DrawPath(p,outer);}int half=(Width-8)/2;for(int i=0;i<2;i++){var r=new Rectangle(4+i*half,4,half,Height-8);if(i==value-1||hover==i)using(var shape=DayTwoVisuals.Round(r,r.Height)){using(var b=new SolidBrush(i==value-1?Color.FromArgb(91,65,162):Color.FromArgb(39,43,66)))g.FillPath(b,shape);}TextRenderer.DrawText(g,i==0?"По одной":"Две сразу",Font,r,i==value-1?Color.White:Color.FromArgb(164,175,201),TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);}if(Focused&&ShowFocusCues)using(var outline=DayTwoVisuals.Round(new Rectangle(1,1,Width-3,Height-3),Height-3))using(var p=new Pen(Color.FromArgb(151,130,205)))g.DrawPath(p,outline);}
 protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(e.Button==MouseButtons.Left){Focus();Value=e.X<Width/2?1:2;}}
 protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);int next=e.X<Width/2?0:1;if(next!=hover){hover=next;Invalidate();}}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=-1;Invalidate();}
 protected override bool IsInputKey(Keys keys){return keys==Keys.Left||keys==Keys.Right||base.IsInputKey(keys);}
 protected override void OnKeyDown(KeyEventArgs e){base.OnKeyDown(e);if(e.KeyCode==Keys.Left||e.KeyCode==Keys.Home)Value=1;else if(e.KeyCode==Keys.Right||e.KeyCode==Keys.End)Value=2;else if(e.KeyCode==Keys.Space)Value=3-Value;else return;e.Handled=e.SuppressKeyPress=true;}
 protected override void OnGotFocus(EventArgs e){base.OnGotFocus(e);Invalidate();}protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);Invalidate();}
}
