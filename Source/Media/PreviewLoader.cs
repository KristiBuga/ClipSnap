using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Collections.Generic;
using System.Runtime.InteropServices;

static class PreviewLoader {
 public static Bitmap Download(string url,Dictionary<string,string> headers){
  var request=(HttpWebRequest)WebRequest.Create(url);request.Timeout=10000;request.ReadWriteTimeout=10000;
  request.AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate;
  request.UserAgent="Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/130.0.0.0 Safari/537.36";
  request.Accept="image/jpeg,image/png,image/*;q=0.8";
  foreach(var pair in headers){try{if(pair.Key.Equals("User-Agent",StringComparison.OrdinalIgnoreCase))request.UserAgent=pair.Value;else if(pair.Key.Equals("Referer",StringComparison.OrdinalIgnoreCase))request.Referer=pair.Value;else if(!WebHeaderCollection.IsRestricted(pair.Key))request.Headers[pair.Key]=pair.Value;}catch(ArgumentException){}}
  using(var response=request.GetResponse())using(var input=response.GetResponseStream())using(var memory=new MemoryStream()){
   var buffer=new byte[16384];int n;while((n=input.Read(buffer,0,buffer.Length))>0){if(memory.Length+n>12*1024*1024)throw new IOException("Image too large");memory.Write(buffer,0,n);}memory.Position=0;using(var image=Image.FromStream(memory))return new Bitmap(image);
  }
 }
 [StructLayout(LayoutKind.Sequential)] struct SIZE {public int cx,cy;public SIZE(int x,int y){cx=x;cy=y;}}
 [ComImport,Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
 interface IImageFactory {[PreserveSig]int GetImage(SIZE size,uint flags,out IntPtr bitmap);}
 [DllImport("shell32.dll",CharSet=CharSet.Unicode,PreserveSig=true)]static extern int SHCreateItemFromParsingName(string path,IntPtr context,ref Guid iid,[MarshalAs(UnmanagedType.Interface)]out IImageFactory factory);
 [DllImport("gdi32.dll")]static extern bool DeleteObject(IntPtr obj);
 public static Bitmap FromVideo(string path){IImageFactory factory=null;IntPtr handle=IntPtr.Zero;try{Guid id=typeof(IImageFactory).GUID;Marshal.ThrowExceptionForHR(SHCreateItemFromParsingName(path,IntPtr.Zero,ref id,out factory));Marshal.ThrowExceptionForHR(factory.GetImage(new SIZE(640,360),9,out handle));using(var image=Image.FromHbitmap(handle))return new Bitmap(image);}finally{if(handle!=IntPtr.Zero)DeleteObject(handle);if(factory!=null)Marshal.ReleaseComObject(factory);}}
}
