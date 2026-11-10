using System;using System.Runtime.InteropServices;using System.Threading;using Microsoft.Win32.SafeHandles;
sealed class TrayFrameWait:IDisposable {
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern IntPtr CreateWaitableTimerEx(IntPtr attributes,string name,uint flags,uint access);
 [DllImport("kernel32.dll",SetLastError=true)]static extern bool SetWaitableTimer(IntPtr timer,ref long due,int period,IntPtr callback,IntPtr argument,bool resume);
 [DllImport("kernel32.dll")]static extern uint WaitForSingleObject(IntPtr handle,uint milliseconds);
 SafeWaitHandle timer;public bool HighResolution{get;private set;}
 public TrayFrameWait(){var handle=CreateWaitableTimerEx(IntPtr.Zero,null,2,0x00100002);HighResolution=handle!=IntPtr.Zero;if(handle==IntPtr.Zero)handle=CreateWaitableTimerEx(IntPtr.Zero,null,0,0x00100002);if(handle!=IntPtr.Zero)timer=new SafeWaitHandle(handle,true);}
 public void Wait(double milliseconds){if(milliseconds<=0)return;if(timer==null){Thread.Sleep(Math.Max(1,(int)Math.Ceiling(milliseconds)));return;}long due=-(long)Math.Max(1,Math.Ceiling(milliseconds*10000));if(SetWaitableTimer(timer.DangerousGetHandle(),ref due,0,IntPtr.Zero,IntPtr.Zero,false))WaitForSingleObject(timer.DangerousGetHandle(),100);else Thread.Sleep(1);}
 public void Dispose(){if(timer!=null){timer.Dispose();timer=null;}}
}
