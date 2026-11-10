using System;
using System.Collections.Generic;
using System.Drawing;
using System.Web.Script.Serialization;
using System.Windows.Forms;

partial class ClipSnap {
 readonly List<string> formatUndo=new List<string>(),formatRedo=new List<string>();
 string lastFormatEdit;bool restoringFormatEdit,formatGesture,formatGestureRecorded;AccentButton undoFormatButton,redoFormatButton;
 OutputOptions CaptureOutputOptions(){return new OutputOptions{Layout=outputLayout.Copy(),Shape=outputShape,Fit=outputFit,Blur=outputBlur,BlurStrength=outputBlurStrength,Darkness=outputDarkness,Zoom=outputZoom,OffsetX=outputOffsetX,OffsetY=outputOffsetY,Quality=selectedQuality};}
 string FormatEditSnapshot(){return new JavaScriptSerializer().Serialize(CaptureOutputOptions());}
 internal bool HandleFormatShortcut(Keys keys,bool repeat){if(!formatOpen||(keys&Keys.Control)==0||(keys&Keys.Alt)!=0)return false;Keys code=keys&Keys.KeyCode;bool shift=(keys&Keys.Shift)!=0;if(code!=Keys.Z&&!(code==Keys.Y&&!shift))return false;if(!repeat)UndoFormatEdit(code==Keys.Y||shift);return true;}
 void InitFormatEditHistory(){
  Deactivate+=delegate{HandleAlignmentModifier(false);};FormClosing+=delegate{HandleAlignmentModifier(false);EndFormatGesture();};
  var shortcutFilter=new FormatShortcutFilter(this);Application.AddMessageFilter(shortcutFilter);Disposed+=delegate{Application.RemoveMessageFilter(shortcutFilter);};
  undoFormatButton=new AccentButton{Text="Отменить · Ctrl+Z",Bounds=new Rectangle(550,754,180,32),Enabled=false,Light=true,Font=new Font("Segoe UI",9)};redoFormatButton=new AccentButton{Text="Вернуть · Ctrl+Y",Bounds=new Rectangle(742,754,180,32),Enabled=false,Light=true,Font=new Font("Segoe UI",9)};
  undoFormatButton.Click+=delegate{UndoFormatEdit(false);};redoFormatButton.Click+=delegate{UndoFormatEdit(true);};formatSurface.Controls.Add(undoFormatButton);formatSurface.Controls.Add(redoFormatButton);
  foreach(Control control in new Control[]{blurSlider,darknessSlider,splitHeightSlider,regionSelector,formatPreview}){
   control.MouseDown+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left){formatGesture=true;formatGestureRecorded=false;formatPreview.Interactive=true;}};
   control.MouseUp+=delegate{EndFormatGesture();};control.MouseCaptureChanged+=delegate(object sender,EventArgs e){if(!((Control)sender).Capture)EndFormatGesture();};
  }
 }
 void EndFormatGesture(){if(formatGesture&&formatGestureRecorded)lastFormatEdit=FormatEditSnapshot();formatGesture=false;formatGestureRecorded=false;if(formatPreview!=null&&formatPreview.Interactive){formatPreview.Interactive=false;formatPreview.Invalidate();}FlushFormatSave();}
 void ResetFormatEditHistory(){formatUndo.Clear();formatRedo.Clear();lastFormatEdit=FormatEditSnapshot();EndFormatGesture();UpdateFormatEditButtons();}
 void UpdateFormatEditButtons(){if(undoFormatButton==null)return;undoFormatButton.Enabled=formatUndo.Count>0;redoFormatButton.Enabled=formatRedo.Count>0;}
 void TrackFormatEdit(){if(restoringFormatEdit||(formatGesture&&formatGestureRecorded))return;string current=FormatEditSnapshot();if(!formatOpen){ResetFormatEditHistory();return;}if(lastFormatEdit==null){lastFormatEdit=current;return;}if(current==lastFormatEdit)return;if(!formatGesture||!formatGestureRecorded){formatUndo.Add(lastFormatEdit);if(formatUndo.Count>100)formatUndo.RemoveAt(0);formatRedo.Clear();formatGestureRecorded=formatGesture;}lastFormatEdit=current;UpdateFormatEditButtons();}
 void UndoFormatEdit(bool redo){if(!formatOpen)return;var source=redo?formatRedo:formatUndo;var destination=redo?formatUndo:formatRedo;if(source.Count==0)return;
  foreach(Control control in new Control[]{blurSlider,darknessSlider,splitHeightSlider,regionSelector,formatPreview})control.Capture=false;EndFormatGesture();
  string snapshot=source[source.Count-1];var options=new JavaScriptSerializer().Deserialize<OutputOptions>(snapshot);destination.Add(FormatEditSnapshot());source.RemoveAt(source.Count-1);
  restoringFormatEdit=true;try{outputLayout=(options.Layout??new SplitLayout()).Copy();outputShape=options.Shape;outputFit=options.Fit;outputBlur=options.Blur;outputBlurStrength=options.BlurStrength??20;outputDarkness=options.Darkness??0;outputZoom=options.Zoom??100;outputOffsetX=options.OffsetX;outputOffsetY=options.OffsetY;if(options.Quality.HasValue)SelectQuality(options.Quality.Value);UpdateFormatUi();SaveOutputFormat();lastFormatEdit=FormatEditSnapshot();}finally{restoringFormatEdit=false;UpdateFormatEditButtons();}
 }
}
