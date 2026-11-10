using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

class ClipListView : ListView {
 public void PaintHeaderSurface(Graphics graphics,Rectangle bounds){if(BackgroundImage!=null)graphics.DrawImage(BackgroundImage,bounds,bounds,GraphicsUnit.Pixel);else using(var brush=new SolidBrush(BackColor))graphics.FillRectangle(brush,bounds);}
 public Color HeaderFill=Color.FromArgb(39,28,61);HeaderTail headerTail;
 bool hiding;
 int wheelRemainder;
 public ClipListView(){DoubleBuffered=true;SetStyle(ControlStyles.ResizeRedraw,true);}
 [DllImport("user32.dll")]static extern bool ShowScrollBar(IntPtr handle,int bar,bool show);
 [DllImport("user32.dll")]static extern int GetWindowLong(IntPtr handle,int index);
 [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr handle,int message,IntPtr wParam,IntPtr lParam);
 [DllImport("user32.dll")]static extern bool InvalidateRect(IntPtr handle,IntPtr rect,bool erase);
 void RefreshHeaderSurface(){if(!IsHandleCreated)return;var header=SendMessage(Handle,0x101F,IntPtr.Zero,IntPtr.Zero);if(header!=IntPtr.Zero)InvalidateRect(header,IntPtr.Zero,false);}
 protected override void OnBackgroundImageChanged(EventArgs e){base.OnBackgroundImageChanged(e);RefreshHeaderSurface();Invalidate();}
 protected override void OnResize(EventArgs e){base.OnResize(e);RefreshHeaderSurface();}
 protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);var header=SendMessage(Handle,0x101F,IntPtr.Zero,IntPtr.Zero);if(header!=IntPtr.Zero){headerTail=new HeaderTail(this);headerTail.AssignHandle(header);}HideBars();}
 protected override void OnHandleDestroyed(EventArgs e){if(headerTail!=null){headerTail.ReleaseHandle();headerTail=null;}base.OnHandleDestroyed(e);}
 class HeaderTail : NativeWindow {
  readonly ClipListView owner;public HeaderTail(ClipListView view){owner=view;}
  [StructLayout(LayoutKind.Sequential)]struct Rect{public int Left,Top,Right,Bottom;}
  [DllImport("user32.dll")]static extern bool GetClientRect(IntPtr handle,out Rect rect);
  void FillTail(Graphics graphics){Rect rect;GetClientRect(Handle,out rect);int left=0;foreach(ColumnHeader column in owner.Columns)left+=column.Width;if(left>=rect.Right)return;owner.PaintHeaderSurface(graphics,new Rectangle(left,0,rect.Right-left,rect.Bottom));}
  protected override void WndProc(ref Message message){base.WndProc(ref message);if(message.Msg==0xF){using(var g=Graphics.FromHwnd(Handle))FillTail(g);}else if(message.Msg==0x318&&message.WParam!=IntPtr.Zero){using(var g=Graphics.FromHdc(message.WParam))FillTail(g);}}
 }
 void HideBars(){if(hiding||!IsHandleCreated||(GetWindowLong(Handle,-16)&0x300000)==0)return;hiding=true;try{ShowScrollBar(Handle,3,false);}finally{hiding=false;}}
 // Native background images move with the rows. Restore the exposed space
 // from the stationary panel surface after scrolling, without touching text.
 void PaintEmptySurface(Graphics graphics){if(BackgroundImage==null||View!=View.Details)return;var state=graphics.Save();try{using(var empty=new Region(ClientRectangle)){var header=SendMessage(Handle,0x101F,IntPtr.Zero,IntPtr.Zero);NativeRect headerRect;if(header!=IntPtr.Zero&&GetClientRect(header,out headerRect))empty.Exclude(new Rectangle(0,0,headerRect.Right,headerRect.Bottom));int start=TopItem==null?0:TopItem.Index;for(int i=start;i<Items.Count;i++){var bounds=Items[i].Bounds;if(bounds.Top>=ClientSize.Height)break;empty.Exclude(bounds);}graphics.SetClip(empty,System.Drawing.Drawing2D.CombineMode.Intersect);graphics.DrawImage(BackgroundImage,ClientRectangle,ClientRectangle,GraphicsUnit.Pixel);}}finally{graphics.Restore(state);}}
 [StructLayout(LayoutKind.Sequential)]struct NativeRect{public int Left,Top,Right,Bottom;}
 [DllImport("user32.dll")]static extern bool GetClientRect(IntPtr handle,out NativeRect rect);
 protected override void WndProc(ref Message message){
  if(message.Msg==0x20A){wheelRemainder+=(short)((message.WParam.ToInt64()>>16)&0xffff);int notches=wheelRemainder/120;wheelRemainder%=120;if(notches!=0){int lines=SystemInformation.MouseWheelScrollLines;if(lines<0)lines=Math.Max(1,ClientSize.Height/Math.Max(1,Font.Height+4)-1);int pixels=-notches*lines*(Font.Height+4);SendMessage(Handle,0x1014,IntPtr.Zero,new IntPtr(pixels));}message.Result=IntPtr.Zero;HideBars();return;}
  // Native list operations (including EnsureVisible and themed painting) can
  // restore scrollbar styles. Hide only when a bar actually reappears.
  base.WndProc(ref message);HideBars();
  if(message.Msg==0xF&&IsHandleCreated){using(var g=Graphics.FromHwnd(Handle))PaintEmptySurface(g);}else if(message.Msg==0x318&&message.WParam!=IntPtr.Zero){using(var g=Graphics.FromHdc(message.WParam))PaintEmptySurface(g);}else if(message.Msg==0x1013||message.Msg==0x1014||message.Msg==0x115)Invalidate();
 }
}
