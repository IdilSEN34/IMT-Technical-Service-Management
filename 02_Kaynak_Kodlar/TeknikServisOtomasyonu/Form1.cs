using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TeknikServisOtomasyonu
{
    public partial class Form1 : Form
    {
        private static readonly Color Ada = ColorTranslator.FromHtml("#9CAF88");
        private static readonly Color Koyu = ColorTranslator.FromHtml("#40533A");
        private static readonly Color Krem = ColorTranslator.FromHtml("#F5F5EF");
        private static readonly Color Soluk = ColorTranslator.FromHtml("#E4E8DB");
        private readonly Dictionary<string, Button> menu = new Dictionary<string, Button>();
        private readonly Panel icerik = new Panel();
        private readonly Label baslik = new Label();
        private readonly Label baglantiDurumu = new Label();
        private string aktifSayfa = "Ana Sayfa";
        private readonly int formOturumID = Oturum.KullaniciID;
        public bool OturumKapatildi { get; private set; }


        public Form1()
        {
            InitializeComponent();
            ArayuzOlustur();
            Shown += (sender, e) => SayfaAc("Ana Sayfa");
        }
        private void SayfaAc(string sayfa)
        {
            if (formOturumID != Oturum.KullaniciID || !Yetkilendirme.SayfaYetkisi(sayfa))
            {
                MessageBox.Show(
                    "Bu ekrana erişim yetkiniz bulunmamaktadır.",
                    "Yetki Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }
            aktifSayfa = sayfa;
            baslik.Text = sayfa;

            foreach (KeyValuePair<string, Button> secenek in menu)
            {
                bool secili = secenek.Key == sayfa;

                secenek.Value.BackColor = secili ? Koyu : Soluk;
                secenek.Value.ForeColor = secili ? Color.White : Koyu;
            }

            while (icerik.Controls.Count > 0)
            {
                icerik.Controls[0].Dispose();
            }

            if (sayfa == "Ana Sayfa")
            {
                AnaSayfaOlustur();
            }
            else if (sayfa == "Garanti Sorgulama")
            {
                GarantiSayfasiOlustur();
            }
            else if (sayfa == "Müşteri Yönetimi")
            {
                MusteriSayfasiOlustur();
            }
            else if (sayfa == "Cihaz Yönetimi")
            {
                CihazSayfasiOlustur();
            }

            else if (sayfa == "Servis Kabul")
            {
                ServisSayfasiOlustur();
            }

            else if (sayfa == "Onarım Yönetimi")
            {
                OnarimSayfasiOlustur();
            }

            else if (sayfa == "Teknisyenler")
            {
                TeknisyenSayfasiOlustur();
            }

            else if (sayfa == "Stok Yönetimi")
            {
                StokSayfasiOlustur();
            }

            else if (sayfa == "Ödeme İşlemleri")
            {
                OdemeSayfasiOlustur();
            }

            else if (sayfa == "Raporlar")
            {
                RaporSayfasiOlustur();
            }

            else if (sayfa == "Kullanıcı Yönetimi")
            {
                KullaniciSayfasiOlustur();
            }

            else
            {
                BosSayfaOlustur(sayfa);
            }
        }

        private void AnaSayfaOlustur()
        {
            if (Oturum.Rol == "Teknisyen")
            {
                TeknisyenAnaSayfaOlustur();
                return;
            }
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(20),
                BackColor = Krem
            };

            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Hoş geldiniz başlığı
            Label hosgeldin = Etiket(
                "İMT Teknik Servis'e Hoş Geldiniz",
                22, Koyu, true);

            panel.Controls.Add(hosgeldin, 0, 0);

            // İstatistik kartları
            var kartlar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2
            };

            for (int i = 0; i < 3; i++)
                kartlar.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 33.33F));

            for (int i = 0; i < 2; i++)
                kartlar.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 50));

            panel.Controls.Add(kartlar, 0, 1);

            // Servis tablosunun başlığı
            panel.Controls.Add(
                Etiket("Son Servis Kayıtları", 15, Koyu, true),
                0, 2);

            // Servis kayıtlarını gösteren tablo
            var tablo = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill
            };

            tablo.EnableHeadersVisualStyles = false;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Ada;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Koyu;

            tablo.DefaultCellStyle.SelectionBackColor = Soluk;
            tablo.DefaultCellStyle.SelectionForeColor = Koyu;

            panel.Controls.Add(tablo, 0, 3);
            icerik.Controls.Add(panel);

            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    // Dashboard istatistiklerini getir.
                    using var komut = new SqlCommand(
                        "SELECT * FROM dbo.vw_AnaSayfa",
                        baglanti);

                    using (var okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            string[] adlar =
                            {
                        "Toplam Müşteri",
                        "Kayıtlı Cihaz",
                        "Aktif Servisler",
                        "Tamamlanan Servis",
                        "Kritik Stok",
                        "Bu Ay Tahsilat"
                    };

                            string[] degerler =
                            {
                        okuyucu["ToplamMusteri"].ToString() ?? "0",

                        okuyucu["ToplamCihaz"].ToString() ?? "0",

                        (Convert.ToInt32(okuyucu["BekleyenServis"]) +
                         Convert.ToInt32(okuyucu["DevamEdenServis"]))
                         .ToString(),

                        okuyucu["TamamlananServis"].ToString() ?? "0",

                        okuyucu["KritikStok"].ToString() ?? "0",

                        Convert.ToDecimal(okuyucu["BuAyGelir"])
                            .ToString("N2") + " TL"
                    };

                            for (int i = 0; i < 6; i++)
                            {
                                var kart = new Panel
                                {
                                    Dock = DockStyle.Fill,
                                    BackColor = Color.White,
                                    Margin = new Padding(6)
                                };

                                var ad = Etiket(adlar[i], 11, Koyu);
                                ad.Dock = DockStyle.Top;
                                ad.Height = 30;

                                var deger = Etiket(
                                    degerler[i], 22, Koyu, true);

                                deger.Dock = DockStyle.Fill;

                                kart.Controls.Add(deger);
                                kart.Controls.Add(ad);

                                kartlar.Controls.Add(
                                    kart, i % 3, i / 3);
                            }
                        }
                    }

                    // Son 10 servis kaydını getir.
                    string sorgu =
                        "SELECT TOP 10 ServisID, Musteri, Marka, " +
                        "Model, Durum FROM dbo.vw_ServisDetaylari " +
                        "ORDER BY KabulTarihi DESC, ServisID DESC";

                    using var adapter =
                        new SqlDataAdapter(sorgu, baglanti);

                    DataTable veriler = new DataTable();
                    adapter.Fill(veriler);

                    tablo.DataSource = veriler;

                    baglantiDurumu.Text = "Veri tabanı bağlı";
                    baglantiDurumu.ForeColor = Koyu;
                }
            }
            catch (Exception ex)
            {
                baglantiDurumu.Text = "Bağlantı veya sorgu hatası";

                MessageBox.Show("Hata: " + ex.Message);
            }
        }

        private void TeknisyenAnaSayfaOlustur()
        {
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Krem, Padding = new Padding(20), ColumnCount = 1, RowCount = 3 };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 75));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            panel.Controls.Add(Etiket("Hoş geldiniz, " + Oturum.AdSoyad, 22, Koyu, true), 0, 0);
            var ozet = Etiket("Size atanan servisler", 13, Koyu, true);
            panel.Controls.Add(ozet, 0, 1);
            var tablo = OnarimTablo(); panel.Controls.Add(tablo, 0, 2); icerik.Controls.Add(panel);
            try
            {
                if (!Oturum.TeknisyenID.HasValue) throw new UnauthorizedAccessException("Teknisyen hesabı bağlı değil.");
                using var cn = Veritabani.BaglantiOlustur(); cn.Open();
                using var cmd = new SqlCommand(@"SELECT s.ServisID AS [Servis No], c.Marka+N' '+c.Model AS [Cihaz], s.ArizaAciklamasi AS [Arıza], s.Durum FROM dbo.Servis_Kayitlari s JOIN dbo.Cihazlar c ON c.CihazID=s.CihazID WHERE s.TeknisyenID=@T ORDER BY s.KabulTarihi DESC,s.ServisID DESC", cn);
                cmd.Parameters.Add("@T", SqlDbType.Int).Value = Oturum.TeknisyenID.Value;
                using var da = new SqlDataAdapter(cmd); var dt = new DataTable(); da.Fill(dt); tablo.DataSource = dt;
                int bekleyen = 0, onarimda = 0, tamamlanan = 0;
                foreach (DataRow r in dt.Rows) { switch (Convert.ToString(r["Durum"])) { case "Bekliyor": bekleyen++; break; case "Onarımda": onarimda++; break; case "Tamamlandı": tamamlanan++; break; } }
                ozet.Text = $"Toplam: {dt.Rows.Count}   |   Bekleyen: {bekleyen}   |   Onarımda: {onarimda}   |   Tamamlanan: {tamamlanan}";
                baglantiDurumu.Text = "Veri tabanı bağlı";
            }
            catch (Exception ex) { baglantiDurumu.Text = "Sorgu hatası"; MessageBox.Show(this, ex.Message); }
        }

        private void BosSayfaOlustur(string sayfa)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Krem,
                Padding = new Padding(30)
            };

            Label sayfaBasligi = Etiket(
                sayfa, 24, Koyu, true);

            sayfaBasligi.Dock = DockStyle.Top;
            sayfaBasligi.Height = 70;

            Label aciklama = Etiket(
                "", 12, Koyu);

            aciklama.Dock = DockStyle.Top;
            aciklama.Height = 80;

            switch (sayfa)
            {
                case "Garanti Sorgulama":
                    aciklama.Text =
                        "Cihaz seri numarasından garanti sorgulama.";
                    break;

                case "Müşteri Yönetimi":
                    aciklama.Text =
                        "Müşteri, iletişim ve adres işlemleri.";
                    break;

                case "Cihaz Yönetimi":
                    aciklama.Text =
                        "Cihaz kayıtları ve servis geçmişi.";
                    break;

                case "Servis Kabul":
                    aciklama.Text =
                        "Yeni servis kaydı ve teknisyen atama.";
                    break;

                case "Onarım Yönetimi":
                    aciklama.Text =
                        "Onarım, garanti kararı ve parça işlemleri.";
                    break;

                case "Teknisyenler":
                    aciklama.Text =
                        "Teknisyen bilgileri ve iş yükleri.";
                    break;

                case "Stok Yönetimi":
                    aciklama.Text =
                        "Yedek parça ve stok takip işlemleri.";
                    break;

                case "Ödeme İşlemleri":
                    aciklama.Text =
                        "Müşteri borçları ve ödeme işlemleri.";
                    break;

                case "Raporlar":
                    aciklama.Text =
                        "Gelir ve servis istatistikleri.";
                    break;
            }

            panel.Controls.Add(aciklama);
            panel.Controls.Add(sayfaBasligi);

            icerik.Controls.Add(panel);
        }
        private Label Etiket(string metin, float boyut, Color renk, bool kalin = false)
        {
            return new Label
            {
                Text = metin,
                Font = new Font("Segoe UI", boyut,
                kalin ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = renk,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true
            };
        }

        private Button Dugme(string metin)
        {
            var b = new Button
            {
                Text = metin,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = Koyu,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Margin = new Padding(4)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void ArayuzOlustur()
        {
            var ana = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
            ana.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300));
            ana.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            ana.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(ana);

            var sol = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Ada, Padding = new Padding(14), ColumnCount = 1, RowCount = 4, Margin = Padding.Empty };
            sol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            sol.RowStyles.Add(new RowStyle(SizeType.Absolute, 150));
            sol.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            sol.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            sol.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            ana.Controls.Add(sol, 0, 0);

            // Logo: monitör ve sinyal çizgisi, harici resim gerekmez.
            var logo = new Panel { Dock = DockStyle.Fill, BackColor = Ada };
            logo.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                int x = (logo.ClientSize.Width - 64) / 2;
                using var firca = new SolidBrush(Koyu);
                using var kalem = new Pen(Color.White, 2.5f);
                e.Graphics.FillEllipse(firca, x, 4, 64, 64);
                e.Graphics.DrawRectangle(kalem, x + 15, 20, 34, 22);
                e.Graphics.DrawLine(kalem, x + 32, 42, x + 32, 50);
                e.Graphics.DrawLine(kalem, x + 23, 50, x + 41, 50);
                e.Graphics.DrawLines(kalem, new Point[] { new Point(x + 19, 31), new Point(x + 25, 31), new Point(x + 29, 25), new Point(x + 35, 36), new Point(x + 40, 31), new Point(x + 45, 31) });
            };
            var marka = Etiket("İMT TEKNİK SERVİS", 17, Koyu, true);
            marka.Dock = DockStyle.Bottom; marka.Height = 39; marka.TextAlign = ContentAlignment.MiddleCenter;
            var alt = Etiket("Cihaz Bakım ve Onarım", 10, Koyu);
            alt.Dock = DockStyle.Bottom; alt.Height = 26; alt.TextAlign = ContentAlignment.MiddleCenter;
            logo.Controls.Add(marka); logo.Controls.Add(alt);
            sol.Controls.Add(logo, 0, 0);
            sol.Controls.Add(Etiket("YÖNETİM MENÜSÜ", 9, Koyu, true), 0, 1);

            string[] adlar = { "Ana Sayfa", "Garanti Sorgulama", "Müşteri Yönetimi", "Cihaz Yönetimi", "Servis Kabul", "Onarım Yönetimi", "Teknisyenler", "Stok Yönetimi", "Ödeme İşlemleri", "Raporlar", "Kullanıcı Yönetimi" };
            var izinli = new List<string>();
            foreach (string ad in adlar)
                if (Yetkilendirme.SayfaYetkisi(ad)) izinli.Add(ad);
            int satir = Math.Max(1, (izinli.Count + 1) / 2);
            var grid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = satir + 1, Margin = Padding.Empty };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            for (int i = 0; i < satir; i++) grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / satir));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            for (int i = 0; i < izinli.Count; i++)
            {
                string ad = izinli[i];
                Button b = Dugme(ad);
                b.BackColor = Soluk; b.ForeColor = Koyu;
                b.Click += (sender, e) => SayfaAc(ad);
                menu.Add(ad, b);
                grid.Controls.Add(b, i % 2, i / 2);
            }
            var cikis = Dugme("Oturumu Kapat");
            cikis.Click += (_, _) => {
                if (MessageBox.Show(this, "Oturum kapatılsın mı?", "Oturum", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                OturumKapatildi = true;
                Close();
            };
            grid.Controls.Add(cikis, 0, satir); grid.SetColumnSpan(cikis, 2);
            sol.Controls.Add(grid, 0, 2);
            var oturumPanel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            oturumPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            oturumPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            oturumPanel.Controls.Add(Etiket(Oturum.KullaniciAdi + " | " + Oturum.Rol, 10, Koyu, true), 0, 0);
            baglantiDurumu.Text = "Bağlantı bekleniyor";
            baglantiDurumu.Dock = DockStyle.Fill; baglantiDurumu.ForeColor = Koyu;
            oturumPanel.Controls.Add(baglantiDurumu, 0, 1);
            sol.Controls.Add(oturumPanel, 0, 3);

            // Sağ ana panel
            var sag = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Krem
            };

            sag.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            sag.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65));

            sag.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            // Üst başlık paneli
            var ust = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.White,
                Padding = new Padding(20, 5, 20, 5)
            };

            ust.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            ust.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 110));

            baslik.Text = "Ana Sayfa";
            baslik.Dock = DockStyle.Fill;
            baslik.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            baslik.ForeColor = Koyu;
            baslik.TextAlign = ContentAlignment.MiddleLeft;

            Button yenile = Dugme("Yenile");

            yenile.Click += (sender, e) =>
                SayfaAc(aktifSayfa);

            ust.Controls.Add(baslik, 0, 0);
            ust.Controls.Add(yenile, 1, 0);

            // Sayfaların görüntüleneceği alan
            icerik.Dock = DockStyle.Fill;
            icerik.BackColor = Krem;

            sag.Controls.Add(ust, 0, 0);
            sag.Controls.Add(icerik, 0, 1);

            ana.Controls.Add(sag, 1, 0);
        }
    }
}