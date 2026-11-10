using System.Drawing;
using System.Windows.Forms;

partial class ClipSnap {
 BrandLabel brandName;
 void InitBrandComposition(BrandLabel label){
  brandName=label;
  // Keep layout/font metadata, but never create a separate native text surface.
  label.Visible=false;
  platformHero.Visible=platformSubtitle.Visible=status.Visible=false;
  Paint+=delegate(object sender,PaintEventArgs e){
   if(brandName==null)return;
   using(var text=WallpaperText(brandName,false))e.Graphics.DrawImageUnscaled(text,brandName.Location);
   if(!streamMode&&!formatOpen)PaintHomeText(e.Graphics);
  };
  status.TextChanged+=delegate{Invalidate(status.Bounds);};
 }
 void PaintBrandOverlay(Graphics graphics){
  if(brandName==null)return;
  using(var text=WallpaperText(brandName,false))graphics.DrawImageUnscaled(text,brandName.Location);
 }
 void PaintHomeText(Graphics graphics){
  using(var title=WallpaperText(platformHero,true))graphics.DrawImageUnscaled(title,platformHero.Location);
  using(var subtitle=WallpaperText(platformSubtitle,false))graphics.DrawImageUnscaled(subtitle,platformSubtitle.Location);
  using(var caption=WallpaperText(status,false))graphics.DrawImageUnscaled(caption,status.Location);
 }
}
