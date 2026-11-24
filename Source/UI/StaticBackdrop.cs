using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

class BackdropLabel : Label {
 protected override void OnPaintBackground(PaintEventArgs e){BackdropPaint.Behind(this,e.Graphics);}
}
class BackdropPanel : Panel {
 public BackdropPanel(){SetStyle(ControlStyles.OptimizedDoubleBuffer|ControlStyles.AllPaintingInWmPaint|ControlStyles.UserPaint,true);}
}
static class BackdropPaint {
 public static void Behind(Control control,Graphics graphics){if(control.Width<=0||control.Height<=0)return;int x=control.Left,y=control.Top;Control parent=control.Parent;while(parent!=null){if(parent is SettingsPanel){graphics.Clear(parent.BackColor);return;}if(parent.BackgroundImage!=null){if(parent.BackgroundImageLayout==ImageLayout.Stretch){float sx=parent.BackgroundImage.Width/(float)Math.Max(1,parent.ClientSize.Width),sy=parent.BackgroundImage.Height/(float)Math.Max(1,parent.ClientSize.Height);graphics.DrawImage(parent.BackgroundImage,control.ClientRectangle,new RectangleF(x*sx,y*sy,control.Width*sx,control.Height*sy),GraphicsUnit.Pixel);}else graphics.DrawImage(parent.BackgroundImage,control.ClientRectangle,new Rectangle(x,y,control.Width,control.Height),GraphicsUnit.Pixel);return;}x+=parent.Left;y+=parent.Top;parent=parent.Parent;}var form=control.FindForm();graphics.Clear(form!=null&&!(form is ClipSnap)?form.BackColor:Color.FromArgb(18,14,30));}
}
partial class ClipSnap {
 Bitmap clipBackdrop,streamBackdrop,streamSurfaceBackdrop;
 void InitStaticBackdrop(){
  clipBackdrop=BackgroundImage as Bitmap??BuildBackdrop();streamBackdrop=BuildStreamBackdrop();streamSurfaceBackdrop=new Bitmap(980,790);
  using(var graphics=Graphics.FromImage(streamSurfaceBackdrop))graphics.DrawImage(streamBackdrop,new Rectangle(0,0,980,790),new Rectangle(0,80,980,790),GraphicsUnit.Pixel);
  if(streamSurface!=null)streamSurface.BackgroundImage=streamSurfaceBackdrop;ShowStaticBackdrop();
  Disposed+=delegate{BackgroundImage=null;if(streamSurface!=null&&!streamSurface.IsDisposed)streamSurface.BackgroundImage=null;if(unifiedStreamBackdrop!=null)unifiedStreamBackdrop.Dispose();clipBackdrop.Dispose();streamBackdrop.Dispose();streamSurfaceBackdrop.Dispose();};
 }
 void ShowStaticBackdrop(){if(clipBackdrop==null)return;RenderPlatformBackdrop();ApplyPlatformColors();Invalidate(true);SyncLiveWallpaper();}
 static Bitmap BuildStreamBackdrop(){var image=new Bitmap(980,870);using(var g=Graphics.FromImage(image))using(var b=new System.Drawing.Drawing2D.LinearGradientBrush(new Rectangle(0,0,980,870),Color.FromArgb(28,24,58),Color.FromArgb(10,23,39),30f))g.FillRectangle(b,0,0,980,870);return image;}

}
