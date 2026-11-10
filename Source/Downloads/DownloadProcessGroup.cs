using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

sealed class DownloadProcessGroup : IDisposable {
 readonly Process process;readonly int id;readonly object sync=new object();IntPtr job;bool assigned;
 [StructLayout(LayoutKind.Sequential)] struct Basic {public long ProcessTime,JobTime;public uint Flags;public UIntPtr MinWorking,MaxWorking;public uint ActiveLimit;public UIntPtr Affinity;public uint Priority,Scheduling;}
 [StructLayout(LayoutKind.Sequential)] struct Counters {public ulong ReadOps,WriteOps,OtherOps,ReadBytes,WriteBytes,OtherBytes;}
 [StructLayout(LayoutKind.Sequential)] struct Extended {public Basic Limits;public Counters Io;public UIntPtr ProcessMemory,JobMemory,PeakProcessMemory,PeakJobMemory;}
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode)]static extern IntPtr CreateJobObject(IntPtr attributes,string name);
 [DllImport("kernel32.dll")]static extern bool SetInformationJobObject(IntPtr job,int infoClass,ref Extended info,uint length);
 [DllImport("kernel32.dll")]static extern bool AssignProcessToJobObject(IntPtr job,IntPtr process);
 [DllImport("kernel32.dll")]static extern bool TerminateJobObject(IntPtr job,uint code);
 [DllImport("kernel32.dll")]static extern bool CloseHandle(IntPtr handle);
 public DownloadProcessGroup(Process p){process=p;id=p.Id;job=CreateJobObject(IntPtr.Zero,null);if(job!=IntPtr.Zero){var info=new Extended();info.Limits.Flags=0x2000;assigned=SetInformationJobObject(job,9,ref info,(uint)Marshal.SizeOf(typeof(Extended)))&&AssignProcessToJobObject(job,p.Handle);if(!assigned){CloseHandle(job);job=IntPtr.Zero;}}}
 public void Stop(){lock(sync){if(assigned&&job!=IntPtr.Zero){TerminateJobObject(job,1);return;}}try{if(process.HasExited)return;using(var killer=Process.Start(new ProcessStartInfo("taskkill.exe","/PID "+id+" /T /F"){CreateNoWindow=true,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true})){killer.WaitForExit(5000);}}catch{try{process.Kill();}catch{}}}
 public void Dispose(){lock(sync){if(job!=IntPtr.Zero){CloseHandle(job);job=IntPtr.Zero;assigned=false;}}}
}
