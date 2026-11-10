using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

partial class FormatPreview {
 bool alignmentHeld;Point lastDragPoint;
 internal bool AlignmentGuidesVisible{get{return alignmentHeld&&source!=null&&(SplitOptions==null||!SplitOptions.Enabled);}}
 internal void SetAlignmentGuides(bool enabled){
  if(alignmentHeld==enabled)return;
  alignmentHeld=enabled;
  if(AlignmentGuidesVisible&&dragCorner<0&&(OffsetX!=0||OffsetY!=0)){
   OffsetX=OffsetY=0;
   if(moving){dragX=dragY=0;dragStart=lastDragPoint;}
   if(ZoomChanged!=null)ZoomChanged(this,EventArgs.Empty);
  }
  Invalidate();
 }
 internal static int SnapCenterAxis(int offset,int size){return Math.Abs(offset*(double)Math.Max(1,size)/100)<=10?0:offset;}
 void SnapAlignment(ref int x,ref int y){if(!AlignmentGuidesVisible)return;x=SnapCenterAxis(x,frameBounds.Width);y=SnapCenterAxis(y,frameBounds.Height);}
 void PaintAlignmentGuides(Graphics graphics){
  if(!AlignmentGuidesVisible||frameBounds.Width<1||frameBounds.Height<1)return;
  var state=graphics.Save();graphics.SmoothingMode=SmoothingMode.None;
  float x=frameBounds.Left+frameBounds.Width/2f,y=frameBounds.Top+frameBounds.Height/2f;
  using(var halo=new Pen(Color.FromArgb(130,12,9,24),4)){
   graphics.DrawLine(halo,x,frameBounds.Top,x,frameBounds.Bottom);
   graphics.DrawLine(halo,frameBounds.Left,y,frameBounds.Right,y);
  }
  using(var vertical=new Pen(OffsetX==0?Color.FromArgb(255,65,65):Color.FromArgb(210,255,90,90),1.5f))graphics.DrawLine(vertical,x,frameBounds.Top,x,frameBounds.Bottom);
  using(var horizontal=new Pen(OffsetY==0?Color.FromArgb(255,65,65):Color.FromArgb(210,255,90,90),1.5f))graphics.DrawLine(horizontal,frameBounds.Left,y,frameBounds.Right,y);
  graphics.Restore(state);
 }
}
partial class ClipSnap {
 internal bool HandleAlignmentModifier(bool pressed){
  if(formatPreview==null)return false;
  if(!pressed){formatPreview.SetAlignmentGuides(false);return false;}
  if(!formatOpen||outputLayout.Enabled||formatPreview.SourceImage==null)return false;
  formatPreview.SetAlignmentGuides(true);return true;
 }
}
