using System;
using System.Drawing;
using System.Windows.Forms;

partial class ClipSnap {
 ToolTip detailTips=new ToolTip{AutoPopDelay=15000,InitialDelay=450,ReshowDelay=100};
 void InitDayTwoUi(){
  foreach(Control control in Controls){var b=control as AccentButton;if(b!=null)b.Font=new Font("Segoe UI",10);if(control is Label&&control.Text=="ClipSnap"){control.SetBounds(88,23,170,36);control.Font=new Font("Segoe UI",20,FontStyle.Bold);}}
  streamButton.SetBounds(294,23,166,40);twitchToggle.SetBounds(468,23,126,40);tiktokToggle.SetBounds(602,23,126,40);clipsModeButton.SetBounds(468,23,126,40);
  twitchToggle.PlatformIcon="Twitch";tiktokToggle.PlatformIcon="TikTok";twitchToggle.Navigation=tiktokToggle.Navigation=true;
  formatButton.SetBounds(748,23,162,40);
  InitSettingsButton();update.Visible=false;
  detailTips.SetToolTip(zoomLabel,"Тяни кадр мышью, чтобы переместить его. Тяни угловые маркеры, чтобы изменить масштаб.");
  platformHero.Font=new Font("Segoe UI",36,FontStyle.Bold);platformSubtitle.Font=new Font("Segoe UI",12,FontStyle.Regular);
  links.SetBounds(48,238,728,35);var paste=FindButton("Вставить ссылку");paste.SetBounds(794,235,132,42);((AccentButton)paste).Light=true;((AccentButton)paste).GlassSurface=true;paste.Font=new Font("Segoe UI",9.5f);
  thumbnail.SetBounds(48,322,338,210);thumbnail.Font=new Font("Segoe UI",10);
  clipTitle.SetBounds(410,326,500,66);clipTitle.Font=new Font("Segoe UI",18,FontStyle.Bold);creator.Font=new Font("Segoe UI",10.5f);creator.Width=500;
  clipTitle.TextChanged+=delegate{detailTips.SetToolTip(clipTitle,clipTitle.Text);};
  foreach(var q in qualityButtons){q.Height=42;q.Choice=true;q.Font=new Font("Segoe UI",11,FontStyle.Regular);}
  start.Width=306;start.Height=54;start.Font=new Font("Segoe UI",12,FontStyle.Bold);((AccentButton)start).ActionAccent=true;cancel.Left=728;cancel.Width=182;cancel.Height=54;
  folder.SetBounds(48,594,570,28);folder.Font=new Font("Segoe UI",10);var choose=FindButton("Выбрать…");choose.SetBounds(646,585,130,36);((AccentButton)choose).Light=true;var open=FindButton("Открыть");open.SetBounds(790,585,136,36);((AccentButton)open).Light=true;
  queueTab.SetBounds(48,653,140,34);historyTab.SetBounds(198,653,160,34);clearHistoryButton.SetBounds(746,653,180,34);clearHistoryButton.Light=true;queueTab.Font=historyTab.Font=new Font("Segoe UI",11,FontStyle.Regular);choose.Font=new Font("Segoe UI",11,FontStyle.Regular);
  list.SetBounds(48,695,878,98);historyList.Bounds=list.Bounds;list.Font=historyList.Font=new Font("Segoe UI",10);
  var rows=new ImageList{ImageSize=new Size(1,25)};list.SmallImageList=historyList.SmallImageList=rows;
  progress.SetBounds(48,799,878,4);status.SetBounds(48,813,878,25);status.Font=new Font("Segoe UI",10);log.SetBounds(48,841,878,20);log.Visible=log.TextLength>0;log.TextChanged+=delegate{log.Visible=!modernUiReady&&!streamMode&&!formatOpen&&log.TextLength>0;};
  Disposed+=delegate{detailTips.Dispose();rows.Dispose();};LayoutClipDetails();FitClipColumns(list);FitClipColumns(historyList);ApplyPlatformColors();InitWindowLayout();
 }
 void DrawClipCell(object sender,DrawListViewSubItemEventArgs e){var view=(ListView)sender;Color background=e.Item.Selected?ThemeColors.Mix(Color.FromArgb(63,45,92),Color.FromArgb(25,68,72),themeBlend):view.BackColor;if(!e.Item.Selected&&view.BackgroundImage!=null)e.Graphics.DrawImage(view.BackgroundImage,e.Bounds,e.Bounds,GraphicsUnit.Pixel);else using(var brush=new SolidBrush(background))e.Graphics.FillRectangle(brush,e.Bounds);var r=e.Bounds;r.Inflate(-5,0);TextRenderer.DrawText(e.Graphics,e.SubItem.Text,view.Font,r,view.ForeColor,TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine|TextFormatFlags.VerticalCenter);}
 void PreviewLoading(bool active,string stage){var preview=thumbnail as ClipPreview;if(preview!=null){preview.Stage=stage;preview.Loading=active;}}
}
