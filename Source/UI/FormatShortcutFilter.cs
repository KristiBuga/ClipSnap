using System;
using System.Windows.Forms;

// Handle editor shortcuts before a focused child control processes them.
sealed class FormatShortcutFilter : IMessageFilter {
 readonly ClipSnap owner;
 public FormatShortcutFilter(ClipSnap form){owner=form;}
 public bool PreFilterMessage(ref Message message){return Route(ref message,Control.ModifierKeys);}
 internal bool Route(ref Message message,Keys modifiers){
  bool down=message.Msg==0x100||message.Msg==0x104,up=message.Msg==0x101||message.Msg==0x105;
  if(!down&&!up)return false;
  Control target=Control.FromChildHandle(message.HWnd);if(target==null||target.FindForm()!=owner)return false;
  Keys key=(Keys)(message.WParam.ToInt64()&0xffff);int scan=(int)((message.LParam.ToInt64()>>16)&0xff);
  if(key==Keys.Menu||key==Keys.LMenu||key==Keys.RMenu){
   if(up){owner.HandleAlignmentModifier(false);return false;}
   if((modifiers&Keys.Control)!=0)return false; // AltGr is used for text input.
   return owner.HandleAlignmentModifier(true);
  }
  if(up)return false;
  // The physical Z key also works after switching between Russian and English.
  if(scan==0x2c)key=Keys.Z;
  bool repeat=(message.LParam.ToInt64()&(1L<<30))!=0;
  return owner.HandleFormatShortcut(key|modifiers,repeat);
 }
}
