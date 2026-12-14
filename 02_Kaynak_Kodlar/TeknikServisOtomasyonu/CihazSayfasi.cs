using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TeknikServisOtomasyonu
{
    public partial class Form1
    {

        private DataGridView CihazTablosuOlustur()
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
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            tablo.EnableHeadersVisualStyles = false;

            tablo.ColumnHeadersDefaultCellStyle.BackColor = Ada;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = Koyu;

            tablo.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            tablo.DefaultCellStyle.SelectionBackColor = Soluk;
            tablo.DefaultCellStyle.SelectionForeColor = Koyu;

            tablo.AlternatingRowsDefaultCellStyle.BackColor = Krem;

            return tablo;
        }

        private void CihazSayfasiOlustur(int musteriID = 0)
        {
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

            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 95));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 45));

            panel.Controls.Add(
                Etiket("Kayıtlı Cihazlar", 20, Koyu, true),
                0, 0);

            // Arama paneli
            var arama = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1
            };

            arama.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            arama.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 160));

            var txtAra = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 13),
                PlaceholderText = "Marka, model, seri no veya müşteri...",
                MaxLength = 100
            };

            Button btnYeni = Dugme("Yeni Cihaz");

            arama.Controls.Add(txtAra, 0, 0);
            arama.Controls.Add(btnYeni, 1, 0);

            panel.Controls.Add(arama, 0, 1);

            // Cihaz listesi
            var dgvCihazlar = CihazTablosuOlustur();

            panel.Controls.Add(dgvCihazlar, 0, 2);

            // İşlem butonları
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

            Button btnDuzenle = Dugme("Cihazı Düzenle");
            Button btnSil = Dugme("Cihazı Sil");
            Button btnYenile = Dugme("Listeyi Yenile");

            btnSil.BackColor =
                ColorTranslator.FromHtml("#B85C5C");

            islemler.Controls.Add(btnDuzenle, 0, 0);
            islemler.Controls.Add(btnSil, 1, 0);
            islemler.Controls.Add(btnYenile, 2, 0);

            panel.Controls.Add(islemler, 0, 3);

            // Garanti bilgileri
            var lblGaranti = new Label
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                ForeColor = Koyu,
                Font = new Font("Segoe UI", 11),
                Padding = new Padding(12),
                Text = "Garanti bilgileri için cihaz seçiniz."
            };

            panel.Controls.Add(lblGaranti, 0, 4);

            panel.Controls.Add(
                Etiket("Cihazın Servis Geçmişi", 15, Koyu, true),
                0, 5);

            var dgvGecmis = CihazTablosuOlustur();

            panel.Controls.Add(dgvGecmis, 0, 6);

            bool listeYukleniyor = false;
            int listeSurumu = 0;
            int detaySurumu = 0;
            bool SayfaAcik() => !panel.IsDisposed && !panel.Disposing;

            int SeciliCihazID()
            {
                if (!SayfaAcik() || dgvCihazlar.SelectedRows.Count != 1)
                    return 0;
                var satir = dgvCihazlar.SelectedRows[0];
                if (!dgvCihazlar.Columns.Contains("CihazID")) return 0;
                object? deger = satir.Cells["CihazID"].Value;
                return deger is int id ? id : 0;
            }

            async Task DetayGetir()
            {
                if (!SayfaAcik() || listeYukleniyor) return;
                int surum = ++detaySurumu;
                int id = SeciliCihazID();
                dgvGecmis.DataSource = null;
                lblGaranti.ForeColor = Koyu;
                btnDuzenle.Enabled = btnSil.Enabled = id != 0;
                lblGaranti.Text = id == 0 ? "Lütfen bir cihaz seçiniz." : "Cihaz bilgileri yükleniyor...";
                if (id == 0) return;
                try
                {
                    var sonuc = await Task.Run(() =>
                    {
                        using var baglanti = Veritabani.BaglantiOlustur();
                        baglanti.Open();
                        using var komut = new SqlCommand(@"
                            SELECT SatinAlmaTarihi, GarantiBitisTarihi,
                                   GarantiDurumu, KalanGun
                            FROM dbo.vw_GarantiSorgulama WHERE CihazID = @ID", baglanti);
                        komut.CommandTimeout = 10;
                        komut.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                        var garanti = new DataTable();
                        using (var adapter = new SqlDataAdapter(komut)) adapter.Fill(garanti);
                        using var gecmisKomutu = new SqlCommand(@"
                            SELECT ServisID AS [Servis No], ArizaAciklamasi AS [Arıza],
                                   KabulTarihi AS [Kabul Tarihi], TeslimTarihi AS [Teslim Tarihi], Durum
                            FROM dbo.Servis_Kayitlari WHERE CihazID = @ID
                            ORDER BY KabulTarihi DESC, ServisID DESC", baglanti);
                        gecmisKomutu.CommandTimeout = 10;
                        gecmisKomutu.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                        var gecmis = new DataTable();
                        using (var adapter = new SqlDataAdapter(gecmisKomutu)) adapter.Fill(gecmis);
                        return (garanti, gecmis);
                    });
                    if (!SayfaAcik() || surum != detaySurumu || id != SeciliCihazID()) return;
                    dgvGecmis.DataSource = sonuc.gecmis;
                    if (sonuc.garanti.Rows.Count == 0)
                    {
                        lblGaranti.Text = "Cihaz bulunamadı.";
                        return;
                    }
                    var satir = sonuc.garanti.Rows[0];
                    string durum = Convert.ToString(satir["GarantiDurumu"]) ?? "";
                    string Tarih(string kolon) => satir.IsNull(kolon) ? "Bilinmiyor" : Convert.ToDateTime(satir[kolon]).ToString("dd.MM.yyyy");
                    string kalan = satir.IsNull("KalanGun") ? "Bilinmiyor" : satir["KalanGun"] + " gün";
                    lblGaranti.Text = durum + "\nSatın Alma: " + Tarih("SatinAlmaTarihi") +
                        "     Garanti Bitişi: " + Tarih("GarantiBitisTarihi") + "\nKalan Süre: " + kalan;
                    lblGaranti.ForeColor = durum == "Garanti bitmiş" ? ColorTranslator.FromHtml("#B85C5C") :
                        durum == "Garanti devam ediyor" ? Koyu : ColorTranslator.FromHtml("#A78035");
                }
                catch (Exception ex)
                {
                    if (SayfaAcik() && surum == detaySurumu)
                        lblGaranti.Text = "Cihaz detay hatası: " + ex.Message;
                }
            }

            async Task Listele(int secilecekID = 0)
            {
                if (!SayfaAcik()) return;
                int oncekiIlkSatir = dgvCihazlar.FirstDisplayedScrollingRowIndex;
                int surum = ++listeSurumu;
                ++detaySurumu;
                listeYukleniyor = true;
                btnYeni.Enabled = btnDuzenle.Enabled = btnSil.Enabled = btnYenile.Enabled = false;
                dgvCihazlar.Enabled = false;
                dgvGecmis.DataSource = null;
                lblGaranti.Text = "Cihazlar yükleniyor...";
                string aramaMetni = "%" + txtAra.Text.Trim() + "%";
                bool basarili = false;
                try
                {
                    var tablo = await Task.Run(() =>
                    {
                        using var baglanti = Veritabani.BaglantiOlustur();
                        using var komut = new SqlCommand(@"
                            SELECT ROW_NUMBER() OVER (ORDER BY CihazID) AS [Sıra No],
                                   CihazID, Musteri AS [Müşteri], CihazTuru AS [Cihaz Türü],
                                   Marka, Model, SeriNo AS [Seri No], GarantiDurumu AS [Garanti Durumu]
                            FROM dbo.vw_GarantiSorgulama
                            WHERE Marka LIKE @Arama OR Model LIKE @Arama OR SeriNo LIKE @Arama
                               OR Musteri LIKE @Arama OR CihazTuru LIKE @Arama
                            ORDER BY CihazID ASC", baglanti);
                        komut.CommandTimeout = 10;
                        komut.Parameters.Add("@Arama", SqlDbType.NVarChar, 102).Value = aramaMetni;
                        using var adapter = new SqlDataAdapter(komut);
                        var sonuc = new DataTable();
                        adapter.Fill(sonuc);
                        return sonuc;
                    });
                    if (!SayfaAcik() || surum != listeSurumu) return;
                    dgvCihazlar.DataSource = tablo;
                    if (dgvCihazlar.Columns["CihazID"] is DataGridViewColumn kolon)
                        kolon.Visible = false;
                    foreach (DataGridViewColumn sutun in dgvCihazlar.Columns)
                        sutun.SortMode = DataGridViewColumnSortMode.NotSortable;
                    if (dgvCihazlar.Columns["Sıra No"] is DataGridViewColumn siraKolonu)
                        siraKolonu.FillWeight = 40;
                    dgvCihazlar.ClearSelection();
                    if (oncekiIlkSatir >= 0 && dgvCihazlar.Rows.Count > 0)
                        dgvCihazlar.FirstDisplayedScrollingRowIndex = Math.Min(oncekiIlkSatir, dgvCihazlar.Rows.Count - 1);
                    foreach (DataGridViewRow satir in dgvCihazlar.Rows)
                    {
                        if (satir.Cells["CihazID"].Value is int id && id == secilecekID)
                        {
                            dgvCihazlar.CurrentCell = satir.Cells["Sıra No"];
                            satir.Selected = true;
                            break;
                        }
                    }
                    baglantiDurumu.Text = "Veri tabanı bağlı";
                    basarili = true;
                }
                catch (Exception ex)
                {
                    if (!SayfaAcik() || surum != listeSurumu) return;
                    dgvCihazlar.DataSource = null;
                    lblGaranti.Text = "Cihaz listeleme hatası: " + ex.Message;
                }
                finally
                {
                    if (SayfaAcik() && surum == listeSurumu)
                    {
                        listeYukleniyor = false;
                        btnYeni.Enabled = btnYenile.Enabled = dgvCihazlar.Enabled = true;
                    }
                }
                if (basarili && SayfaAcik() && surum == listeSurumu) await DetayGetir();
            }

            dgvCihazlar.SelectionChanged += async (s, e) => await DetayGetir();
            txtAra.TextChanged += async (s, e) => await Listele();
            btnYenile.Click += async (s, e) => await Listele(SeciliCihazID());

            // Yeni cihaz ekleme
            btnYeni.Click += async (s, e) =>
            {
                int id = CihazKayitFormu(0, musteriID);

                if (id != 0)
                {
                    txtAra.Clear();
                    await Listele(id);
                }
            };

            // Cihaz düzenleme
            btnDuzenle.Click += async (s, e) =>
            {
                int id = SeciliCihazID();

                if (id == 0)
                {
                    MessageBox.Show(this, "Bir cihaz seçiniz.");
                    return;
                }

                if (CihazKayitFormu(id) != 0)
                    await Listele(id);
            };

            // Cihaz silme
            btnSil.Click += async (s, e) =>
            {
                int id = SeciliCihazID();

                if (id == 0)
                {
                    MessageBox.Show(this, "Bir cihaz seçiniz.");
                    return;
                }

                if (CihazSil(id))
                    await Listele();
            };

            dgvCihazlar.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    btnDuzenle.PerformClick();
            };

            icerik.Controls.Add(panel);

            _ = Listele();
        }

        // Cihaz ekleme ve düzenleme formu
        private int CihazKayitFormu(
            int cihazID = 0,
            int varsayilanMusteriID = 0)
        {
            int kaydedilenID = 0;

            using var pencere = new Form
            {
                Text = cihazID == 0
                    ? "Yeni Cihaz Kaydı"
                    : "Cihaz Bilgilerini Düzenle",

                ClientSize = new Size(570, 610),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Krem,
                Font = new Font("Segoe UI", 11),
                AutoScroll = true
            };

            var form = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 10,
                Padding = new Padding(20)
            };

            form.ColumnStyles.Add(
                new ColumnStyle(SizeType.Absolute, 155));

            form.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 100));

            for (int i = 0; i < 10; i++)
            {
                form.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, 50));
            }

            // Form başlığı
            Label lblBaslik = Etiket(
                pencere.Text, 18, Koyu, true);

            form.Controls.Add(lblBaslik, 0, 0);
            form.SetColumnSpan(lblBaslik, 2);

            var cmbMusteri = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var cmbTur = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDown
            };

            cmbTur.Items.AddRange(new object[]
            {
                "Bilgisayar",
                "Telefon",
                "Tablet",
                "Televizyon",
                "Monitör",
                "Yazıcı",
                "Oyun Konsolu",
                "Akıllı Saat",
                "Elektronik Cihaz",
                "Diğer"
            });

            cmbTur.MaxLength = 50;
            cmbTur.SelectedIndex = 0;

            var txtMarka = new TextBox
            {
                Dock = DockStyle.Fill,
                MaxLength = 50
            };

            var txtModel = new TextBox
            {
                Dock = DockStyle.Fill,
                MaxLength = 50
            };

            var txtSeri = new TextBox
            {
                Dock = DockStyle.Fill,
                MaxLength = 50
            };

            var chkGaranti = new CheckBox
            {
                Text = "Garanti bilgisi mevcut",
                Dock = DockStyle.Fill,
                ForeColor = Koyu
            };

            var dtSatinAlma = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy",
                Value = DateTime.Today,
                Enabled = false
            };

            var dtGarantiBitis = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy",
                Value = DateTime.Today.AddYears(2),
                Enabled = false
            };

            // Form alanlarını ekler
            void AlanEkle(
                string ad, Control kontrol, int satir)
            {
                form.Controls.Add(
                    Etiket(ad, 11, Koyu, true), 0, satir);

                form.Controls.Add(kontrol, 1, satir);
            }

            AlanEkle("Cihaz Sahibi", cmbMusteri, 1);
            AlanEkle("Cihaz Türü", cmbTur, 2);
            AlanEkle("Marka", txtMarka, 3);
            AlanEkle("Model", txtModel, 4);
            AlanEkle("Seri Numarası", txtSeri, 5);
            AlanEkle("Garanti", chkGaranti, 6);
            AlanEkle("Satın Alma Tarihi", dtSatinAlma, 7);
            AlanEkle("Garanti Bitişi", dtGarantiBitis, 8);

            chkGaranti.CheckedChanged += (s, e) =>
            {
                dtSatinAlma.Enabled = chkGaranti.Checked;
                dtGarantiBitis.Enabled = chkGaranti.Checked;
            };

            // Müşterileri seçim kutusuna yükle
            try
            {
                using var baglanti =
                    Veritabani.BaglantiOlustur();

                baglanti.Open();

                string musteriSorgusu = @"
                    SELECT MusteriID,
                           Ad + N' ' + Soyad +
                           N' (#' +
                           CONVERT(NVARCHAR(20), MusteriID) +
                           N')' AS MusteriAdi
                    FROM dbo.Musteriler
                    ORDER BY Ad, Soyad";

                using var adapter =
                    new SqlDataAdapter(musteriSorgusu, baglanti);

                DataTable musteriler = new DataTable();

                adapter.Fill(musteriler);

                if (musteriler.Rows.Count == 0)
                {
                    MessageBox.Show(pencere,
                        "Önce bir müşteri kaydı oluşturunuz.");

                    return 0;
                }

                cmbMusteri.DisplayMember = "MusteriAdi";
                cmbMusteri.ValueMember = "MusteriID";
                cmbMusteri.DataSource = musteriler;
                cmbMusteri.SelectedIndex = -1;

                if (varsayilanMusteriID != 0)
                {
                    cmbMusteri.SelectedValue =
                        varsayilanMusteriID;
                }

                // Düzenleme işlemi ise eski bilgileri getir
                if (cihazID != 0)
                {
                    string sorgu = @"
                        SELECT c.MusteriID,
                               c.CihazTuru,
                               c.Marka,
                               c.Model,
                               c.SeriNo,
                               g.SatinAlmaTarihi,
                               g.GarantiBitisTarihi
                        FROM dbo.Cihazlar c
                        LEFT JOIN dbo.Garantiler g
                            ON c.CihazID = g.CihazID
                        WHERE c.CihazID = @ID";

                    using var komut =
                        new SqlCommand(sorgu, baglanti);

                    komut.Parameters.Add(
                        "@ID", SqlDbType.Int
                    ).Value = cihazID;

                    using var okuyucu =
                        komut.ExecuteReader();

                    if (!okuyucu.Read())
                    {
                        MessageBox.Show(pencere, "Cihaz bulunamadı.");
                        return 0;
                    }

                    cmbMusteri.SelectedValue =
                        Convert.ToInt32(okuyucu["MusteriID"]);

                    cmbMusteri.Enabled = false;

                    cmbTur.Text =
                        Convert.ToString(okuyucu["CihazTuru"]) ?? "";

                    txtMarka.Text =
                        Convert.ToString(okuyucu["Marka"]) ?? "";

                    txtModel.Text =
                        Convert.ToString(okuyucu["Model"]) ?? "";

                    txtSeri.Text =
                        Convert.ToString(okuyucu["SeriNo"]) ?? "";

                    if (okuyucu["SatinAlmaTarihi"] != DBNull.Value &&
                        okuyucu["GarantiBitisTarihi"] != DBNull.Value)
                    {
                        chkGaranti.Checked = true;

                        dtSatinAlma.Value = Convert.ToDateTime(
                            okuyucu["SatinAlmaTarihi"]);

                        dtGarantiBitis.Value = Convert.ToDateTime(
                            okuyucu["GarantiBitisTarihi"]);

                        // Var olan garanti kaydının
                        // yanlışlıkla kaldırılmasını engelle.
                        chkGaranti.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(pencere,
                    "Cihaz formu açılamadı: " + ex.Message);

                return 0;
            }

            // Kaydet ve vazgeç butonları
            Button btnKaydet = Dugme("Cihazı Kaydet");
            Button btnVazgec = Dugme("Vazgeç");

            btnVazgec.BackColor = Ada;
            btnVazgec.ForeColor = Koyu;

            form.Controls.Add(btnVazgec, 0, 9);
            form.Controls.Add(btnKaydet, 1, 9);

            btnVazgec.Click += (s, e) =>
                pencere.Close();

            btnKaydet.Click += (s, e) =>
            {
                if (cmbMusteri.SelectedValue == null)
                {
                    MessageBox.Show(pencere, "Cihaz sahibi seçiniz.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(cmbTur.Text) ||
                    string.IsNullOrWhiteSpace(txtMarka.Text) ||
                    string.IsNullOrWhiteSpace(txtModel.Text) ||
                    string.IsNullOrWhiteSpace(txtSeri.Text))
                {
                    MessageBox.Show(pencere,
                        "Cihaz türü, marka, model ve seri no zorunludur.");

                    return;
                }
                // Cihaz türü kontrolü
                if (!Regex.IsMatch(cmbTur.Text.Trim(), @"\p{L}"))
                {
                    MessageBox.Show(pencere, "Geçerli bir cihaz türü giriniz.");
                    cmbTur.Focus();
                    return;
                }

                // Marka kontrolü
                if (!Regex.IsMatch(txtMarka.Text.Trim(), @"\p{L}"))
                {
                    MessageBox.Show(pencere,
                        "Marka en az bir harf içermelidir.");

                    txtMarka.Focus();
                    return;
                }

                // Model kontrolü
                if (!Regex.IsMatch(txtModel.Text.Trim(), @"[\p{L}0-9]"))
                {
                    MessageBox.Show(pencere,
                        "Geçerli bir model bilgisi giriniz.");

                    txtModel.Focus();
                    return;
                }

                // Seri numarası kontrolü
                if (!Regex.IsMatch(txtSeri.Text.Trim(), @"[\p{L}0-9]"))
                {
                    MessageBox.Show(pencere,
                        "Geçerli bir seri numarası giriniz.");

                    txtSeri.Focus();
                    return;
                }
                if (chkGaranti.Checked)
                {
                    if (dtGarantiBitis.Value.Date <
                        dtSatinAlma.Value.Date)
                    {
                        MessageBox.Show(pencere,
                            "Garanti bitişi satın alma tarihinden " +
                            "önce olamaz.");

                        return;
                    }

                    if (dtSatinAlma.Value.Date > DateTime.Today)
                    {
                        MessageBox.Show(pencere,
                            "Satın alma tarihi gelecekte olamaz.");

                        return;
                    }
                }

                int seciliMusteri = Convert.ToInt32(
                    cmbMusteri.SelectedValue);

                kaydedilenID = CihazKaydet(
                    cihazID,
                    seciliMusteri,
                    cmbTur.Text.Trim(),
                    txtMarka.Text.Trim(),
                    txtModel.Text.Trim(),
                    txtSeri.Text.Trim(),
                    chkGaranti.Checked,
                    dtSatinAlma.Value.Date,
                    dtGarantiBitis.Value.Date);

                if (kaydedilenID != 0)
                {
                    MessageBox.Show(pencere,
                        "Cihaz bilgileri başarıyla kaydedildi.");

                    pencere.DialogResult = DialogResult.OK;
                    pencere.Close();
                }
            };

            pencere.Controls.Add(form);

            pencere.AcceptButton = btnKaydet;
            pencere.CancelButton = btnVazgec;

            return pencere.ShowDialog(this) == DialogResult.OK
                ? kaydedilenID
                : 0;
        }

        // SQL cihaz ve garanti kayıt işlemi
        private int CihazKaydet(
            int cihazID,
            int musteriID,
            string tur,
            string marka,
            string model,
            string seriNo,
            bool garantiVar,
            DateTime satinAlma,
            DateTime garantiBitis)
        {
            try
            {
                using var baglanti =
                    Veritabani.BaglantiOlustur();

                baglanti.Open();

                using var transaction =
                    baglanti.BeginTransaction();

                try
                {
                    int id = cihazID;

                    string sorgu;

                    if (cihazID == 0)
                    {
                        sorgu = @"
                            INSERT INTO dbo.Cihazlar
                            (
                                MusteriID, CihazTuru,
                                Marka, Model, SeriNo
                            )
                            OUTPUT INSERTED.CihazID
                            VALUES
                            (
                                @MusteriID, @Tur,
                                @Marka, @Model, @SeriNo
                            )";
                    }
                    else
                    {
                        sorgu = @"
                            UPDATE dbo.Cihazlar
                            SET CihazTuru = @Tur,
                                Marka = @Marka,
                                Model = @Model,
                                SeriNo = @SeriNo
                            WHERE CihazID = @ID";
                    }

                    using var komut =
                        new SqlCommand(
                            sorgu, baglanti, transaction);

                    komut.Parameters.Add(
                        "@Tur", SqlDbType.NVarChar, 50
                    ).Value = tur;

                    komut.Parameters.Add(
                        "@Marka", SqlDbType.NVarChar, 50
                    ).Value = marka;

                    komut.Parameters.Add(
                        "@Model", SqlDbType.NVarChar, 50
                    ).Value = model;

                    komut.Parameters.Add(
                        "@SeriNo", SqlDbType.NVarChar, 50
                    ).Value = seriNo;

                    if (cihazID == 0)
                    {
                        komut.Parameters.Add(
                            "@MusteriID", SqlDbType.Int
                        ).Value = musteriID;

                        id = Convert.ToInt32(
                            komut.ExecuteScalar());
                    }
                    else
                    {
                        komut.Parameters.Add(
                            "@ID", SqlDbType.Int
                        ).Value = cihazID;

                        if (komut.ExecuteNonQuery() == 0)
                        {
                            throw new Exception(
                                "Güncellenecek cihaz bulunamadı.");
                        }
                    }

                    // Garanti bilgisi varsa kaydet
                    if (garantiVar)
                    {
                        string garantiSorgusu = @"
                            IF EXISTS
                            (
                                SELECT 1
                                FROM dbo.Garantiler
                                WHERE CihazID = @ID
                            )
                            BEGIN
                                UPDATE dbo.Garantiler
                                SET SatinAlmaTarihi = @SatinAlma,
                                    GarantiBitisTarihi = @GarantiBitis
                                WHERE CihazID = @ID
                            END
                            ELSE
                            BEGIN
                                INSERT INTO dbo.Garantiler
                                (
                                    CihazID,
                                    SatinAlmaTarihi,
                                    GarantiBitisTarihi
                                )
                                VALUES
                                (
                                    @ID,
                                    @SatinAlma,
                                    @GarantiBitis
                                )
                            END";

                        using var garantiKomutu =
                            new SqlCommand(
                                garantiSorgusu,
                                baglanti,
                                transaction);

                        garantiKomutu.Parameters.Add(
                            "@ID", SqlDbType.Int
                        ).Value = id;

                        garantiKomutu.Parameters.Add(
                            "@SatinAlma", SqlDbType.Date
                        ).Value = satinAlma;

                        garantiKomutu.Parameters.Add(
                            "@GarantiBitis", SqlDbType.Date
                        ).Value = garantiBitis;

                        garantiKomutu.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    return id;
                }
                catch
                {
                    if (transaction.Connection != null)
                        transaction.Rollback();

                    throw;
                }
            }
            catch (SqlException ex)
                when (ex.Number == 2601 ||
                      ex.Number == 2627)
            {
                MessageBox.Show(this,
                    "Bu seri numarası sistemde zaten kayıtlı.");

                return 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Cihaz kaydetme hatası: " + ex.Message);

                return 0;
            }
        }

        // Cihaz silme
        private bool CihazSil(int cihazID)
        {
            DialogResult onay = MessageBox.Show(this,
                "Seçilen cihaz ve varsa garanti kaydı silinecek. " +
                "Devam etmek istiyor musunuz?",
                "Cihaz Silme",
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

                using var transaction =
                    baglanti.BeginTransaction(
                        IsolationLevel.Serializable);

                try
                {
                    string kontrolSorgusu = @"
                        SELECT COUNT(*)
                        FROM dbo.Servis_Kayitlari
                        WHERE CihazID = @ID";

                    using var kontrol =
                        new SqlCommand(
                            kontrolSorgusu,
                            baglanti,
                            transaction);

                    kontrol.Parameters.Add(
                        "@ID", SqlDbType.Int
                    ).Value = cihazID;

                    int servisSayisi = Convert.ToInt32(
                        kontrol.ExecuteScalar());

                    if (servisSayisi > 0)
                    {
                        transaction.Rollback();

                        MessageBox.Show(this,
                            "Bu cihazın servis geçmişi var. " +
                            "Cihaz silinemez.");

                        return false;
                    }

                    // Önce garanti kaydını sil
                    using var garantiSil =
                        new SqlCommand(
                            "DELETE FROM dbo.Garantiler " +
                            "WHERE CihazID = @ID",
                            baglanti,
                            transaction);

                    garantiSil.Parameters.Add(
                        "@ID", SqlDbType.Int
                    ).Value = cihazID;

                    garantiSil.ExecuteNonQuery();

                    // Sonra cihazı sil
                    using var cihazSil =
                        new SqlCommand(
                            "DELETE FROM dbo.Cihazlar " +
                            "WHERE CihazID = @ID",
                            baglanti,
                            transaction);

                    cihazSil.Parameters.Add(
                        "@ID", SqlDbType.Int
                    ).Value = cihazID;

                    if (cihazSil.ExecuteNonQuery() == 0)
                    {
                        throw new Exception(
                            "Cihaz bulunamadı.");
                    }

                    transaction.Commit();

                    MessageBox.Show(this,
                        "Cihaz başarıyla silindi.");

                    return true;
                }
                catch
                {
                    if (transaction.Connection != null)
                        transaction.Rollback();

                    throw;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Cihaz silme hatası: " + ex.Message);

                return false;
            }
        }
    }
}