using System;using System.Drawing;using System.Drawing.Drawing2D;using System.Windows.Forms;
sealed class HomeMetrics {
 public Rectangle Input,Duplicate,Preview,Folder,Rows;public HomeMetrics(Size size,bool duplicate){int w=Math.Max(980,size.Width),h=Math.Max(780,size.Height);Input=new Rectangle(30,163,w-60,64);Duplicate=new Rectangle(30,255,w-60,44);int top=duplicate?311:255;Preview=new Rectangle(30,top,w-60,230);Folder=new Rectangle(30,Preview.Bottom+14,w-60,54);Rows=new Rectangle(30,Folder.Bottom+14,w-60,Math.Max(148,h-Folder.Bottom-58));}
 public Rectangle[] Cards(bool duplicate){return duplicate?new[]{Input,Duplicate,Preview,Folder,Rows}:new[]{Input,Preview,Folder,Rows};}
}
static class ModernHomeVisuals {
    internal const int CardFillAlpha = 204; // 80% opaque, 20% of the backdrop visible.

    public static Bitmap Render(Size size, bool tiktok, bool duplicate)
    {
        int width = Math.Max(1, size.Width), height = Math.Max(1, size.Height);
        var image = new Bitmap(width, height);
        using (var graphics = Graphics.FromImage(image))
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var backdrop = new LinearGradientBrush(new Rectangle(Point.Empty, image.Size),
                Color.FromArgb(8, 16, 40), Color.FromArgb(10, 13, 34), 30f))
                graphics.FillRectangle(backdrop, 0, 0, width, height);

            Glow(graphics, new Rectangle(-width / 3, -height / 3, width, height),
                tiktok ? Color.FromArgb(130, 0, 146, 162) : Color.FromArgb(110, 71, 36, 180));
            Glow(graphics, new Rectangle(width / 3, height / 3, width, height),
                tiktok ? Color.FromArgb(100, 156, 30, 99) : Color.FromArgb(90, 25, 96, 169));
            using (var separator = new Pen(Color.FromArgb(30, 160, 188, 255)))
                graphics.DrawLine(separator, 30, 72, width - 30, 72);

            if (width > 300 && height > 300)
            {
                var layout = new HomeMetrics(size, duplicate);
                Card(graphics, layout.Input, false);
                if (duplicate) Card(graphics, layout.Duplicate, true);
                Card(graphics, layout.Preview, false, true);
                Card(graphics, layout.Folder, false, true);
                Card(graphics, layout.Rows, false, true);
            }
        }
        return image;
    }
 static void Glow(Graphics g,Rectangle r,Color color){using(var p=new GraphicsPath()){p.AddEllipse(r);using(var b=new PathGradientBrush(p)){b.CenterColor=color;b.SurroundColors=new[]{Color.FromArgb(0,color)};g.FillPath(b,p);}}}
    static void Card(Graphics graphics, Rectangle rectangle, bool warning, bool useCardFillAlpha = false)
    {
        if (rectangle.Width < 2 || rectangle.Height < 2) return;
        Color top = warning ? Color.FromArgb(90, 115, 76, 16) : Color.FromArgb(90, 49, 67, 109);
        Color bottom = warning ? Color.FromArgb(80, 58, 36, 14) : Color.FromArgb(120, 12, 25, 49);
        if (useCardFillAlpha)
        {
            top = Color.FromArgb(CardFillAlpha, top);
            bottom = Color.FromArgb(CardFillAlpha, bottom);
        }
        using (var shape = DayTwoVisuals.Round(rectangle, 20))
        using (var fill = new LinearGradientBrush(rectangle, top, bottom, 90f))
        using (var border = new Pen(warning ? Color.FromArgb(190, 205, 142, 49) : Color.FromArgb(115, 119, 144, 203)))
        {
            graphics.FillPath(fill, shape);
            graphics.DrawPath(border, shape);
        }
    }
}
sealed partial class CreatorLine:BackdropLabel {
 bool verified;public bool Verified{get{return verified;}set{if(verified==value)return;verified=value;Invalidate();}}
 protected override void OnTextChanged(EventArgs e){verified=false;ChannelUrl=null;base.OnTextChanged(e);}
 internal static void DrawVerified(Graphics g,Rectangle rect){var state=g.Save();g.SmoothingMode=SmoothingMode.AntiAlias;var points=new PointF[16];float cx=rect.X+rect.Width/2f,cy=rect.Y+rect.Height/2f;for(int i=0;i<points.Length;i++){double a=i*Math.PI/8-Math.PI/2;float radius=rect.Width*(i%2==0?.49f:.42f);points[i]=new PointF(cx+(float)Math.Cos(a)*radius,cy+(float)Math.Sin(a)*radius);}using(var b=new SolidBrush(Color.FromArgb(169,112,255)))g.FillPolygon(b,points);using(var pen=new Pen(Color.FromArgb(23,13,43),Math.Max(1.8f,rect.Width*.13f))){pen.StartCap=pen.EndCap=LineCap.Round;pen.LineJoin=LineJoin.Round;g.DrawLines(pen,new[]{new PointF(rect.X+rect.Width*.28f,rect.Y+rect.Height*.52f),new PointF(rect.X+rect.Width*.43f,rect.Y+rect.Height*.66f),new PointF(rect.X+rect.Width*.74f,rect.Y+rect.Height*.34f)});}g.Restore(state);}
 protected override void OnPaint(PaintEventArgs e){if(Width<25||Height<2)return;bool tiktok=Text.StartsWith("TikTok",StringComparison.OrdinalIgnoreCase)||Text=="TIKTOK";var r=new Rectangle(0,(Height-18)/2,18,18);if(tiktok)ClipHeading.DrawTikTokMark(e.Graphics,r);else ClipHeading.DrawTwitchMark(e.Graphics,r);int split=Text.IndexOf(" · ",StringComparison.Ordinal);var flags=TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix|TextFormatFlags.NoPadding;if(!verified||tiktok||split<0){TextRenderer.DrawText(e.Graphics,Text,Font,new Rectangle(25,0,Math.Max(1,Width-25),Height),ForeColor,flags);return;}string prefix=Text.Substring(0,split+3),nickname=Text.Substring(split+3);int prefixWidth=TextRenderer.MeasureText(e.Graphics,prefix,Font,Size.Empty,TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix).Width;TextRenderer.DrawText(e.Graphics,prefix,Font,new Rectangle(25,0,prefixWidth+2,Height),ForeColor,flags);int x=25+prefixWidth+3;DrawVerified(e.Graphics,new Rectangle(x,(Height-18)/2,18,18));x+=24;TextRenderer.DrawText(e.Graphics,nickname,Font,new Rectangle(x,0,Math.Max(1,Width-x),Height),ForeColor,flags);}
}
