using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TeknikServisOtomasyonu
{
    public partial class Form1
    {
        private void GarantiSayfasiOlustur()
        {
            // Sayfanın genel düzeni
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Krem,
                Padding = new Padding(25),
                ColumnCount = 1,
                RowCount = 6
            };

            panel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 300));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            // Sayfa başlığı
            panel.Controls.Add(
                Etiket("Cihaz Garanti Sorgulama", 23, Koyu, true),
                0, 0);

            panel.Controls.Add(
                Etiket("Cihazın seri numarasını girerek garanti bilgilerini sorgulayın.",
                11, Koyu), 0, 1);

            // Arama alanı
            var aramaPaneli = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(0, 10, 0, 10)
            };

            aramaPaneli.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            aramaPaneli.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 170));

            aramaPaneli.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 100));

            // Seri numarası giriş kutusu
            var txtSeriNo = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 15),
                PlaceholderText = "Seri numarası (Örn. AC001)",
                MaxLength = 50
            };

            Button btnSorgula = Dugme("Garanti Sorgula");
            Button btnTemizle = Dugme("Temizle");

            btnTemizle.BackColor = Ada;
            btnTemizle.ForeColor = Koyu;

            aramaPaneli.Controls.Add(txtSeriNo, 0, 0);
            aramaPaneli.Controls.Add(btnSorgula, 1, 0);
            aramaPaneli.Controls.Add(btnTemizle, 2, 0);

            panel.Controls.Add(aramaPaneli, 0, 2);

            // Garanti bilgilerinin gösterileceği alan
            var sonucPaneli = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            var lblSonuc = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 12),
                ForeColor = Koyu,
                Text = "Henüz sorgulama yapılmadı."
            };

            var lblGarantiDurumu = new Label
            {
                Dock = DockStyle.Top,
                Height = 45,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Koyu,
                Text = "Garanti Bilgileri"
            };

            sonucPaneli.Controls.Add(lblSonuc);
            sonucPaneli.Controls.Add(lblGarantiDurumu);

            panel.Controls.Add(sonucPaneli, 0, 3);

            // Servis geçmişi başlığı
            panel.Controls.Add(
                Etiket("Cihazın Geçmiş Servis Kayıtları",
                15, Koyu, true), 0, 4);

            // Servis geçmişinin gösterileceği tablo
            var dgvGecmis = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect
            };

            dgvGecmis.EnableHeadersVisualStyles = false;

            dgvGecmis.ColumnHeadersDefaultCellStyle.BackColor = Ada;
            dgvGecmis.ColumnHeadersDefaultCellStyle.ForeColor = Koyu;

            dgvGecmis.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgvGecmis.DefaultCellStyle.SelectionBackColor = Soluk;
            dgvGecmis.DefaultCellStyle.SelectionForeColor = Koyu;

            dgvGecmis.AlternatingRowsDefaultCellStyle.BackColor = Krem;

            panel.Controls.Add(dgvGecmis, 0, 5);

            // Sorgula butonunun görevi
            btnSorgula.Click += (sender, e) =>
            {
                GarantiSorgula(
                    txtSeriNo.Text,
                    lblGarantiDurumu,
                    lblSonuc,
                    dgvGecmis);
            };

            // Temizle butonunun görevi
            btnTemizle.Click += (sender, e) =>
            {
                txtSeriNo.Clear();

                lblGarantiDurumu.Text = "Garanti Bilgileri";
                lblGarantiDurumu.ForeColor = Koyu;

                lblSonuc.Text = "Henüz sorgulama yapılmadı.";

                dgvGecmis.DataSource = null;

                txtSeriNo.Focus();
            };

            // Enter tuşuna basınca da sorgulama yapar.
            txtSeriNo.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnSorgula.PerformClick();
                }
            };

            // Hazırlanan sayfayı ana içerik alanına ekle.
            icerik.Controls.Add(panel);
        }

        // SQL Server üzerinden garanti sorgulaması yapar.
        private void GarantiSorgula(
            string seriNo,
            Label lblDurum,
            Label lblSonuc,
            DataGridView dgvGecmis)
        {
            seriNo = seriNo.Trim();

            // Önceki sorgunun sonuçlarını temizle.
            dgvGecmis.DataSource = null;
            lblDurum.ForeColor = Koyu;
            lblSonuc.Text = "";

            // Boş seri numarası kontrolü
            if (string.IsNullOrWhiteSpace(seriNo))
            {
                lblDurum.Text = "Seri numarası gerekli";

                MessageBox.Show(
                    "Lütfen cihazın seri numarasını giriniz.");

                return;
            }

            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu =
                        "SELECT * FROM dbo.vw_GarantiSorgulama " +
                        "WHERE SeriNo = @SeriNo";

                    using var komut =
                        new SqlCommand(sorgu, baglanti);

                    // Parametreli sorgu ile güvenli veri girişi
                    komut.Parameters.Add(
                        "@SeriNo", SqlDbType.NVarChar, 50
                    ).Value = seriNo;

                    int cihazID;

                    using (var okuyucu = komut.ExecuteReader())
                    {
                        // Cihaz bulunamadıysa
                        if (!okuyucu.Read())
                        {
                            lblDurum.Text = "Cihaz bulunamadı";

                            lblDurum.ForeColor =
                                  ColorTranslator.FromHtml("#B85C5C");
                            lblSonuc.Text =
                                "Girilen seri numarası sistemde kayıtlı değil.";

                            return;
                        }

                        cihazID =
                            Convert.ToInt32(okuyucu["CihazID"]);

                        string durum =
                            Convert.ToString(
                                okuyucu["GarantiDurumu"]) ?? "";

                        string satinAlma =
                            okuyucu["SatinAlmaTarihi"] == DBNull.Value
                            ? "Bilinmiyor"
                            : Convert.ToDateTime(
                                okuyucu["SatinAlmaTarihi"])
                                .ToString("dd.MM.yyyy");

                        string garantiBitis =
                            okuyucu["GarantiBitisTarihi"] == DBNull.Value
                            ? "Bilinmiyor"
                            : Convert.ToDateTime(
                                okuyucu["GarantiBitisTarihi"])
                                .ToString("dd.MM.yyyy");

                        string kalanGun =
                            okuyucu["KalanGun"] == DBNull.Value
                            ? "Bilinmiyor"
                            : okuyucu["KalanGun"].ToString() + " gün";

                        lblDurum.Text = durum;

                        // Garanti durumuna göre renk belirle.
                        if (durum == "Garanti devam ediyor")
                        {
                            lblDurum.ForeColor =
                                ColorTranslator.FromHtml("#40533A");
                        }
                        else if (durum == "Garanti bitmiş")
                        {
                            lblDurum.ForeColor =
                                ColorTranslator.FromHtml("#B85C5C");
                        }
                        else
                        {
                            lblDurum.ForeColor =
                                ColorTranslator.FromHtml("#A78035");
                        }

                        // Cihaz bilgilerini göster.
                        lblSonuc.Text =
                            "Müşteri: " + okuyucu["Musteri"] + "\n" +
                            "Cihaz Türü: " + okuyucu["CihazTuru"] + "\n" +
                            "Marka / Model: " + okuyucu["Marka"] +
                            " " + okuyucu["Model"] + "\n" +
                            "Seri Numarası: " + okuyucu["SeriNo"] + "\n" +
                            "Satın Alma Tarihi: " + satinAlma + "\n" +
                            "Garanti Bitiş Tarihi: " + garantiBitis + "\n" +
                            "Kalan Garanti Süresi: " + kalanGun;
                    }

                    // Cihazın geçmiş servis kayıtlarını getir.
                    string gecmisSorgusu = @"
                        SELECT
                            ServisID AS [Servis No],
                            ArizaAciklamasi AS [Arıza],
                            KabulTarihi AS [Kabul Tarihi],
                            Durum,
                            CASE
                                WHEN GarantiKapsaminda = 1
                                    THEN N'Garanti kapsamında'
                                WHEN GarantiKapsaminda = 0
                                    THEN N'Garanti dışında'
                                ELSE N'İnceleniyor'
                            END AS [Garanti Kararı]
                        FROM dbo.Servis_Kayitlari
                        WHERE CihazID = @CihazID
                        ORDER BY KabulTarihi DESC, ServisID DESC";

                    using var gecmisKomutu =
                        new SqlCommand(gecmisSorgusu, baglanti);

                    gecmisKomutu.Parameters.Add(
                        "@CihazID", SqlDbType.Int
                    ).Value = cihazID;

                    using var adapter =
                        new SqlDataAdapter(gecmisKomutu);

                    DataTable tablo = new DataTable();

                    adapter.Fill(tablo);

                    dgvGecmis.DataSource = tablo;

                    baglantiDurumu.Text = "Veri tabanı bağlı";
                }
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Sorgulama hatası";
                lblDurum.ForeColor = Color.IndianRed;

                MessageBox.Show(
                    "Garanti sorgulama hatası: " + ex.Message);
            }
        }
    }
}