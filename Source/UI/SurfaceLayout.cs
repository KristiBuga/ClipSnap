using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

partial class ClipSnap {
 void LayoutStreamPage(){if(streamSurface==null)return;int w=streamSurface.Width,h=streamSurface.Height;if(streamView!=null)streamView.SetBounds(30,16,Math.Max(900,w-60),Math.Max(728,h-76));if(streamJobsLabel!=null)streamJobsLabel.SetBounds(40,h-42,Math.Max(400,w-300),28);if(streamQueueButton!=null)streamQueueButton.SetBounds(w-240,h-46,200,34);}

 readonly Dictionary<ListView,string> glassListKeys=new Dictionary<ListView,string>();bool glassListsRegistered;
 void MatchInputSurfaces(){foreach(var field in new TextBox[]{links,folder}){var glass=field as GlassTextBox;if(glass!=null)glass.MatchSurface(field.Bounds+":"+ClientSize+":"+backdropRevision+":"+themeBlend.ToString("F3",System.Globalization.CultureInfo.InvariantCulture));}RefreshGlassListBackgrounds();}
 void RefreshGlassListBackgrounds(){if(themeTimer!=null&&themeTimer.Enabled)return;if(!glassListsRegistered){glassListsRegistered=true;Disposed+=delegate{foreach(var view in new[]{list,historyList})if(view.BackgroundImage!=null)view.BackgroundImage.Dispose();};}foreach(var view in new[]{list,historyList}){if(!view.IsHandleCreated||view.Width<1||view.Height<1)continue;string key=view.Bounds.ToString()+":"+backdropRevision+":"+themeBlend.ToString("F2",System.Globalization.CultureInfo.InvariantCulture);string oldKey;if(glassListKeys.TryGetValue(view,out oldKey)&&oldKey==key)continue;var image=new Bitmap(view.Width,view.Height);using(var g=Graphics.FromImage(image))BackdropPaint.Behind(view,g);var old=view.BackgroundImage;view.BackgroundImageTiled=false;view.BackgroundImage=image;glassListKeys[view]=key;if(old!=null)old.Dispose();}}
}
