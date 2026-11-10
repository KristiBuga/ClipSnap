using System;
using System.Drawing;
using System.Windows.Forms;

partial class ClipSnap {
 void ExpandFormatEditor(){LayoutFormatEditor();}
 void RestoreEditorWindow(){}
 void LayoutFormatEditor(){if(formatSurface==null)return;formatSurface.SetBounds(0,80,ClientSize.Width,Math.Max(600,ClientSize.Height-80));formatSurface.BackgroundImageLayout=ImageLayout.Stretch;int w=formatSurface.Width,h=formatSurface.Height;int previewX=510,previewHeight=Math.Max(260,h-320);formatPreview.SetBounds(previewX,160,Math.Max(320,w-previewX-50),previewHeight);foreach(Control c in formatSurface.Controls){if(c is Label&&(c.Text=="Формат клипов"||c.Text=="Настройки новых клипов Twitch")){c.Left=140;c.Width=Math.Max(500,w-280);}if(c is Label&&c.Text=="Как будет выглядеть клип")c.SetBounds(previewX,formatPreview.Bottom+8,formatPreview.Width,26);}undoFormatButton.SetBounds(previewX+Math.Max(0,formatPreview.Width-380),formatPreview.Bottom+44,180,32);redoFormatButton.SetBounds(undoFormatButton.Right+12,undoFormatButton.Top,180,32);LayoutCropPlayback();}
}
