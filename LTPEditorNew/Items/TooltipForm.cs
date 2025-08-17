using System;
using System.Drawing;
using System.Windows.Forms;

namespace LTPEditorNew
{
    public class TooltipForm : PerPixelAlphaForm
    {
        public TooltipForm(Image img, int x, int y, int w, int h)
        {
            TopMost = false;
            ShowInTaskbar = false;

            Location = new Point(x, y);
            Width = w;
            Height = h;
            SetBitmap(new Bitmap(img));
            Name = "TooltipForm";
        }

        public void Change(Image img, int x, int y, int w, int h)
        {
            Location = new Point(x, y);
            Width = w;
            Height = h;
            SetBitmap(new Bitmap(img));
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0084)
            {
                m.Result = (IntPtr)2;
                return;
            }
            base.WndProc(ref m);
        }
    }
}
