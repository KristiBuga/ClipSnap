using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

class CueTextBox : TextBox {
 string cue="";
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern IntPtr SendMessage(IntPtr window,int message,IntPtr parameter,string text);
 public string Cue{get{return cue;}set{cue=value??"";ApplyCue();}}
 void ApplyCue(){if(IsHandleCreated)SendMessage(Handle,0x1501,(IntPtr)1,cue);}
 protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);ApplyCue();}
}
