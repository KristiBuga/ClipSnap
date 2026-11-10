using System.Windows.Forms;
partial class ClipSnap {
 bool ConfirmHistoryRemoval(DownloadRecord record){using(var dialog=new HistoryRemovalCard(record.Title??record.Url??"Клип")){dialog.Icon=Icon;return dialog.ShowDialog(this)==DialogResult.OK;}}
}
