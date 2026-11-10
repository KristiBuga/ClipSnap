using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

sealed class BackgroundDownload {
 public ListViewItem Row;public DownloadRecord Record;public Process Process;public DownloadProcessGroup Group;public volatile bool Cancelled;public readonly object Sync=new object();public readonly string Id=Guid.NewGuid().ToString("N");public bool ConversionStarted,CommitComplete;public string RawPath,CacheDirectory,FinalTemp,ConvertedPath;
 public bool Segment {get{return Record.SectionStart.HasValue&&Record.SectionEnd.HasValue;}}
}

partial class ClipSnap {
 readonly List<BackgroundDownload> runningDownloads=new List<BackgroundDownload>();bool scheduling;
 bool HasDownloads {get{return runningDownloads.Count>0||queue.Count>0;}}
 static string DestinationKey(string path){try{return System.IO.Path.GetFullPath(path).TrimEnd('\\','/');}catch{return path??"";}}
 bool SameJob(DownloadRecord e,string url,int quality,string destination,int? from,int? to,string formatSelector=null){if(from.HasValue&&e.FormatSelector!=formatSelector)return false;if(PlatformFor(url)==1)quality=0;if(DownloadIdentity.Key(e.Url)!=DownloadIdentity.Key(url)||e.Quality!=quality||!String.Equals(DestinationKey(e.RootDestination??e.Destination),DestinationKey(destination),StringComparison.OrdinalIgnoreCase)||e.SectionStart!=from||e.SectionEnd!=to)return false;if(from.HasValue||PlatformFor(url)==1)return true;if(!SplitLayout.Same(e.VideoLayout,outputLayout))return false;if(outputLayout.Enabled)return true;return e.VideoOffsetX==outputOffsetX&&e.VideoOffsetY==outputOffsetY&&(e.VideoDarkness??0)==outputDarkness&&(e.VideoZoom??100)==outputZoom&&(e.VideoShape??0)==outputShape&&((e.VideoShape??0)==0||(e.VideoFit??0)==outputFit&&((e.VideoFit??0)!=1||e.VideoBlur==outputBlur&&(!outputBlur||(e.VideoBlurStrength??20)==outputBlurStrength)));}
 bool JobExists(string url,int quality,string destination,int? from,int? to,string formatSelector=null){foreach(var job in runningDownloads)if(!job.Cancelled&&SameJob(job.Record,url,quality,destination,from,to,formatSelector))return true;foreach(var row in queue)if(SameJob(recordByRow[row],url,quality,destination,from,to,formatSelector))return true;return false;}
 bool ClipAlreadyQueued(){string url=FirstUrl();return url!=null&&JobExists(url,selectedQuality,folder.Text,null,null);}
 string JobsSummary(){int clips=0,segments=0;foreach(var job in runningDownloads)if(job.Segment)segments++;else clips++;return HasDownloads?"В фоне: клипы — "+clips+", фрагменты — "+segments+"  •  В очереди: "+queue.Count:"Очередь завершена. Можно добавлять новые клипы.";}
 void BrowserStatus(string text){status.Text=HasDownloads?JobsSummary():text;}
 void InitBackgroundDownloads(){
  cancel.Text="Отменить все";folder.TextChanged+=delegate{UpdateDownloadButton();};
  var menu=new ContextMenuStrip{BackColor=System.Drawing.Color.FromArgb(35,27,50),ForeColor=System.Drawing.Color.White};menu.Items.Add("Отменить выбранную загрузку",null,delegate{if(list.SelectedItems.Count>0)CancelDownload(list.SelectedItems[0]);});list.ContextMenuStrip=menu;
  RefreshJobsUi();
 }
 void RefreshJobsUi(){
  downloadBusy=HasDownloads;UpdateDownloadButton();update.Enabled=!updating&&!HasDownloads;if(streamButton!=null)streamButton.Enabled=!updating;twitchToggle.Enabled=!updating;tiktokToggle.Enabled=!updating;foreach(var button in qualityButtons)button.Enabled=!updating;cancel.Enabled=HasDownloads&&!updating;
  progress.Style=HasDownloads||updating?ProgressBarStyle.Marquee:ProgressBarStyle.Blocks;((AccentProgress)progress).SetAnimating(HasDownloads||updating);if(!HasDownloads&&!updating)progress.Value=0;if(modernUiReady){LayoutModernHome();RefreshDownloadRows();}
  if(queueTab!=null)queueTab.Text="Очередь"+(HasDownloads?" ("+(queue.Count+runningDownloads.Count)+")":"");if(HasDownloads||list.Items.Count>0)status.Text=JobsSummary();if(streamJobsLabel!=null)streamJobsLabel.Text=HasDownloads?JobsSummary():"Фоновых загрузок нет";
 }
 void AddDownload(string url,string title,int quality,string target,int? from,int? to,string formatSelector=null,string broadcaster=null){
  var row=new ListViewItem(new string[]{title??url,"В очереди"});list.Items.Add(row);RegisterDownload(row,url);var record=recordByRow[row];bool original=from.HasValue||PlatformFor(url)==1;record.Title=row.Text;record.Quality=PlatformFor(url)==1?0:quality;record.Destination=target;record.SectionStart=from;record.SectionEnd=to;record.VideoLayout=original?null:outputLayout.Copy();record.VideoShape=original?0:outputLayout.Enabled?1:outputShape;record.VideoFit=original?0:outputFit;record.VideoBlur=!original&&outputShape!=0&&outputFit==1&&outputBlur;record.VideoOffsetX=original?0:outputOffsetX;record.VideoOffsetY=original?0:outputOffsetY;record.VideoBlurStrength=outputBlurStrength;record.VideoDarkness=original?0:outputDarkness;record.VideoZoom=original?100:outputZoom;record.FormatSelector=formatSelector;PrepareConvenientRecord(record);if(!String.IsNullOrWhiteSpace(broadcaster)){record.Author=broadcaster;ResolveAuthorFolder(record);}queue.Enqueue(row);
 }
 void StartDownloads(object sender,EventArgs e){
  if((!start.Enabled&&!forceSavedOnce)||updating)return;if(!File.Exists(engine)){ShowError("Не найден yt-dlp.exe. Распакуйте весь архив приложения.");return;}
  List<string> entries;try{entries=InputLinks();}catch(ArgumentException ex){ShowError(ex.Message);return;}if(entries.Count==0)return;bool repeatSaved=forceSavedOnce;
  try{Directory.CreateDirectory(folder.Text);string test=Path.Combine(folder.Text,Guid.NewGuid()+".tmp");File.WriteAllText(test,"");File.Delete(test);}catch(Exception ex){ShowError("Нет доступа к папке: "+ex.Message);return;}
  SaveFolder();int added=0;foreach(string url in entries){if(!repeatSaved&&SavedClip(url)!=null)continue;if(JobExists(url,selectedQuality,folder.Text,null,null))continue;AddDownload(url,url==preparedUrl?clipTitle.Text:url,selectedQuality,folder.Text,null,null);added++;}if(added==0){BrowserStatus("Этот клип уже добавлен.");return;}SaveHistory();ShowHistory(false);ScheduleDownloads();
 }
 void RemovePending(ListViewItem target){int count=queue.Count;for(int i=0;i<count;i++){var row=queue.Dequeue();if(row!=target)queue.Enqueue(row);}}
 void ScheduleDownloads(){
  if(scheduling||closingApp||updating)return;scheduling=true;try{while(runningDownloads.Count<Math.Max(1,Math.Min(2,downloadPreferences.ParallelDownloads))&&queue.Count>0){var row=queue.Dequeue();LaunchDownload(row);}}finally{scheduling=false;RefreshJobsUi();}
 }
 List<string> DownloadArguments(DownloadRecord record,string exportDirectory){
  string suffix=record.SectionStart.HasValue&&record.SectionEnd.HasValue?SegmentTools.Suffix(record.SectionStart.Value,record.SectionEnd.Value):"";
  string output=Path.Combine(exportDirectory??record.Destination,"%(title)s"+suffix+".%(ext)s");
  var args=new List<string>{"--ignore-config","--no-playlist","--no-colors","--newline","--windows-filenames","--encoding","utf-8","--socket-timeout","25","--retries","4","--fragment-retries","4","--continue","--no-overwrites","--progress-template","download:PROGRESS:%(progress._percent_str)s","--print","before_dl:TITLE:%(title)s","--print","before_dl:AUTHOR:"+(record.Platform=="TikTok"?"%(uploader_url,uploader_id,uploader,channel|unknown)s":(record.SectionStart.HasValue?"%(uploader_id,uploader,channel|unknown)s":"%(channel,creators.0,creator|unknown)s")),"--print","before_dl:MEDIAID:%(id)s","--print","after_move:FILE:%(filepath)s","-f",(String.IsNullOrEmpty(record.FormatSelector)?SegmentTools.Filter(record.Quality??0):record.FormatSelector),"-o",output};
  if(record.SectionStart.HasValue&&record.SectionEnd.HasValue)SegmentTools.AddCutArguments(args,record.SectionStart.Value,record.SectionEnd.Value,AppDomain.CurrentDomain.BaseDirectory);
  args.Add("--");args.Add(record.Url);return args;
 }
 void LaunchDownload(ListViewItem row){
  var job=new BackgroundDownload{Row=row,Record=recordByRow[row]};runningDownloads.Add(job);row.SubItems[1].Text=job.Segment?"Скачивание / обработка":"Скачивается";RecordChanged(row,"Скачивается");
  var quoted=new List<string>();try{PrepareExportCache(job);foreach(string arg in DownloadArguments(job.Record,job.CacheDirectory))quoted.Add(Quote(arg));}catch(Exception ex){AppendLog("Не удалось подготовить загрузку: "+ex.Message);FinishDownload(job,-1);return;}
  var process=new Process{StartInfo=new ProcessStartInfo{FileName=engine,WorkingDirectory=AppDomain.CurrentDomain.BaseDirectory,UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=Encoding.UTF8,StandardErrorEncoding=Encoding.UTF8,Arguments=String.Join(" ",quoted.ToArray())}};job.Process=process;
  process.OutputDataReceived+=delegate(object sender,DataReceivedEventArgs e){if(e.Data!=null)UI(delegate{JobLine(job,e.Data);});};process.ErrorDataReceived+=delegate(object sender,DataReceivedEventArgs e){if(e.Data!=null)UI(delegate{JobLine(job,e.Data);});};
  try{lock(job.Sync){if(job.Cancelled)throw new OperationCanceledException();process.Start();job.Group=new DownloadProcessGroup(process);}process.BeginOutputReadLine();process.BeginErrorReadLine();System.Threading.ThreadPool.QueueUserWorkItem(delegate{process.WaitForExit();int code=process.ExitCode;job.Group.Dispose();if(closingApp||job.Cancelled)CleanupExport(job);UI(delegate{process.Dispose();FinishDownload(job,code);});});}
  catch(Exception ex){if(job.Group!=null){job.Group.Stop();job.Group.Dispose();}else{try{if(!process.HasExited)process.Kill();}catch{}}process.Dispose();AppendLog("Не удалось запустить загрузку: "+ex.Message);FinishDownload(job,-1);}
 }
 void AppendLog(string text){if(log.TextLength>40000)log.Text=log.Text.Substring(log.TextLength-20000);log.AppendText(text+Environment.NewLine);}
 void JobLine(BackgroundDownload job,string line){
  if(closingApp||!runningDownloads.Contains(job))return;CaptureDownloadLine(job,line);
  if(line.StartsWith("TITLE:")){string title=line.Substring(6);if(!job.Segment&&(job.Record.VideoShape??0)!=0)title+=" · "+VideoExport.ShapeName(job.Record.VideoShape.Value);if(job.Segment)title+=" · "+SegmentTools.RangeLabel(job.Record.SectionStart.Value,job.Record.SectionEnd.Value);job.Row.Text=title;job.Row.ToolTipText=title;RecordChanged(job.Row,null);return;}
  if(line.StartsWith("FILE:")){if(job.Record.AutoFolders||NeedsVideoExport(job.Record)&&!job.Segment){job.RawPath=line.Substring(5);return;}job.Row.Tag=line.Substring(5);RecordChanged(job.Row,null);job.Row.ToolTipText=job.Row.Text+Environment.NewLine+"Двойное нажатие — показать файл в папке";if(job.Record.Url==FirstUrl()&&!previewReady&&!streamMode)LoadVideoPreview(line.Substring(5));return;}
  if(line.StartsWith("PROGRESS:")){if(!job.Cancelled)job.Row.SubItems[1].Text=line.Substring(9).Trim();RefreshDownloadRows();return;}
  if(line.IndexOf("IP address is blocked",StringComparison.OrdinalIgnoreCase)>=0)AppendLog("TikTok заблокировал доступ с этого IP.");else if(line.IndexOf("HTTP Error 429",StringComparison.OrdinalIgnoreCase)>=0)AppendLog("Слишком много запросов к платформе. Повторите позже.");
  AppendLog("["+job.Record.Platform+"] "+line);
 }
 void FinishDownload(BackgroundDownload job,int code){if(closingApp)return;if(code==0&&!job.Cancelled&&!job.CommitComplete&&job.Record.AutoFolders&&(!NeedsVideoExport(job.Record)||job.Segment)){try{CommitOrganizedDownload(job);}catch(Exception ex){code=-1;job.Record.ErrorMessage=ex.Message;AppendLog(ex.Message);}}if(code==0&&!job.Cancelled&&!job.Segment&&NeedsVideoExport(job.Record)&&!job.ConversionStarted){BeginVideoExport(job);return;}CleanupExport(job);runningDownloads.Remove(job);job.Row.SubItems[1].Text=job.Cancelled?"Отменено":code==0?"Сохранено":"Ошибка — см. журнал";RecordChanged(job.Row,job.Row.SubItems[1].Text);if(!job.Cancelled&&code==0){NotifySaved(job.Record);QueueDownloadDetails(job.Record);}RefreshConvenienceUi();ScheduleDownloads();}
 void CancelDownload(ListViewItem row){
  foreach(var job in runningDownloads)if(job.Row==row){lock(job.Sync){if(job.CommitComplete)return;job.Cancelled=true;}row.SubItems[1].Text="Отмена…";RecordChanged(row,"Отменяется");try{lock(job.Sync){if(job.Group!=null)job.Group.Stop();else if(job.Process!=null)job.Process.Kill();}}catch{}RefreshJobsUi();return;}
  if(queue.Contains(row)){RemovePending(row);row.SubItems[1].Text="Отменено";RecordChanged(row,"Отменено");ScheduleDownloads();}
 }
 void CancelAllDownloads(){CancelPending();queue.Clear();foreach(var job in runningDownloads.ToArray())CancelDownload(job.Row);RefreshJobsUi();}
 void StopDownloadsForClose(){foreach(var job in runningDownloads.ToArray()){try{lock(job.Sync){job.Cancelled=true;if(job.Group!=null)job.Group.Stop();else if(job.Process!=null)job.Process.Kill();}}catch{}}queue.Clear();}
 void UpdateEngine(object sender,EventArgs e){
  if(updating||HasDownloads)return;if(!File.Exists(engine)){ShowError("Не найден yt-dlp.exe.");return;}InvalidateInspection();if(streamView!=null)streamView.StopPreparation();updating=true;RefreshJobsUi();status.Text="Проверка обновлений…";
  var process=new Process{StartInfo=new ProcessStartInfo(engine,"--ignore-config --update"){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=Encoding.UTF8,StandardErrorEncoding=Encoding.UTF8}};active=process;
  process.OutputDataReceived+=delegate(object s,DataReceivedEventArgs line){if(line.Data!=null)UI(delegate{AppendLog(line.Data);});};process.ErrorDataReceived+=delegate(object s,DataReceivedEventArgs line){if(line.Data!=null)UI(delegate{AppendLog(line.Data);});};
  try{process.Start();process.BeginOutputReadLine();process.BeginErrorReadLine();System.Threading.ThreadPool.QueueUserWorkItem(delegate{process.WaitForExit();int code=process.ExitCode;UI(delegate{process.Dispose();active=null;if(closingApp)return;updating=false;RefreshJobsUi();status.Text=code==0?"Модуль актуален. Подробности — в журнале.":"Ошибка обновления — см. журнал.";if(!streamMode)ScheduleInspection();});});}catch(Exception ex){process.Dispose();active=null;updating=false;RefreshJobsUi();ShowError(ex.Message);}
 }
}
