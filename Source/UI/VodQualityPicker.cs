using System;using System.Collections.Generic;using System.Drawing;using System.Windows.Forms;
sealed class VodQualityPicker:AccentButton {
 public readonly List<VodQuality> Options=new List<VodQuality>();public int SelectedIndex=-1;public Func<double> ReadDuration;public event EventHandler SelectionChanged;ClipContextMenu menu;
 public VodQuality Selected{get{return SelectedIndex>=0&&SelectedIndex<Options.Count?Options[SelectedIndex]:null;}}
 public VodQualityPicker(){Light=true;Text="Сначала вставь ссылку";Enabled=false;AccessibleName="Качество вырезки";Click+=delegate{ShowOptions();};}
 public void RefreshCaption(){Text=Selected==null?"Сначала вставь ссылку":Selected.Caption+"   ▾";Invalidate();}
 void ShowOptions(){if(menu!=null)menu.Dispose();menu=new ClipContextMenu{DrawIcons=false};menu.MaximumSize=new Size(Math.Max(Width,280),360);for(int i=0;i<Options.Count;i++){int index=i;double seconds=ReadDuration==null?0:ReadDuration();var item=menu.Items.Add(Options[i].Caption+" · "+Options[i].SizeHint(seconds),null,delegate{SelectedIndex=index;RefreshCaption();if(SelectionChanged!=null)SelectionChanged(this,EventArgs.Empty);});item.Width=Math.Max(262,Width-12);item.Height=40;}menu.Show(this,new Point(0,Height+4));}
 protected override void Dispose(bool disposing){if(disposing&&menu!=null)menu.Dispose();base.Dispose(disposing);}
}
