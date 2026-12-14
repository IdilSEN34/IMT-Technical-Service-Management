using System;
using System.Windows.Forms;
namespace TeknikServisOtomasyonu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            while (true)
            {
                using (var giris = new GirisFormu())
                {
                    if (giris.ShowDialog() != DialogResult.OK) return;
                }
                bool tekrar;
                try
                {
                    using var ana = new Form1();
                    Application.Run(ana);
                    tekrar = ana.OturumKapatildi;
                }
                finally { Oturum.Kapat(); }
                if (!tekrar) break;
            }
        }
    }
}
