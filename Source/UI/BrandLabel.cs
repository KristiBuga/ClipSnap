using System.Drawing;
using System.Windows.Forms;

// Paint the name over the current backdrop without Label's cached parent brush.
sealed class BrandLabel : BackdropLabel {
 public BrandLabel(){SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);}
 protected override void OnPaint(PaintEventArgs e){
  BackdropPaint.Behind(this,e.Graphics);
  TextRenderer.DrawText(e.Graphics,Text,Font,ClientRectangle,ForeColor,
   TextFormatFlags.Left|TextFormatFlags.Top|TextFormatFlags.NoPrefix|
   TextFormatFlags.PreserveGraphicsClipping|TextFormatFlags.PreserveGraphicsTranslateTransform);
 }
}
