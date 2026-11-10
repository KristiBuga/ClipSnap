using System;using System.Collections.Generic;using System.Windows.Forms;
partial class ClipSnap {
 void RemoveHistoryRecord(DownloadRecord record){
  if(record==null||IsTaskActive(record)||!history.Contains(record))return;
  foreach(var job in runningDownloads)if(Object.ReferenceEquals(job.Record,record))return;
  if(!ConfirmHistoryRemoval(record))return;
  if(IsTaskActive(record)||!history.Contains(record))return;
  foreach(var job in runningDownloads)if(Object.ReferenceEquals(job.Record,record))return;
  var retained=new List<DownloadRecord>(history);retained.Remove(record);
  try{HistoryStore.Write(historyPath,retained);HistoryStore.Write(historyPath,retained);}
  catch(Exception ex){AppendLog("Не удалось удалить запись: "+ex.Message);return;}
  var rows=new List<ListViewItem>();foreach(var pair in recordByRow)if(Object.ReferenceEquals(pair.Value,record))rows.Add(pair.Key);
  foreach(var row in rows){recordByRow.Remove(row);list.Items.Remove(row);}
  record.HistoryCleared=true;history=retained;RefreshHistory();
 }
}
