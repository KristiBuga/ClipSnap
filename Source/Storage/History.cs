using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using System.Drawing;

public class DownloadRecord { public string Author{get;set;}public string RootDestination{get;set;}public bool PlatformFolderOnly{get;set;}public string FormatSelector{get;set;}public bool AutoFolders{get;set;}public string MediaKey{get;set;}public string RetryOf{get;set;}public string ErrorMessage{get;set;}public string Thumbnail{get;set;}public int MediaWidth{get;set;}public int MediaHeight{get;set;}public double MediaDuration{get;set;}public long FileBytes{get;set;}
 public SplitLayout VideoLayout {get;set;}
 public int? SectionStart {get;set;} public int? SectionEnd {get;set;} public int? Quality {get;set;} public string Destination {get;set;} public int? VideoShape {get;set;} public int? VideoFit {get;set;} public bool VideoBlur {get;set;} public int? VideoBlurStrength {get;set;} public int? VideoDarkness {get;set;} public int? VideoZoom {get;set;} public int VideoOffsetX {get;set;} public int VideoOffsetY {get;set;}
 public bool HistoryCleared {get;set;}public string TaskId {get;set;}
 public string Url {get;set;} public string Title {get;set;} public string Path {get;set;}
 public string Platform {get;set;} public string State {get;set;} public DateTime Created {get;set;}
}
static class HistoryStore {
 public static List<DownloadRecord> Read(string path){
  foreach(var candidate in new string[]{path,path+".bak"}){if(!File.Exists(candidate))continue;try{return new JavaScriptSerializer{MaxJsonLength=int.MaxValue}.Deserialize<List<DownloadRecord>>(File.ReadAllText(candidate))??new List<DownloadRecord>();}catch(Exception){}}
  return new List<DownloadRecord>();
 }
 public static void Write(string path,List<DownloadRecord> entries){
  Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
  try{File.WriteAllText(temp,new JavaScriptSerializer{MaxJsonLength=int.MaxValue}.Serialize(entries),new UTF8Encoding(false));if(File.Exists(path))File.Replace(temp,path,path+".bak");else File.Move(temp,path);}finally{if(File.Exists(temp))File.Delete(temp);}
 }
}
partial class ClipSnap {
 List<DownloadRecord> history=new List<DownloadRecord>();
 Dictionary<ListViewItem,DownloadRecord> recordByRow=new Dictionary<ListViewItem,DownloadRecord>();
 ListView historyList=new ClipListView();AccentButton queueTab,historyTab,clearHistoryButton;
 string historyPath=System.IO.Path.Combine(ApplicationDataDirectory,"history.json");
 bool changingLinks,closingApp;
 public ClipSnap(string dataDirectory):this(){if(dataDirectory!=null){config=System.IO.Path.Combine(dataDirectory,"folder.txt");folder.Text=File.Exists(config)?File.ReadAllText(config):System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),"ClipSnap");historyPath=System.IO.Path.Combine(dataDirectory,"history.json");LoadHistory();formatPath=System.IO.Path.Combine(dataDirectory,"video-format.json");LoadOutputFormat();LoadLiveWallpaperPreference();LoadDownloadPreferences();RefreshConvenienceUi();ShowStaticBackdrop();}}
 void InitHistory(){
  queueTab=(AccentButton)ButtonAt("Очередь",48,638,140,delegate{ShowHistory(false);});queueTab.Primary=true;
  historyTab=(AccentButton)ButtonAt("История",198,638,140,delegate{ShowHistory(true);});
  clearHistoryButton=(AccentButton)ButtonAt("Очистить историю",736,638,190,delegate{ClearAllHistory();});clearHistoryButton.Visible=false;
  list.SetBounds(48,681,878,87);historyList.SetBounds(48,681,878,87);historyList.View=View.Details;historyList.FullRowSelect=true;historyList.ShowItemToolTips=true;historyList.BorderStyle=BorderStyle.None;historyList.BackColor=list.BackColor;historyList.ForeColor=list.ForeColor;historyList.OwnerDraw=true;
  historyList.Columns.Add("КЛИП",420);historyList.Columns.Add("ПЛАТФОРМА",110);historyList.Columns.Add("ДАТА",150);historyList.Columns.Add("СОСТОЯНИЕ",198);
  list.SizeChanged+=delegate{FitClipColumns(list);};historyList.SizeChanged+=delegate{FitClipColumns(historyList);};
  list.ColumnWidthChanging+=delegate(object s,ColumnWidthChangingEventArgs e){e.Cancel=true;e.NewWidth=list.Columns[e.ColumnIndex].Width;};historyList.ColumnWidthChanging+=delegate(object s,ColumnWidthChangingEventArgs e){e.Cancel=true;e.NewWidth=historyList.Columns[e.ColumnIndex].Width;};
  FitClipColumns(list);FitClipColumns(historyList);
  historyList.DrawColumnHeader+=delegate(object s,DrawListViewColumnHeaderEventArgs e){((ClipListView)s).PaintHeaderSurface(e.Graphics,e.Bounds);using(var font=new Font("Segoe UI",9))TextRenderer.DrawText(e.Graphics,e.Header.Text,font,Rectangle.Inflate(e.Bounds,-4,0),ThemeHeaderText,TextFormatFlags.VerticalCenter|TextFormatFlags.Left|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);};
  historyList.DrawItem+=delegate(object s,DrawListViewItemEventArgs e){e.DrawDefault=false;};historyList.DrawSubItem+=DrawClipCell;
  historyList.DoubleClick+=delegate{if(historyList.SelectedItems.Count==0)return;var entry=historyList.SelectedItems[0].Tag as DownloadRecord;if(entry==null)return;if(String.IsNullOrEmpty(entry.Path)||!File.Exists(entry.Path)){ShowError("Файл не найден: возможно, он ещё не скачан, перемещён или удалён.");return;}try{System.Diagnostics.Process.Start("explorer.exe","/select,"+Quote(entry.Path));}catch(Exception ex){ShowError(ex.Message);}};
  Controls.Add(historyList);historyList.Visible=false;progress.Top=776;status.Top=786;log.SetBounds(48,816,690,27);update.Top=811;
  LoadHistory();links.TextChanged+=delegate{AutoDetectPlatform();};
 }
 static void FitClipColumns(ListView view){int width=Math.Max(0,view.Width-SystemInformation.VerticalScrollBarWidth-2);if(view.Columns.Count==4){int platform=104,date=144,state=130;SetClipColumnWidth(view,0,Math.Max(0,width-platform-date-state));SetClipColumnWidth(view,1,platform);SetClipColumnWidth(view,2,date);SetClipColumnWidth(view,3,state);}else if(view.Columns.Count==2){int state=190;SetClipColumnWidth(view,0,Math.Max(0,width-state));SetClipColumnWidth(view,1,state);}}
 static void SetClipColumnWidth(ListView view,int index,int width){if(view.Columns[index].Width!=width)view.Columns[index].Width=width;}
 void ShowHistory(bool show){if(clearHistoryButton!=null)clearHistoryButton.Visible=show;list.Visible=!show;historyList.Visible=show;queueTab.Primary=!show;historyTab.Primary=show;queueTab.Invalidate();historyTab.Invalidate();if(show)RefreshHistory();FitClipColumns(list);FitClipColumns(historyList);RefreshGlassListBackgrounds();if(modernUiReady)LayoutModernHome();}
 void LoadHistory(){history=HistoryStore.Read(historyPath);history.RemoveAll(delegate(DownloadRecord e){return e==null;});foreach(var entry in history)if(entry.State=="В очереди"||entry.State=="Скачивается"||entry.State=="Отменяется"||entry.State=="Обрабатывается")entry.State="Прервано";RefreshHistory();ShowHistory(history.Count>0);}
 void RefreshHistory(){historyList.BeginUpdate();historyList.Items.Clear();for(int i=history.Count-1;i>=0;i--){var e=history[i];if(e.HistoryCleared)continue;var row=new ListViewItem(new string[]{e.Title??e.Url,e.Platform,e.Created.ToString("dd.MM.yyyy HH:mm"),e.State});row.Tag=e;row.ToolTipText=(e.Title??e.Url)+Environment.NewLine+e.Url+Environment.NewLine+e.Path;historyList.Items.Add(row);}historyList.EndUpdate();historyTab.Text="История ("+historyList.Items.Count+")";if(clearHistoryButton!=null)clearHistoryButton.Enabled=historyList.Items.Count>0;RefreshConvenienceUi();}
 static bool HistoryTaskNeeded(DownloadRecord entry){if(entry.State=="В очереди"||entry.State=="Скачивается"||entry.State=="Отменяется"||entry.State=="Обрабатывается")return true;return false;}
 void ClearAllHistory(){if(historyList.Items.Count==0)return;var retained=new List<DownloadRecord>();foreach(var entry in history)if(HistoryTaskNeeded(entry)){retained.Add(entry);}try{var cleared=new List<DownloadRecord>();foreach(var entry in retained){var copy=new JavaScriptSerializer().Deserialize<DownloadRecord>(new JavaScriptSerializer().Serialize(entry));copy.HistoryCleared=true;cleared.Add(copy);}HistoryStore.Write(historyPath,cleared);HistoryStore.Write(historyPath,cleared);foreach(var entry in retained)entry.HistoryCleared=true;history=retained;RefreshHistory();BrowserStatus("История очищена. Скачанные файлы сохранены.");}catch(Exception ex){AppendLog("Не удалось очистить историю: "+ex.Message);}}
 void SaveHistory(){history.RemoveAll(delegate(DownloadRecord entry){return entry.HistoryCleared&&!HistoryTaskNeeded(entry);});try{HistoryStore.Write(historyPath,history);}catch(Exception ex){log.AppendText("Не удалось сохранить историю: "+ex.Message+Environment.NewLine);}RefreshHistory();}
 void RegisterDownload(ListViewItem row,string url){var record=new DownloadRecord{TaskId=Guid.NewGuid().ToString("N"),Url=url,Title=url,Platform=PlatformFor(url)==0?"Twitch":"TikTok",State="В очереди",Created=DateTime.Now};history.Add(record);recordByRow[row]=record;}
 void RecordChanged(ListViewItem row,string state){DownloadRecord entry;if(row==null||!recordByRow.TryGetValue(row,out entry))return;entry.Title=row.Text;entry.Path=row.Tag as string;if(state!=null)entry.State=state;SaveHistory();}
 void CancelPending(){foreach(var row in queue){row.SubItems[1].Text="Отменено";DownloadRecord e;if(recordByRow.TryGetValue(row,out e))e.State="Отменено";}SaveHistory();}
 void ClosingHistory(){closingApp=true;foreach(var row in queue){DownloadRecord e;if(recordByRow.TryGetValue(row,out e))e.State="Прервано";}foreach(var job in runningDownloads){job.Record.State=job.CommitComplete?"Сохранено":"Прервано";if(job.CommitComplete)job.Record.Path=job.ConvertedPath;}SaveHistory();}
 static int PlatformFor(string url){return new Uri(url).DnsSafeHost.EndsWith("twitch.tv",StringComparison.OrdinalIgnoreCase)?0:1;}
 void SetPlatformUi(int index){if(platform==index)return;platform=index;twitchToggle.Primary=index==0;tiktokToggle.Primary=index==1;twitchToggle.Invalidate();tiktokToggle.Invalidate();platformHero.Text=index==0?"Twitch":"TikTok";creator.Text=index==0?"TWITCH":"TIKTOK";if(index==1)CloseOutputFormat();BeginPlatformThemeTransition();clipTitle.Text="Твой следующий клип";ResetPreview();}
 string PlatformDraft(string text,int source){try{return String.Join(Environment.NewLine,DownloadIdentity.Parse(text).FindAll(delegate(string url){return PlatformFor(url)==source;}).ToArray());}catch(ArgumentException){return text;}}
 void AutoDetectPlatform(){if(changingLinks||updating)return;string url=FirstUrl();if(url==null)return;int detected=PlatformFor(url);string selected=PlatformDraft(links.Text,detected),other=PlatformDraft(links.Text,1-detected);platformDrafts[detected]=selected;if(!String.IsNullOrWhiteSpace(other))platformDrafts[1-detected]=other;changingLinks=true;try{SetPlatformUi(detected);if(links.Text!=selected)links.Text=selected;}finally{changingLinks=false;}}
}
