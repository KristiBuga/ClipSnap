using System;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using System.Windows.Forms;

static class SegmentTools {
 public static bool ValidVod(string value){Uri u;if(!Uri.TryCreate(value,UriKind.Absolute,out u)||u.Scheme!="https"||!u.IsDefaultPort||u.UserInfo.Length!=0)return false;string host=u.DnsSafeHost.ToLowerInvariant();return (host=="twitch.tv"||host=="www.twitch.tv"||host=="m.twitch.tv")&&Regex.IsMatch(u.AbsolutePath,@"^/videos/[0-9]+/?$");}
 public static bool TryTime(string value,out int seconds){seconds=0;string[] parts=(value??"").Trim().Replace('-',':').Split(':');if(parts.Length!=2&&parts.Length!=3)return false;int[] numbers=new int[parts.Length];for(int i=0;i<parts.Length;i++)if(!Regex.IsMatch(parts[i],@"^\d+$")||!Int32.TryParse(parts[i],out numbers[i]))return false;if(numbers[parts.Length-1]>59||(parts.Length==3&&numbers[1]>59))return false;try{seconds=parts.Length==2?checked(numbers[0]*60+numbers[1]):checked(numbers[0]*3600+numbers[1]*60+numbers[2]);return true;}catch(OverflowException){return false;}}
 public static string Clock(int seconds){return (seconds/3600).ToString("00")+":"+(seconds/60%60).ToString("00")+":"+(seconds%60).ToString("00");}
 public static string RangeLabel(int start,int end){return Clock(start)+"–"+Clock(end);}
 public static string RangeArgument(int start,int end){if(start<0||end<=start)throw new ArgumentException("Конец должен быть позже начала.");return "*"+start+"-"+end;}
 public static string ValidateRange(int start,int end,double duration){if(start<0||end<=start)return "Конец должен быть позже начала.";if(Double.IsNaN(duration)||Double.IsInfinity(duration)||duration<=0)return "Не удалось определить длительность записи.";if(start>=duration)return "Начало находится за пределами записи.";if(end>duration)return "Конец выходит за длительность записи ("+Clock((int)Math.Floor(duration))+").";return null;}
 public static string Filter(int quality){if(quality==0)return "best[ext=mp4]/best";int height=new int[]{0,1080,720,480}[quality];return "best[height<="+height+"][ext=mp4]/best[height<="+height+"]";}
 public static string Suffix(int start,int end){return " ["+RangeLabel(start,end).Replace(':','-')+"]";}
 public static void AddCutArguments(List<string> args,int start,int end,string ffmpegDirectory){args.AddRange(new string[]{"--ffmpeg-location",ffmpegDirectory,"--download-sections",RangeArgument(start,end),"--force-keyframes-at-cuts","--no-continue"});}
}

partial class ClipSnap {
 Button streamButton,streamQueueButton;
 public bool CanQueueDownloads{get{return !updating;}}
 public static string ArgumentQuote(string value){return Quote(value);}
 Label streamJobsLabel;Panel streamSurface;StreamSegmentView streamView;AccentButton clipsModeButton;bool streamMode;
 Dictionary<Control,bool> clipVisibility=new Dictionary<Control,bool>();
 void InitStreamSegments(){
  foreach(Control control in Controls)if(control is Label&&control.Text=="ClipSnap")control.Width=200;
  streamButton=ButtonAt("Вырезка со стрима",300,23,160,delegate{ShowStreamMode();});streamButton.BringToFront();
  clipsModeButton=(AccentButton)ButtonAt("Клипы",468,23,134,delegate{ShowClipMode();});clipsModeButton.Visible=false;
  streamSurface=new BackdropPanel{Bounds=new Rectangle(0,80,980,790),BackColor=Color.FromArgb(18,14,30),Visible=false};Controls.Add(streamSurface);
  streamJobsLabel=new Label{BackColor=Color.Transparent,Bounds=new Rectangle(140,650,700,32),ForeColor=Color.FromArgb(193,169,225),Text="Фоновых загрузок нет"};streamSurface.Controls.Add(streamJobsLabel);var openQueue=new AccentButton{Text="Открыть очередь",Bounds=new Rectangle(140,696,240,36)};openQueue.Click+=delegate{ShowClipMode();ShowHistory(false);};streamSurface.Controls.Add(openQueue);streamQueueButton=openQueue;
  FormClosing+=delegate{if(streamView!=null)streamView.StopPreparation();};
 }
 void ShowStreamMode(){
  CloseOutputFormat();if(updating||streamMode)return;InvalidateInspection();
  if(streamView==null){streamView=new StreamSegmentView(this,engine,folder.Text,selectedQuality);streamView.Location=new Point((ClientSize.Width-streamView.Width)/2,42);streamSurface.Controls.Add(streamView);LayoutStreamPage();}
  clipVisibility.Clear();foreach(Control control in Controls)if(control!=streamSurface&&control.Top>=80){clipVisibility[control]=control.Visible;control.Visible=false;}
  streamMode=true;twitchToggle.Visible=tiktokToggle.Visible=true;twitchToggle.Primary=tiktokToggle.Primary=false;twitchToggle.Invalidate();tiktokToggle.Invalidate();clipsModeButton.Visible=false;((AccentButton)streamButton).Primary=true;streamButton.Invalidate();streamSurface.Visible=true;streamSurface.BringToFront();ShowStaticBackdrop();BeginPlatformThemeTransition();streamView.ResumePreparation();streamView.Focus();
 }
 public void ShowClipMode(){
  CloseOutputFormat();if(!streamMode)return;SetStreamLiveCutout(false);streamView.StopPreparation();streamSurface.Visible=false;foreach(var entry in clipVisibility)if(!entry.Key.IsDisposed)entry.Key.Visible=entry.Value;
  streamMode=false;clipsModeButton.Visible=false;twitchToggle.Visible=true;tiktokToggle.Visible=true;twitchToggle.Primary=platform==0;tiktokToggle.Primary=platform==1;twitchToggle.Invalidate();tiktokToggle.Invalidate();((AccentButton)streamButton).Primary=false;streamButton.Invalidate();ShowStaticBackdrop();BeginPlatformThemeTransition();if(!updating)ScheduleInspection();
 }

 public void EnqueueSegmentSelected(string url,string title,int startTime,int endTime,string target,string selector,string broadcaster){if(updating||!CanQueueDownloads)throw new InvalidOperationException("Дождись обновления модуля.");if(!SegmentTools.ValidVod(url)||!VodQuality.ValidSelector(selector)||startTime<0||endTime<=startTime)throw new ArgumentException("Некорректные параметры вырезки.");if(JobExists(url,0,target,startTime,endTime,selector))throw new InvalidOperationException("Эта вырезка уже в очереди.");ShowClipMode();AddDownload(url,title+" · "+SegmentTools.RangeLabel(startTime,endTime),0,target,startTime,endTime,selector,broadcaster);SaveHistory();ScheduleDownloads();}
 public void EnqueueSegment(string url,string title,int startTime,int endTime,string target,int quality){if(updating)throw new InvalidOperationException("Дождитесь обновления модуля.");if(!SegmentTools.ValidVod(url)||startTime<0||endTime<=startTime||quality<0||quality>3)throw new ArgumentException("Некорректные параметры фрагмента.");if(JobExists(url,quality,target,startTime,endTime))throw new InvalidOperationException("Этот фрагмент уже находится в очереди.");ShowClipMode();AddDownload(url,title+" · "+SegmentTools.RangeLabel(startTime,endTime),quality,target,startTime,endTime);SaveHistory();ShowHistory(false);ScheduleDownloads();}
}
