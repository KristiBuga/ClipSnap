using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

sealed class TrayActionMenu : ContextMenuStrip
{
    public TrayActionMenu()
    {
        ShowImageMargin = false;
        ShowCheckMargin = false;
        BackColor = Color.FromArgb(35, 35, 35);
        ForeColor = Color.White;
        Font = new Font("Roboto", 9.5f);
        Padding = new Padding(6);
        Renderer = new WindowsTrayRenderer();
        ItemAdded += delegate(object sender, ToolStripItemEventArgs e)
        {
            e.Item.AutoSize = false;
            e.Item.Margin = Padding.Empty;
            e.Item.Size = new Size(274, e.Item is ToolStripSeparator ? 11 : 34);
        };
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        if (Width < 4 || Height < 4) return;
        var old = Region;
        using (var path = DayTwoVisuals.Round(new Rectangle(0, 0, Width - 1, Height - 1), 16))
            Region = new Region(path);
        if (old != null) old.Dispose();
    }

    sealed class WindowsTrayRenderer : ToolStripProfessionalRenderer
    {
        public WindowsTrayRenderer() { RoundedEdges = false; }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            e.Graphics.Clear(e.ToolStrip.BackColor);
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e) { }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var shape = DayTwoVisuals.Round(new Rectangle(1, 1, e.ToolStrip.Width - 3, e.ToolStrip.Height - 3), 15))
            using (var border = new Pen(Color.FromArgb(66, 66, 66)))
                e.Graphics.DrawPath(border, shape);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Enabled || !e.Item.Selected) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var shape = DayTwoVisuals.Round(new Rectangle(2, 2, e.Item.Width - 4, e.Item.Height - 4), 9))
            using (var fill = new SolidBrush(Color.FromArgb(55, 55, 55)))
                e.Graphics.FillPath(fill, shape);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using (var pen = new Pen(Color.FromArgb(62, 62, 62)))
                e.Graphics.DrawLine(pen, 10, e.Item.Height / 2, e.Item.Width - 10, e.Item.Height / 2);
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            TextRenderer.DrawText(e.Graphics, e.Item.Text, e.TextFont,
                new Rectangle(15, 0, e.Item.Width - 30, e.Item.Height),
                e.Item.Enabled ? Color.FromArgb(242, 242, 242) : Color.FromArgb(129, 129, 129),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
        }
    }
}
