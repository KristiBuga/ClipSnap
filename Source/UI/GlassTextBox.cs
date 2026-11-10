using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

class GlassTextBox : TextBox {
 public bool SolidSurface;public Color SolidColor=Color.FromArgb(20,31,55);IntPtr surfaceBrush;string surfaceKey;[DllImport("gdi32.dll")]static extern IntPtr CreateSolidBrush(int color);
 [DllImport("gdi32.dll")]static extern IntPtr CreatePatternBrush(IntPtr bitmap);
 [DllImport("gdi32.dll")]static extern bool DeleteObject(IntPtr value);
 [DllImport("gdi32.dll")]static extern int SetBkMode(IntPtr dc,int mode);
 [DllImport("gdi32.dll")]static extern int SetTextColor(IntPtr dc,int color);
 [DllImport("gdi32.dll")]static extern bool SetBrushOrgEx(IntPtr dc,int x,int y,IntPtr previous);
 public void MatchSurface(string key){if(SolidSurface){if(surfaceKey!="solid:"+SolidColor.ToArgb()||surfaceBrush==IntPtr.Zero){if(surfaceBrush!=IntPtr.Zero)DeleteObject(surfaceBrush);BackColor=Color.FromArgb(SolidColor.R,SolidColor.G,SolidColor.B);surfaceBrush=CreateSolidBrush(ColorTranslator.ToWin32(BackColor));surfaceKey="solid:"+SolidColor.ToArgb();Invalidate();}return;}if(surfaceKey==key&&surfaceBrush!=IntPtr.Zero)return;using(var tile=new Bitmap(Math.Max(1,Width),Math.Max(1,Height)))using(var g=Graphics.FromImage(tile)){var form=FindForm();Color background=form!=null&&form.BackColor.A==255?form.BackColor:Color.FromArgb(18,14,30);g.Clear(background);BackdropPaint.Behind(this,g);Color sample=tile.GetPixel(tile.Width/2,tile.Height/2);BackColor=Color.FromArgb(sample.R,sample.G,sample.B);IntPtr bitmap=tile.GetHbitmap();try{var brush=CreatePatternBrush(bitmap);if(surfaceBrush!=IntPtr.Zero)DeleteObject(surfaceBrush);surfaceBrush=brush;surfaceKey=key;}finally{DeleteObject(bitmap);}}Invalidate();}
 internal bool ApplyNativeSurface(ref Message m){if(surfaceBrush!=IntPtr.Zero){SetBkMode(m.WParam,1);SetTextColor(m.WParam,ColorTranslator.ToWin32(ForeColor));SetBrushOrgEx(m.WParam,0,0,IntPtr.Zero);m.Result=surfaceBrush;return true;}return false;}
 protected override void WndProc(ref Message m){if((m.Msg==0x2133||m.Msg==0x2138)&&ApplyNativeSurface(ref m))return;base.WndProc(ref m);}
 protected override void Dispose(bool disposing){if(surfaceBrush!=IntPtr.Zero){DeleteObject(surfaceBrush);surfaceBrush=IntPtr.Zero;}base.Dispose(disposing);}
}

partial class ClipSnap {
 protected override void WndProc(ref Message m){PrepareWindowResize(ref m);if(m.Msg==0x133||m.Msg==0x138){var field=Control.FromHandle(m.LParam) as GlassTextBox;if(field!=null&&field.ApplyNativeSurface(ref m))return;}base.WndProc(ref m);}
}
