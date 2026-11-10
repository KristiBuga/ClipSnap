using System;using System.Drawing;using System.Drawing.Drawing2D;using System.Collections.Generic;using System.Windows.Forms;
partial class StreamSegmentView {
 string liveCutoutKey;bool liveCutout;
 internal Rectangle[] LiveCards{get{return new[]{leftCard,rightCard,footer};}}
 internal Label[] LiveHeadings{get{return new[]{heading,subtitle};}}
 internal void SetLiveCutout(bool enabled){string key=enabled?ClientSize+":"+leftCard+":"+rightCard+":"+footer:"off";if(liveCutoutKey==key)return;liveCutoutKey=key;liveCutout=enabled;var old=Region;if(enabled){var region=new Region();region.MakeEmpty();foreach(var r in LiveCards)region.Union(r);Region=region;}else Region=null;if(old!=null)old.Dispose();heading.Visible=subtitle.Visible=!enabled;Invalidate();}
}
partial class ClipSnap {
 string streamSurfaceRegionKey;
 void SetStreamLiveCutout(bool enabled){enabled=enabled&&streamMode&&streamView!=null;string key=enabled?streamView.Bounds+":"+streamSurface.ClientSize+":"+streamJobsLabel.Bounds+":"+streamQueueButton.Bounds:"off";if(streamSurfaceRegionKey==key)return;streamSurfaceRegionKey=key;if(streamView!=null)streamView.SetLiveCutout(enabled);var old=streamSurface.Region;if(enabled){var region=new Region();region.MakeEmpty();foreach(var r in streamView.LiveCards){var translated=r;translated.Offset(streamView.Location);region.Union(translated);}region.Union(streamJobsLabel.Bounds);region.Union(streamQueueButton.Bounds);streamSurface.Region=region;}else streamSurface.Region=null;if(old!=null)old.Dispose();streamSurface.Invalidate();}
 void AddStreamLiveMasks(List<Rectangle> regions){regions.Add(new Rectangle(0,0,ClientSize.Width,80));if(streamView==null)return;Point origin=StreamPalette.Origin(streamView);foreach(var r in streamView.LiveCards){var translated=r;translated.Offset(origin);regions.Add(translated);}foreach(Control c in new Control[]{streamJobsLabel,streamQueueButton}){var r=c.Bounds;r.Offset(streamSurface.Location);regions.Add(r);}}
 void DrawStreamLiveHeadings(Graphics graphics){if(streamView==null)return;Point origin=StreamPalette.Origin(streamView);foreach(var label in streamView.LiveHeadings)using(var image=WallpaperText(label,false))graphics.DrawImageUnscaled(image,origin.X+label.Left,origin.Y+label.Top);}
 string StreamLiveSceneKey{get{return streamMode&&streamView!=null?"stream:"+streamView.Bounds+":"+streamJobsLabel.Bounds+":"+streamQueueButton.Bounds:"home";}}
}
