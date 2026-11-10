using System;
using System.Runtime.InteropServices;

static class GlNative {
 [StructLayout(LayoutKind.Sequential)]public struct PixelFormat{public ushort Size,Version;public uint Flags;public byte Type,ColorBits,RedBits,RedShift,GreenBits,GreenShift,BlueBits,BlueShift,AlphaBits,AlphaShift,AccumBits,AccumRedBits,AccumGreenBits,AccumBlueBits,AccumAlphaBits,DepthBits,StencilBits,AuxBuffers,LayerType,Reserved;public uint LayerMask,VisibleMask,DamageMask;}
 [DllImport("user32.dll")]public static extern IntPtr GetDC(IntPtr window);
 [DllImport("user32.dll")]public static extern int ReleaseDC(IntPtr window,IntPtr dc);
 [DllImport("gdi32.dll")]public static extern int ChoosePixelFormat(IntPtr dc,ref PixelFormat format);
 [DllImport("gdi32.dll")]public static extern bool SetPixelFormat(IntPtr dc,int index,ref PixelFormat format);
 [DllImport("gdi32.dll")]public static extern bool SwapBuffers(IntPtr dc);
 [DllImport("dwmapi.dll")]public static extern int DwmFlush();
 [DllImport("opengl32.dll")]public static extern IntPtr wglCreateContext(IntPtr dc);
 [DllImport("opengl32.dll")]public static extern bool wglMakeCurrent(IntPtr dc,IntPtr context);
 [DllImport("opengl32.dll")]public static extern bool wglDeleteContext(IntPtr context);
 [DllImport("opengl32.dll")]public static extern IntPtr wglGetProcAddress(string name);
 [UnmanagedFunctionPointer(CallingConvention.StdCall)]public delegate int SwapInterval(int interval);
 [DllImport("opengl32.dll")]public static extern IntPtr glGetString(uint name);
 [DllImport("opengl32.dll")]public static extern void glViewport(int x,int y,int width,int height);
 [DllImport("opengl32.dll")]public static extern void glMatrixMode(uint mode);
 [DllImport("opengl32.dll")]public static extern void glLoadIdentity();
 [DllImport("opengl32.dll")]public static extern void glOrtho(double left,double right,double bottom,double top,double near,double far);
 [DllImport("opengl32.dll")]public static extern void glClearColor(float r,float g,float b,float a);
 [DllImport("opengl32.dll")]public static extern void glClear(uint mask);
 [DllImport("opengl32.dll")]public static extern void glEnable(uint cap);
 [DllImport("opengl32.dll")]public static extern void glDisable(uint cap);
 [DllImport("opengl32.dll")]public static extern void glBlendFunc(uint source,uint destination);
 [DllImport("opengl32.dll")]public static extern void glColor4f(float r,float g,float b,float a);
 [DllImport("opengl32.dll")]public static extern void glBegin(uint mode);
 [DllImport("opengl32.dll")]public static extern void glEnd();
 [DllImport("opengl32.dll")]public static extern void glVertex2f(float x,float y);
 [DllImport("opengl32.dll")]public static extern void glTexCoord2f(float x,float y);
 [DllImport("opengl32.dll")]public static extern void glGenTextures(int count,out uint texture);
 [DllImport("opengl32.dll")]public static extern void glDeleteTextures(int count,ref uint texture);
 [DllImport("opengl32.dll")]public static extern void glBindTexture(uint target,uint texture);
 [DllImport("opengl32.dll")]public static extern void glTexParameteri(uint target,uint name,int value);
 [DllImport("opengl32.dll")]public static extern void glTexImage2D(uint target,int level,int internalFormat,int width,int height,int border,uint format,uint type,IntPtr data);
 [DllImport("opengl32.dll")]public static extern void glReadPixels(int x,int y,int width,int height,uint format,uint type,IntPtr data);
 [DllImport("opengl32.dll")]public static extern uint glGetError();
}
