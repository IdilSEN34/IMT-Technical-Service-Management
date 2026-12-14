#nullable enable
using System.Drawing;
using System.Windows.Forms;

namespace TeknikServisOtomasyonu
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 245, 239);
            ClientSize = new Size(1250, 760);
            MinimumSize = new Size(1000, 680);
            Font = new Font("Segoe UI", 10F);
            Name = "Form1";
            Text = "İMT Teknik Servis | Cihaz Bakım ve Onarım";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
        }
    }
}
