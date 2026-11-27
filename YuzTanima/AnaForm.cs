using System;
using System.Drawing;
using System.Windows.Forms;

namespace YuzTanima
{
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
            picGoruntu.Paint += PicGoruntu_Paint;
        }

        private void PicGoruntu_Paint(object sender, PaintEventArgs e)
        {
            if (picGoruntu.Image != null)
            {
                return;
            }

            using (Font yazi = new Font("Segoe UI", 13f))
            using (StringFormat bicim = new StringFormat())
            {
                bicim.Alignment = StringAlignment.Center;
                bicim.LineAlignment = StringAlignment.Center;
                e.Graphics.DrawString("Kamerayı başlatın ya da bir görüntü seçin", yazi, Brushes.Gainsboro, picGoruntu.ClientRectangle, bicim);
            }
        }
    }
}
