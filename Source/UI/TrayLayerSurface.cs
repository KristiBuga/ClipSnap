using System;using System.ComponentModel;using System.Drawing;using System.Drawing.Imaging;using System.Runtime.InteropServices;
sealed class TrayLayerSurface:IDisposable {
 [StructLayout(LayoutKind.Sequential)]struct Header{public uint Size;public int Width,Height;public ushort Planes,Bits;public uint Compression,ImageSize;public int X,Y;public uint Used,Important;}
 [StructLayout(LayoutKind.Sequential)]struct Info{public Header Header;public uint Color;}
 [StructLayout(LayoutKind.Sequential)]struct XY{public int X,Y;public XY(int x,int y){X=x;Y=y;}}
 [StructLayout(LayoutKind.Sequential)]struct WH{public int W,H;public WH(int w,int h){W=w;H=h;}}
 [StructLayout(LayoutKind.Sequential,Pack=1)]struct Blend{public byte Operation,Flags,Alpha,Format;}
 [DllImport("gdi32.dll")]static extern IntPtr CreateCompatibleDC(IntPtr dc);
 [DllImport("gdi32.dll")]static extern IntPtr CreateDIBSection(IntPtr dc,ref Info info,uint usage,out IntPtr bits,IntPtr section,uint offset);
 [DllImport("gdi32.dll")]static extern IntPtr SelectObject(IntPtr dc,IntPtr item);
 [DllImport("gdi32.dll")]static extern bool DeleteObject(IntPtr item);
 [DllImport("gdi32.dll")]static extern bool DeleteDC(IntPtr dc);
 [DllImport("user32.dll",SetLastError=true)]static extern bool UpdateLayeredWindow(IntPtr window,IntPtr screen,ref XY destination,ref WH size,IntPtr source,ref XY origin,uint key,ref Blend blend,uint flags);
 IntPtr dc,bitmap,previous,bits;int width,height;public int Presentations{get;private set;}
 public TrayLayerSurface(Bitmap image){width=image.Width;height=image.Height;dc=CreateCompatibleDC(IntPtr.Zero);var info=new Info{Header=new Header{Size=(uint)Marshal.SizeOf(typeof(Header)),Width=width,Height=-height,Planes=1,Bits=32}};bitmap=CreateDIBSection(dc,ref info,0,out bits,IntPtr.Zero,0);if(dc==IntPtr.Zero||bitmap==IntPtr.Zero){Dispose();throw new Win32Exception();}previous=SelectObject(dc,bitmap);Upload(image);}
 public void Upload(Bitmap image){var data=image.LockBits(new Rectangle(0,0,width,height),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);try{var row=new byte[width*4];for(int y=0;y<height;y++){Marshal.Copy(IntPtr.Add(data.Scan0,y*data.Stride),row,0,row.Length);Marshal.Copy(row,0,IntPtr.Add(bits,y*width*4),row.Length);}}finally{image.UnlockBits(data);}}
 public void Present(IntPtr window,int x,int y){var dest=new XY(x,y);var size=new WH(width,height);var origin=new XY(0,0);var blend=new Blend{Alpha=255,Format=1};if(!UpdateLayeredWindow(window,IntPtr.Zero,ref dest,ref size,dc,ref origin,0,ref blend,2))throw new Win32Exception(Marshal.GetLastWin32Error());Presentations++;}
 public void Dispose(){if(dc!=IntPtr.Zero&&previous!=IntPtr.Zero)SelectObject(dc,previous);if(bitmap!=IntPtr.Zero)DeleteObject(bitmap);if(dc!=IntPtr.Zero)DeleteDC(dc);dc=bitmap=previous=bits=IntPtr.Zero;}
}
