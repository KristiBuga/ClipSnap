using System;
using System.Drawing;
using System.Windows.Forms;

sealed class PreferencePicker : AccentButton
{
    readonly string[] options;
    readonly ToolStripDropDown menu = new ToolStripDropDown { Padding = Padding.Empty, DropShadowEnabled = false };

    internal event EventHandler SelectionChanged;
    internal int SelectedIndex { get; private set; }

    internal PreferencePicker(string label, int selectedIndex, params string[] options)
    {
        this.options = options;
        AccessibleName = label;
        AccessibleRole = AccessibleRole.DropList;
        Light = true;
        SelectOption(selectedIndex);
        Click += delegate { OpenOptions(); };
    }

    void OpenOptions()
    {
        int width = Width - 4;
        const int inset = 5, rowHeight = 32;
        while (menu.Items.Count > 0) menu.Items[0].Dispose();
        var panel = new Panel
        {
            BackColor = Color.FromArgb(23, 27, 45),
            Size = new Size(width, options.Length * rowHeight + inset * 2)
        };
        panel.Paint += delegate(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var border = DayTwoVisuals.Round(new Rectangle(0, 0, panel.Width - 1, panel.Height - 1), 9))
            using (var pen = new Pen(Color.FromArgb(72, 80, 112)))
                e.Graphics.DrawPath(pen, border);
        };
        for (int i = 0; i < options.Length; i++)
        {
            int index = i;
            var row = new Button {
                Text = options[i], ForeColor = ForeColor, Font = Font, FlatStyle = FlatStyle.Flat,
                BackColor = panel.BackColor, Cursor = Cursors.Hand,
                Bounds = new Rectangle(inset, inset + i * rowHeight, width - inset * 2, rowHeight)
            };
            row.FlatAppearance.BorderSize = 0;
            row.FlatAppearance.MouseOverBackColor = Color.FromArgb(57, 52, 86);
            row.Click += delegate
            {
                menu.Close();
                if (index == SelectedIndex) return;
                SelectOption(index);
                var changed = SelectionChanged;
                if (changed != null) changed(this, EventArgs.Empty);
            };
            row.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode != Keys.Up && e.KeyCode != Keys.Down) return;
                int next = (index + options.Length + (e.KeyCode == Keys.Up ? -1 : 1)) % options.Length;
                panel.Controls[next].Focus();
                e.Handled = true;
            };
            panel.Controls.Add(row);
        }
        var host = new ToolStripControlHost(panel)
        {
            Margin = Padding.Empty, Padding = Padding.Empty, AutoSize = false, Size = panel.Size
        };
        menu.Items.Add(host);
        menu.Show(this, new Point(2, Height + 3));
        panel.Controls[SelectedIndex].Focus();
    }

    void SelectOption(int index)
    {
        SelectedIndex = index;
        Text = options[index];
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        int x = Width - 20;
        int y = Height / 2;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using (var pen = new Pen(Color.FromArgb(210, 218, 240), 1.5f))
        {
            pen.StartCap = pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
            e.Graphics.DrawLines(pen, new[] { new Point(x - 4, y - 2), new Point(x, y + 2), new Point(x + 4, y - 2) });
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) menu.Dispose();
        base.Dispose(disposing);
    }
}
