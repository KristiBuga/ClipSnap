using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

class LinkInput : GlassTextBox {
 public LinkInput(){Multiline=false;WordWrap=false;AutoSize=true;}
 public event EventHandler Pasted;
 public bool CenterVertically;
 [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]struct EditRectangle{public int Left,Top,Right,Bottom;}
 [System.Runtime.InteropServices.DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr window,int message,IntPtr w,ref EditRectangle rect);
 void CenterText(){if(!CenterVertically||!Multiline||!IsHandleCreated||ClientSize.Height<1)return;int lines=Math.Min(Math.Max(1,Lines.Length),Math.Max(1,ClientSize.Height/Math.Max(1,Font.Height)));int top=Math.Max(0,(ClientSize.Height-lines*Font.Height)/2);var r=new EditRectangle{Left=0,Top=top,Right=ClientSize.Width,Bottom=ClientSize.Height};SendMessage(Handle,0xB4,IntPtr.Zero,ref r);Invalidate();}
 protected override void OnResize(EventArgs e){base.OnResize(e);CenterText();}
 protected override void OnFontChanged(EventArgs e){base.OnFontChanged(e);CenterText();}
 protected override void OnTextChanged(EventArgs e){base.OnTextChanged(e);CenterText();}
 protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);CenterText();}
 public static string CleanPaste(string text){
  string[] lines=(text??"").Replace("\r\n","\n").Replace('\r','\n').Split('\n');
  for(int i=0;i<lines.Length;i++){
   string value=lines[i].Trim();
   string previous;
   do{previous=value;value=Regex.Replace(value,@"^https?://(?:(?:www|m|vm|vt|clips)\.)?(?:tiktok\.com|twitch\.tv)/(?=https?://)","",RegexOptions.IgnoreCase);}while(value!=previous);
   lines[i]=value;
  }
  return String.Join(Environment.NewLine,lines).Trim();
 }
 public void ReplaceFromClipboard(){if(Clipboard.ContainsText())ApplyPaste(Clipboard.GetText());}
 public void ApplyPaste(string text){string value=CleanPaste(text);if(String.IsNullOrWhiteSpace(value))return;Text=value;SelectionStart=0;SelectionLength=0;ScrollToCaret();if(Pasted!=null)Pasted(this,EventArgs.Empty);}
 protected override void WndProc(ref Message m){if(m.Msg==0x302){try{ReplaceFromClipboard();}catch(System.Runtime.InteropServices.ExternalException){}return;}base.WndProc(ref m);}
}
