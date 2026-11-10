using System;using System.Drawing;using System.Windows.Forms;
// Deliberately separate from clip and notification menus.
sealed class TrayActionMenu:ContextMenuStrip {
 public TrayActionMenu(){ShowImageMargin=false;ShowCheckMargin=false;BackColor=Color.FromArgb(43,43,43);ForeColor=Color.White;Font=new Font("Roboto",9.5f);Padding=new Padding(4);Renderer=new FlatTrayRenderer();ItemAdded+=delegate(object sender,ToolStripItemEventArgs e){e.Item.AutoSize=false;e.Item.Size=new Size(266,e.Item is ToolStripSeparator?9:29);};}
 protected override void OnSizeChanged(EventArgs e){base.OnSizeChanged(e);if(Width<4||Height<4)return;var old=Region;using(var path=DayTwoVisuals.Round(new Rectangle(0,0,Width,Height),12))Region=new Region(path);if(old!=null)old.Dispose();}
 sealed class FlatTrayRenderer:ToolStripProfessionalRenderer{
 public FlatTrayRenderer(){RoundedEdges=false;}
 protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e){e.Graphics.Clear(e.ToolStrip.BackColor);}
 protected override void OnRenderImageMargin(ToolStripRenderEventArgs e){}
 protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e){e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;using(var path=DayTwoVisuals.Round(new Rectangle(1,1,e.ToolStrip.Width-3,e.ToolStrip.Height-3),12))using(var pen=new Pen(Color.FromArgb(69,69,69)))e.Graphics.DrawPath(pen,path);}
 protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e){if(e.Item.Enabled&&e.Item.Selected)using(var b=new SolidBrush(Color.FromArgb(65,65,65)))e.Graphics.FillRectangle(b,2,1,e.Item.Width-4,e.Item.Height-2);}
 protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e){using(var pen=new Pen(Color.FromArgb(66,66,66)))e.Graphics.DrawLine(pen,6,e.Item.Height/2,e.Item.Width-6,e.Item.Height/2);}
 protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e){TextRenderer.DrawText(e.Graphics,e.Item.Text,e.TextFont,new Rectangle(18,0,e.Item.Width-28,e.Item.Height),e.Item.Enabled?Color.FromArgb(245,245,245):Color.FromArgb(135,135,135),TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis);}
 }
}
