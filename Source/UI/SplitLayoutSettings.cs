using System;
using System.Drawing;
using System.Windows.Forms;

partial class ClipSnap {
 SplitLayout outputLayout=new SplitLayout();BackdropPanel splitPanel;RegionSelector regionSelector;AccentButton stockLayoutButton,splitLayoutButton,topRegionButton,bottomRegionButton;BlurSlider splitHeightSlider;Label splitHeightLabel;bool editingTop=true;
 AccentButton SplitButton(string text,int x,int y,int w,int h,EventHandler action){var b=new AccentButton{Text=text,Bounds=new Rectangle(x,y,w,h),Light=text=="Сбросить области",ActionAccent=text=="Готово",Primary=text=="Готово",Font=new Font("Segoe UI",10)};b.Click+=action;splitPanel.Controls.Add(b);return b;}
 void SplitLabel(string text,int x,int y,int w,int h){splitPanel.Controls.Add(new Label{Text=text,Bounds=new Rectangle(x,y,w,h),ForeColor=Color.FromArgb(205,186,228),BackColor=Color.Transparent,Font=new Font("Segoe UI",9)});}
 void InitSplitLayout(){
  stockLayoutButton=new SegmentButton{Text="Обычный",Bounds=new Rectangle(50,124,210,34),Font=new Font("Segoe UI",10,FontStyle.Bold)};splitLayoutButton=new SegmentButton{Text="Лицо + игра",Bounds=new Rectangle(260,124,210,34),Font=new Font("Segoe UI",10,FontStyle.Bold)};formatSurface.Controls.Add(stockLayoutButton);formatSurface.Controls.Add(splitLayoutButton);
  AddSegmentTrack(formatSurface,new Rectangle(48,122,424,38));
  stockLayoutButton.Click+=delegate{outputLayout.Enabled=false;UpdateFormatUi();SaveOutputFormat();};splitLayoutButton.Click+=delegate{outputLayout.Enabled=true;UpdateFormatUi();SaveOutputFormat();};
  splitPanel=new BackdropPanel{Bounds=formatPanel.Bounds,BackColor=Color.FromArgb(28,21,40),Visible=false};formatSurface.Controls.Add(splitPanel);
  SplitLabel("Выберите две области исходного клипа",18,16,384,28);
  topRegionButton=SplitButton("Сверху: лицо",18,50,183,36,delegate{editingTop=true;UpdateSplitUi();});bottomRegionButton=SplitButton("Снизу: игра",213,50,183,36,delegate{editingTop=false;UpdateSplitUi();});
  regionSelector=new RegionSelector{Bounds=new Rectangle(18,98,378,218),Font=new Font("Segoe UI",10)};splitPanel.Controls.Add(regionSelector);regionSelector.SelectionChanged+=delegate{if(editingTop)outputLayout.Top=regionSelector.SelectionRegion.Copy();else outputLayout.Bottom=regionSelector.SelectionRegion.Copy();formatPreview.Invalidate();SaveOutputFormat();};
  SplitLabel("Тяни область для перемещения, углы — для размера.\nВне выделения можно нарисовать новую область.",18,324,378,40);
  splitHeightLabel=new Label{Bounds=new Rectangle(18,371,378,25),ForeColor=Color.White,BackColor=Color.Transparent};splitPanel.Controls.Add(splitHeightLabel);
  splitHeightSlider=new BlurSlider{Bounds=new Rectangle(18,398,378,28),Minimum=15,Maximum=85,Value=40,AccessibleName="Высота области лица"};splitPanel.Controls.Add(splitHeightSlider);splitHeightSlider.ValueChanged+=delegate{outputLayout.TopPercent=splitHeightSlider.Value;UpdateSplitUi();SaveOutputFormat();};
  SplitLabel("9:16 · Со звуком · Тяни разделитель в превью",18,430,378,26);
  SplitButton("Сбросить области",18,500,183,40,delegate{outputLayout=new SplitLayout{Enabled=true};UpdateFormatUi();SaveOutputFormat();});SplitButton("Готово",213,500,183,40,delegate{CloseOutputFormat();});
  formatPreview.SplitPanChanged+=delegate{editingTop=formatPreview.DraggingTopPart;topRegionButton.Primary=editingTop;bottomRegionButton.Primary=!editingTop;topRegionButton.Invalidate();bottomRegionButton.Invalidate();regionSelector.SelectionRegion=(editingTop?outputLayout.Top:outputLayout.Bottom).Copy();regionSelector.Invalidate();SaveOutputFormat();};
  formatPreview.SplitChanged+=delegate{UpdateSplitUi();SaveOutputFormat();};
 }
 void UpdateSplitUi(){if(splitPanel==null)return;bool enabled=outputLayout.Enabled;stockLayoutButton.Primary=!enabled;splitLayoutButton.Primary=enabled;stockLayoutButton.Invalidate();splitLayoutButton.Invalidate();formatPanel.Visible=!enabled;splitPanel.Visible=enabled;formatPreview.SplitOptions=outputLayout;formatPreview.Invalidate();topRegionButton.Primary=editingTop;bottomRegionButton.Primary=!editingTop;topRegionButton.Invalidate();bottomRegionButton.Invalidate();regionSelector.SetSnapshot(formatPreview.SourceImage);regionSelector.SelectionRegion=(editingTop?outputLayout.Top:outputLayout.Bottom).Copy();regionSelector.Invalidate();splitHeightLabel.Text="Верхняя часть: "+outputLayout.TopPercent+"%";splitHeightSlider.Value=outputLayout.TopPercent;if(enabled&&formatButton!=null)formatButton.Text="Формат: лицо + игра";}
}
