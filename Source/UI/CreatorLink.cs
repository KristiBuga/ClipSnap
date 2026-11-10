using System;using System.Drawing;using System.Windows.Forms;
sealed partial class CreatorLine {
 readonly ToolTip channelTip=new ToolTip{InitialDelay=300,ReshowDelay=100,AutoPopDelay=10000};string channelUrl;bool hoveringNickname;
 public event EventHandler LinkRequested;
 public string ChannelUrl{get{return channelUrl;}set{channelUrl=TwitchIdentity.ValidChannelUrl(value)?value:null;TabStop=channelUrl!=null;AccessibleDescription=channelUrl;AccessibleRole=channelUrl==null?AccessibleRole.StaticText:AccessibleRole.Link;hoveringNickname=false;Cursor=Cursors.Default;if(channelTip!=null)channelTip.SetToolTip(this,"");}}
 public CreatorLine(){SetStyle(ControlStyles.Selectable,true);}
 internal Rectangle NicknameBounds(){int split=Text.IndexOf(" · ",StringComparison.Ordinal);if(split<0)return Rectangle.Empty;int prefix=TextRenderer.MeasureText(Text.Substring(0,split+3),Font,Size.Empty,TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix).Width;int x=25+prefix+(Verified?27:0);int width=TextRenderer.MeasureText(Text.Substring(split+3),Font,Size.Empty,TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix).Width;return new Rectangle(x,0,Math.Max(0,Math.Min(width,Width-x)),Height);}
 protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);bool hover=channelUrl!=null&&NicknameBounds().Contains(e.Location);if(hover==hoveringNickname)return;hoveringNickname=hover;Cursor=hover?Cursors.Hand:Cursors.Default;channelTip.SetToolTip(this,hover?channelUrl:"");}
 protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hoveringNickname=false;Cursor=Cursors.Default;channelTip.SetToolTip(this,"");}
 protected override void OnMouseClick(MouseEventArgs e){base.OnMouseClick(e);if(e.Button==MouseButtons.Left&&channelUrl!=null&&NicknameBounds().Contains(e.Location))RequestChannel();}
 protected override void OnKeyDown(KeyEventArgs e){base.OnKeyDown(e);if(channelUrl!=null&&(e.KeyCode==Keys.Enter||e.KeyCode==Keys.Space)){e.Handled=e.SuppressKeyPress=true;RequestChannel();}}
 void RequestChannel(){var handler=LinkRequested;if(channelUrl!=null&&handler!=null)handler(this,EventArgs.Empty);}
 protected override void Dispose(bool disposing){if(disposing)channelTip.Dispose();base.Dispose(disposing);}
}
