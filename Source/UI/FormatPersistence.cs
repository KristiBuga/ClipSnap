using System;
using System.IO;
using System.Web.Script.Serialization;

partial class ClipSnap {
 bool formatSavePending;
 void FlushFormatSave(){if(!formatSavePending)return;formatSavePending=false;WriteOutputFormat();}
 void WriteOutputFormat(){try{Directory.CreateDirectory(Path.GetDirectoryName(formatPath));File.WriteAllText(formatPath,new JavaScriptSerializer().Serialize(CaptureOutputOptions()));}catch(Exception ex){AppendLog("Не удалось сохранить формат: "+ex.Message);}}
}
