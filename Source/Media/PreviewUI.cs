using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Threading;

partial class ClipSnap {
 bool previewRequested;
 void ResetPreview(){PreviewLoading(false,"Вставь ссылку на клип");previewVersion++;previewReady=false;previewUnavailable=false;previewRequested=false;UpdateDownloadButton();previewHeaders.Clear();previewHeaders["Referer"]=platform==0?"https://www.twitch.tv/":"https://www.tiktok.com/";SetPreview(BuildPlaceholder(platform==1));}
 void SetPreview(Bitmap image){var old=thumbnail.Image;thumbnail.Image=image;var view=thumbnail as ClipPreview;if(view!=null){view.IsPlaceholder=!previewReady;view.Invalidate();}if(formatPreview!=null)formatPreview.SetSource(previewReady?image:null);UpdateSplitUi();if(old!=null)old.Dispose();}
 void PublishPreview(Bitmap image,int version){if(IsDisposed||!IsHandleCreated){image.Dispose();return;}try{BeginInvoke(new Action(delegate{if(IsDisposed||version!=previewVersion){image.Dispose();return;}previewReady=true;PreviewLoading(false,"Превью готово");SetPreview(image);UpdateDownloadButton();}));}catch(InvalidOperationException){image.Dispose();}}
 void ReadPreviewHeaders(string json){try{var values=new JavaScriptSerializer().DeserializeObject(json) as Dictionary<string,object>;if(values!=null)foreach(var pair in values)if(pair.Value is string)previewHeaders[pair.Key]=(string)pair.Value;}catch(ArgumentException){}}
 void LoadPreviewCandidates(string json){try{var items=new JavaScriptSerializer().DeserializeObject(json) as object[];if(items==null)return;var urls=new List<string>();for(int i=items.Length-1;i>=0&&urls.Count<5;i--){var item=items[i] as Dictionary<string,object>;object url;if(item!=null&&item.TryGetValue("url",out url)&&url is string&&!urls.Contains((string)url))urls.Add((string)url);}if(urls.Count>0)StartPreview(urls.ToArray());}catch(ArgumentException){}}
 void StartPreview(string[] urls){PreviewLoading(true,"Загружаем обложку");previewRequested=true;int version=previewVersion;var headers=new Dictionary<string,string>(previewHeaders);ThreadPool.QueueUserWorkItem(delegate{
  foreach(string url in urls){if(IsDisposed||version!=previewVersion)return;Uri uri;if(!Uri.TryCreate(url,UriKind.Absolute,out uri)||(uri.Scheme!="http"&&uri.Scheme!="https"))continue;try{var image=PreviewLoader.Download(url,headers);PublishPreview(image,version);return;}catch(Exception){}}
  UI(delegate{if(version==previewVersion&&!previewReady){previewUnavailable=true;PreviewLoading(false,"Обложка недоступна");UpdateDownloadButton();log.AppendText("Обложка недоступна. Данные клипа получены — его можно скачать."+Environment.NewLine);}});
 });}
 void LoadVideoPreview(string path){if(previewReady||!File.Exists(path))return;int version=previewVersion;ThreadPool.QueueUserWorkItem(delegate{try{PublishPreview(PreviewLoader.FromVideo(path),version);}catch(Exception){UI(delegate{if(version==previewVersion&&!previewReady)log.AppendText("Не удалось получить миниатюру. Само видео сохранено; его можно открыть из папки."+Environment.NewLine);});}});}
}
