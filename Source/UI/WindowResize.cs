using System;using System.Runtime.InteropServices;using System.Windows.Forms;
partial class ClipSnap {
 [StructLayout(LayoutKind.Sequential)]struct WindowPosition {public IntPtr Window,After;public int X,Y,W,H;public uint Flags;}
 [DllImport("user32.dll")]static extern bool RedrawWindow(IntPtr window,IntPtr rectangle,IntPtr region,uint flags);
 void PrepareWindowResize(ref Message message){if(message.Msg!=0x46||message.LParam==IntPtr.Zero||!modernUiReady||IsDisposed)return;var p=(WindowPosition)Marshal.PtrToStructure(message.LParam,typeof(WindowPosition));if((p.Flags&1)!=0||p.W<=0||p.H<=0||p.W==Width&&p.H==Height)return;p.Flags|=0x100;Marshal.StructureToPtr(p,message.LParam,false);SuspendLiveForResize();}
}
