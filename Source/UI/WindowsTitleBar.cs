using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

partial class ClipSnap
{
    const int ImmersiveDarkMode = 20;
    const int CaptionColor = 35;
    const int CaptionTextColor = 36;

    [DllImport("dwmapi.dll", ExactSpelling = true)]
    static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (SystemInformation.HighContrast) return;

        int enabled = 1;
        int background = ColorTranslator.ToWin32(Color.FromArgb(22, 19, 33));
        int text = ColorTranslator.ToWin32(Color.FromArgb(242, 239, 250));
        DwmSetWindowAttribute(Handle, ImmersiveDarkMode, ref enabled, sizeof(int));
        DwmSetWindowAttribute(Handle, CaptionColor, ref background, sizeof(int));
        DwmSetWindowAttribute(Handle, CaptionTextColor, ref text, sizeof(int));
    }
}
