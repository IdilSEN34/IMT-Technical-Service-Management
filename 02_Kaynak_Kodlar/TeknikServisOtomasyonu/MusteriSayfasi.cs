using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;

namespace TeknikServisOtomasyonu
{
    public partial class Form1
    {
        private void MusteriSayfasiOlustur()
        {
            int seciliMusteriID = 0;

            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Krem,
                Padding = new Padding(20),
                ColumnCount = 1,
                RowCount = 7
            };

            panel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            panel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 40));

            panel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            panel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 45));

            panel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            panel.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 40));

            panel.RowStyles.Add(
                new RowStyle(SizeType.Percent, 55));

            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));

            // Sayfa basligi
            panel.Controls.Add(
                Etiket("Müşteri Kayıtları", 20, Koyu, true),
                0, 0);

            // Arama paneli
            var aramaPaneli = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };

            aramaPaneli.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            aramaPaneli.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 160));

            var txtAra = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 13),
                PlaceholderText = "Ad, soyad veya telefon ara...",
                MaxLength = 200
            };

            Button btnYeni = Dugme("Yeni Müşteri");

            aramaPaneli.Controls.Add(txtAra, 0, 0);
            aramaPaneli.Controls.Add(btnYeni, 1, 0);

            panel.Controls.Add(aramaPaneli, 0, 1);

            // Musteri tablosu
            DataGridView dgvMusteriler = MusteriTablosuOlustur();

            panel.Controls.Add(dgvMusteriler, 0, 2);

            // Islem butonlari
            var islemler = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1
            };

            for (int i = 0; i < 3; i++)
            {
                islemler.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 33.33F));
            }

            Button btnDuzenle = Dugme("Müşteriyi Düzenle");
            Button btnSil = Dugme("Müşteriyi Sil");
            Button btnListele = Dugme("Listeyi Yenile");

            btnSil.BackColor =
                ColorTranslator.FromHtml("#B85C5C");

            islemler.Controls.Add(btnDuzenle, 0, 0);
            islemler.Controls.Add(btnSil, 1, 0);
            islemler.Controls.Add(btnListele, 2, 0);

            panel.Controls.Add(islemler, 0, 3);

            Label lblSecili = Etiket(
                "Müşteri detayları", 14, Koyu, true);

            panel.Controls.Add(lblSecili, 0, 4);

            // Musteri detay sekmeleri
            var sekmeler = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10)
            };

            string[] sekmeAdlari =
            {
                "İletişim",
                "Adresler",
                "Cihazlar",
                "Servis Geçmişi",
                "Borç ve Ödemeler"
            };

            DataGridView[] detayTablolari =
                new DataGridView[sekmeAdlari.Length];

            for (int i = 0; i < sekmeAdlari.Length; i++)
            {
                var sekme = new TabPage(sekmeAdlari[i]);

                sekme.BackColor = Color.White;

                detayTablolari[i] = MusteriTablosuOlustur();

                sekme.Controls.Add(detayTablolari[i]);

                sekmeler.TabPages.Add(sekme);
            }

            panel.Controls.Add(sekmeler, 0, 5);

            var detayIslemleri = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1
            };
            for (int i = 0; i < 3; i++)
                detayIslemleri.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 100f / 3));

            Button btnDetayEkle = Dugme("Yeni İletişim");
            Button btnDetayDuzenle = Dugme("İletişimi Düzenle");
            Button btnDetaySil = Dugme("İletişimi Sil");
            btnDetaySil.BackColor = ColorTranslator.FromHtml("#B85C5C");
            detayIslemleri.Controls.Add(btnDetayEkle, 0, 0);
            detayIslemleri.Controls.Add(btnDetayDuzenle, 1, 0);
            detayIslemleri.Controls.Add(btnDetaySil, 2, 0);
            panel.Controls.Add(detayIslemleri, 0, 6);

            void DetayButonlariniGuncelle()
            {
                int index = sekmeler.SelectedIndex;
                bool detayDuzenlenebilir = index == 0 || index == 1;
                bool musteriVar = seciliMusteriID != 0;
                bool kayitVar = detayDuzenlenebilir &&
                    detayTablolari[index].SelectedRows.Count == 1;

                detayIslemleri.Visible = detayDuzenlenebilir || index == 2;
                btnDetayDuzenle.Visible = detayDuzenlenebilir;
                btnDetaySil.Visible = detayDuzenlenebilir;
                detayIslemleri.SetColumnSpan(btnDetayEkle, index == 2 ? 3 : 1);
                btnDetayEkle.Enabled = musteriVar;
                btnDetayDuzenle.Enabled = musteriVar && kayitVar;
                btnDetaySil.Enabled = musteriVar && kayitVar;
                btnDuzenle.Enabled = musteriVar;
                btnSil.Enabled = musteriVar;

                if (index == 0)
                {
                    btnDetayEkle.Text = "Yeni İletişim";
                    btnDetayDuzenle.Text = "İletişimi Düzenle";
                    btnDetaySil.Text = "İletişimi Sil";
                }
                else if (index == 1)
                {
                    btnDetayEkle.Text = "Yeni Adres";
                    btnDetayDuzenle.Text = "Adresi Düzenle";
                    btnDetaySil.Text = "Adresi Sil";
                }
                else if (index == 2)
                {
                    btnDetayEkle.Text = "Yeni Cihaz Ekle";
                }
            }

            bool listeYukleniyor = false;

            // Musterileri listeleme fonksiyonu
            void Listele()
            {
                listeYukleniyor = true;
                seciliMusteriID = 0;

                lblSecili.Text = "Müşteri detayları";

                foreach (var tablo in detayTablolari)
                    tablo.DataSource = null;

                try
                {
                    using var baglanti =
                        Veritabani.BaglantiOlustur();

                    string sorgu = @"
                        SELECT
                            m.MusteriID,
                            m.Ad,
                            m.Soyad
                        FROM dbo.Musteriler m
                        WHERE
                            (m.Ad + N' ' + m.Soyad)
                                LIKE @Arama
                            OR EXISTS
                            (
                                SELECT 1
                                FROM dbo.Musteri_Iletisim i
                                WHERE i.MusteriID = m.MusteriID
                                AND i.Deger LIKE @Arama
                            )
                        ORDER BY m.MusteriID ASC";

                    using var komut =
                        new SqlCommand(sorgu, baglanti);

                    komut.Parameters.Add(
                        "@Arama", SqlDbType.NVarChar, 202
                    ).Value = "%" + txtAra.Text.Trim() + "%";

                    using var adapter =
                        new SqlDataAdapter(komut);

                    DataTable veriler = new DataTable();

                    adapter.Fill(veriler);
                    dgvMusteriler.DataSource = veriler;

                    foreach (DataGridViewColumn kolon in dgvMusteriler.Columns)
                    {
                        kolon.SortMode =
                            DataGridViewColumnSortMode.NotSortable;
                    }

                    dgvMusteriler.ClearSelection();

                    baglantiDurumu.Text = "Veri tabanı bağlı";
                }
                catch (Exception ex)
                {
                    dgvMusteriler.DataSource = null;
                    MessageBox.Show(
                        "Müşteri listeleme hatası: " + ex.Message);
                }
                finally
                {
                    listeYukleniyor = false;
                    DetayButonlariniGuncelle();
                }
            }

            // Secilen musterinin detaylarini getir
            void DetaylariGetir()
            {
                if (seciliMusteriID == 0)
                    return;

                string[] sorgular =
                {
                    @"SELECT IletisimID, Tur, Deger
                      FROM dbo.Musteri_Iletisim
                      WHERE MusteriID = @ID",

                    @"SELECT AdresID, AdresTuru, Il, Ilce,
                             Mahalle, CaddeSokak,
                             BinaNo, DaireNo, PostaKodu
                      FROM dbo.Musteri_Adresleri
                      WHERE MusteriID = @ID",

                    @"SELECT CihazID, CihazTuru,
                             Marka, Model, SeriNo
                      FROM dbo.Cihazlar
                      WHERE MusteriID = @ID",

                    @"SELECT s.ServisID, c.Marka, c.Model,
                             s.ArizaAciklamasi,
                             s.KabulTarihi, s.Durum
                      FROM dbo.Servis_Kayitlari s
                      INNER JOIN dbo.Cihazlar c
                          ON s.CihazID = c.CihazID
                      WHERE c.MusteriID = @ID
                      ORDER BY s.KabulTarihi DESC",

                    @"SELECT b.ServisID,
                             b.MusteriBorcu,
                             b.Odenen,
                             b.KalanBorc
                      FROM dbo.vw_ServisBorcDurumu b
                      INNER JOIN dbo.Cihazlar c
                          ON b.CihazID = c.CihazID
                      WHERE c.MusteriID = @ID"
                };

                int index = sekmeler.SelectedIndex;
                if (index < 0 || index >= detayTablolari.Length)
                    return;

                detayTablolari[index].DataSource = null;
                try
                {
                    using var baglanti =
                        Veritabani.BaglantiOlustur();

                    using var komut = new SqlCommand(
                        sorgular[index], baglanti);

                    komut.Parameters.Add(
                        "@ID", SqlDbType.Int
                    ).Value = seciliMusteriID;

                    using var adapter =
                        new SqlDataAdapter(komut);

                    DataTable veriler = new DataTable();

                    adapter.Fill(veriler);

                    detayTablolari[index].DataSource = veriler;
                    detayTablolari[index].ClearSelection();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Detay sorgulama hatası: " + ex.Message);
                }
                finally
                {
                    DetayButonlariniGuncelle();
                }
            }

            // Fare ve klavye ile müşteri seçimi
            dgvMusteriler.SelectionChanged += (sender, e) =>
            {
                if (listeYukleniyor || panel.Disposing || panel.IsDisposed)
                    return;

                seciliMusteriID = 0;
                foreach (var tablo in detayTablolari)
                    tablo.DataSource = null;

                if (dgvMusteriler.SelectedRows.Count == 1)
                {
                    var satir = dgvMusteriler.SelectedRows[0];
                    seciliMusteriID = Convert.ToInt32(
                        satir.Cells["MusteriID"].Value);
                    lblSecili.Text = satir.Cells["Ad"].Value + " " +
                        satir.Cells["Soyad"].Value + " - Müşteri Detayları";
                    DetaylariGetir();
                }
                else
                    lblSecili.Text = "Müşteri detayları";

                DetayButonlariniGuncelle();
            };

            sekmeler.SelectedIndexChanged += (sender, e) =>
            {
                if (panel.Disposing || panel.IsDisposed) return;
                DetaylariGetir();
                DetayButonlariniGuncelle();
            };

            foreach (var tablo in detayTablolari)
                tablo.SelectionChanged += (s, e) =>
                {
                    if (!panel.Disposing && !panel.IsDisposed)
                        DetayButonlariniGuncelle();
                };

            txtAra.TextChanged += (sender, e) =>
                Listele();

            btnListele.Click += (sender, e) =>
                Listele();

            // Yeni musteri ekleme
            btnYeni.Click += (sender, e) =>
            {
                if (MusteriKayitFormu(0, "", ""))
                    Listele();
            };

            // Musteri duzenleme
            btnDuzenle.Click += (sender, e) =>
            {
                if (seciliMusteriID == 0 ||
                    dgvMusteriler.SelectedRows.Count != 1)
                {
                    MessageBox.Show(
                        "Lütfen bir müşteri seçiniz.");

                    return;
                }

                var satir = dgvMusteriler.SelectedRows[0];

                string ad = Convert.ToString(
                    satir.Cells["Ad"].Value) ?? "";

                string soyad = Convert.ToString(
                    satir.Cells["Soyad"].Value) ?? "";

                int eskiID = seciliMusteriID;
                int ilkSatir = dgvMusteriler.FirstDisplayedScrollingRowIndex;

                if (MusteriKayitFormu(eskiID, ad, soyad))
                {
                    Listele();

                    foreach (DataGridViewRow row in dgvMusteriler.Rows)
                    {
                        if (Convert.ToInt32(
                            row.Cells["MusteriID"].Value) == eskiID)
                        {
                            dgvMusteriler.CurrentCell = row.Cells["Ad"];
                            row.Selected = true;
                            break;
                        }
                    }

                    if (ilkSatir >= 0 &&
                        ilkSatir < dgvMusteriler.Rows.Count)
                    {
                        dgvMusteriler.FirstDisplayedScrollingRowIndex =
                            ilkSatir;
                    }
                }
            };

            // Musteri silme
            btnSil.Click += (sender, e) =>
            {
                if (seciliMusteriID == 0)
                {
                    MessageBox.Show(
                        "Lütfen bir müşteri seçiniz.");

                    return;
                }

                if (MusteriSil(seciliMusteriID))
                    Listele();
            };

            btnDetayEkle.Click += (s, e) =>
            {
                if (seciliMusteriID == 0) return;
                bool sonuc = false;
                switch (sekmeler.SelectedIndex)
                {
                    case 0:
                        sonuc = IletisimFormu(seciliMusteriID);
                        break;
                    case 1:
                        sonuc = AdresFormu(seciliMusteriID);
                        break;
                    case 2:
                        sonuc = CihazKayitFormu(0, seciliMusteriID) != 0;
                        break;
                }
                if (sonuc) DetaylariGetir();
            };

            btnDetayDuzenle.Click += (s, e) =>
            {
                int index = sekmeler.SelectedIndex;
                if (seciliMusteriID == 0 || (index != 0 && index != 1)) return;
                var tablo = detayTablolari[index];
                if (tablo.SelectedRows.Count != 1) return;
                var satir = tablo.SelectedRows[0];
                bool sonuc;
                if (index == 0)
                {
                    sonuc = IletisimFormu(seciliMusteriID,
                        Convert.ToInt32(satir.Cells["IletisimID"].Value),
                        Convert.ToString(satir.Cells["Tur"].Value) ?? "",
                        Convert.ToString(satir.Cells["Deger"].Value) ?? "");
                }
                else
                    sonuc = AdresFormu(seciliMusteriID, satir);
                if (sonuc) DetaylariGetir();
            };

            btnDetaySil.Click += (s, e) =>
            {
                int index = sekmeler.SelectedIndex;
                if (seciliMusteriID == 0 || (index != 0 && index != 1)) return;
                var tablo = detayTablolari[index];
                if (tablo.SelectedRows.Count != 1) return;
                bool iletisimMi = index == 0;
                string sutun = iletisimMi ? "IletisimID" : "AdresID";
                int id = Convert.ToInt32(tablo.SelectedRows[0].Cells[sutun].Value);
                if (MusteriDetaySil(seciliMusteriID, id, iletisimMi))
                    DetaylariGetir();
            };

            DetayButonlariniGuncelle();
            icerik.Controls.Add(panel);

            Listele();
        }

        // Ortak tablo tasarimi
        private DataGridView MusteriTablosuOlustur()
        {
            var tablo = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill
            };

            tablo.EnableHeadersVisualStyles = false;

            tablo.ColumnHeadersDefaultCellStyle.BackColor = Ada;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Koyu;

            tablo.DefaultCellStyle.SelectionBackColor = Soluk;
            tablo.DefaultCellStyle.SelectionForeColor = Koyu;

            tablo.AlternatingRowsDefaultCellStyle.BackColor = Krem;

            return tablo;
        }

        // Yeni musteri veya duzenleme penceresi
        private bool MusteriKayitFormu(
            int musteriID, string ad, string soyad)
        {
            using var pencere = new Form
            {
                Text = musteriID == 0
                    ? "Yeni Müşteri"
                    : "Müşteri Düzenle",

                StartPosition =
                    FormStartPosition.CenterParent,

                ClientSize = new Size(440, 290),
                BackColor = Krem,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblBaslik = new Label
            {
                Text = pencere.Text,
                Location = new Point(25, 15),
                Size = new Size(390, 40),
                ForeColor = Koyu,
                Font = new Font("Segoe UI", 20, FontStyle.Bold)
            };

            var lblAd = new Label
            {
                Text = "Ad",
                Location = new Point(25, 70),
                AutoSize = true
            };

            var txtAd = new TextBox
            {
                Text = ad,
                Location = new Point(25, 95),
                Width = 390,
                MaxLength = 50,
                Font = new Font("Segoe UI", 12)
            };

            var lblSoyad = new Label
            {
                Text = "Soyad",
                Location = new Point(25, 135),
                AutoSize = true
            };

            var txtSoyad = new TextBox
            {
                Text = soyad,
                Location = new Point(25, 160),
                Width = 390,
                MaxLength = 50,
                Font = new Font("Segoe UI", 12)
            };

            Button btnKaydet = Dugme("Kaydet");

            btnKaydet.Dock = DockStyle.None;
            btnKaydet.Location = new Point(215, 220);
            btnKaydet.Size = new Size(200, 45);

            Button btnVazgec = Dugme("Vazgeç");

            btnVazgec.Dock = DockStyle.None;
            btnVazgec.Location = new Point(25, 220);
            btnVazgec.Size = new Size(170, 45);
            btnVazgec.BackColor = Ada;
            btnVazgec.ForeColor = Koyu;

            btnVazgec.Click += (sender, e) =>
                pencere.Close();

            btnKaydet.Click += (sender, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text) ||
                    string.IsNullOrWhiteSpace(txtSoyad.Text))
                {
                    MessageBox.Show(
                        "Ad ve soyad boş bırakılamaz.");

                    return;
                }
                if (!Regex.IsMatch(txtAd.Text.Trim(),
    @"^\p{L}+(?:[ '\-]\p{L}+)*$"))
                {
                    MessageBox.Show(
                        "Müşteri adı sayı veya geçersiz karakter içeremez.");

                    txtAd.Focus();
                    return;
                }

                if (!Regex.IsMatch(txtSoyad.Text.Trim(),
                    @"^\p{L}+(?:[ '\-]\p{L}+)*$"))
                {
                    MessageBox.Show(
                        "Müşteri soyadı sayı veya geçersiz karakter içeremez.");

                    txtSoyad.Focus();
                    return;
                }
                try
                {
                    using var baglanti =
                        Veritabani.BaglantiOlustur();

                    baglanti.Open();

                    string sorgu;

                    if (musteriID == 0)
                    {
                        sorgu = @"INSERT INTO dbo.Musteriler
                                  (Ad, Soyad)
                                  VALUES (@Ad, @Soyad)";
                    }
                    else
                    {
                        sorgu = @"UPDATE dbo.Musteriler
                                  SET Ad = @Ad,
                                      Soyad = @Soyad
                                  WHERE MusteriID = @ID";
                    }

                    using var komut =
                        new SqlCommand(sorgu, baglanti);

                    komut.Parameters.Add(
                        "@Ad", SqlDbType.NVarChar, 50
                    ).Value = txtAd.Text.Trim();

                    komut.Parameters.Add(
                        "@Soyad", SqlDbType.NVarChar, 50
                    ).Value = txtSoyad.Text.Trim();

                    if (musteriID != 0)
                    {
                        komut.Parameters.Add(
                            "@ID", SqlDbType.Int
                        ).Value = musteriID;
                    }

                    int sonuc = komut.ExecuteNonQuery();

                    if (sonuc == 0)
                    {
                        MessageBox.Show(
                            "Müşteri kaydı bulunamadı.");
                        return;
                    }

                    MessageBox.Show(
                        "Müşteri başarıyla kaydedildi.");

                    pencere.DialogResult = DialogResult.OK;
                    pencere.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Kayıt hatası: " + ex.Message);
                }
            };

            pencere.Controls.AddRange(new Control[]
            {
                lblBaslik,
                lblAd,
                txtAd,
                lblSoyad,
                txtSoyad,
                btnKaydet,
                btnVazgec
            });

            pencere.AcceptButton = btnKaydet;
            pencere.CancelButton = btnVazgec;

            return pencere.ShowDialog(this) == DialogResult.OK;
        }

        // Musteri silme fonksiyonu
        private bool MusteriSil(int musteriID)
        {
            DialogResult onay = MessageBox.Show(
                "Seçilen müşteriyi silmek istiyor musunuz?",
                "Müşteri Silme",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (onay != DialogResult.Yes)
                return false;

            try
            {
                using var baglanti =
                    Veritabani.BaglantiOlustur();

                baglanti.Open();

                string sorgu = @"
                    DELETE FROM dbo.Musteriler
                    WHERE MusteriID = @ID

                    AND NOT EXISTS
                    (
                        SELECT 1 FROM dbo.Cihazlar
                        WHERE MusteriID = @ID
                    )

                    AND NOT EXISTS
                    (
                        SELECT 1 FROM dbo.Musteri_Iletisim
                        WHERE MusteriID = @ID
                    )

                    AND NOT EXISTS
                    (
                        SELECT 1 FROM dbo.Musteri_Adresleri
                        WHERE MusteriID = @ID
                    )";

                using var komut =
                    new SqlCommand(sorgu, baglanti);

                komut.Parameters.Add(
                    "@ID", SqlDbType.Int
                ).Value = musteriID;

                int sonuc = komut.ExecuteNonQuery();

                if (sonuc == 0)
                {
                    MessageBox.Show(
                        "Müşterinin ilişkili kayıtları var " +
                        "veya müşteri bulunamadı. Silinmedi.");

                    return false;
                }

                MessageBox.Show("Müşteri silindi.");

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Silme hatası: " + ex.Message);

                return false;
            }
        }
    }
}