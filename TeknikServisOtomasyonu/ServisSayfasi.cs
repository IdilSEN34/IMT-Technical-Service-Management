using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace TeknikServisOtomasyonu
{
    public partial class Form1
    {
        private static async Task<DataTable> ServisSorgulaAsync(string sql, Action<SqlParameterCollection> parametre = null)
        {
            using var baglanti = Veritabani.BaglantiOlustur();
            await baglanti.OpenAsync();
            using var komut = new SqlCommand(sql, baglanti) { CommandTimeout = 15 };
            parametre?.Invoke(komut.Parameters);
            using var okuyucu = await komut.ExecuteReaderAsync();
            var tablo = new DataTable();
            tablo.Load(okuyucu);
            return tablo;
        }

        private void ServisSayfasiOlustur()
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Krem,
                Padding = new Padding(20),
                ColumnCount = 1,
                RowCount = 5
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.Controls.Add(Etiket("Servis Kabul Kayıtları", 20, Koyu, true), 0, 0);
            var arama = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            arama.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            arama.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
            var txtAra = new TextBox
            {
                Dock = DockStyle.Fill,
                MaxLength = 100,
                Font = new Font("Segoe UI", 12),
                PlaceholderText = "Servis no, müşteri, seri no veya arıza..."
            };
            var btnYeni = Dugme("Yeni Servis Kabul");
            arama.Controls.Add(txtAra, 0, 0); arama.Controls.Add(btnYeni, 1, 0);
            panel.Controls.Add(arama, 0, 1);
            var liste = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                EnableHeadersVisualStyles = false
            };
            liste.ColumnHeadersDefaultCellStyle.BackColor = Ada;
            liste.ColumnHeadersDefaultCellStyle.ForeColor = Koyu;
            liste.DefaultCellStyle.SelectionBackColor = Soluk;
            liste.DefaultCellStyle.SelectionForeColor = Koyu;
            panel.Controls.Add(liste, 0, 2);
            var islemler = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 };
            for (int i = 0; i < 4; i++)
                islemler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            var btnDuzenle = Dugme("Kabul Bilgilerini Düzenle");
            var btnSil = Dugme("Servis Kaydını Sil");
            btnSil.BackColor = ColorTranslator.FromHtml("#B85C5C");
            var btnYenile = Dugme("Listeyi Yenile");
            islemler.Controls.Add(btnDuzenle, 0, 0);
            islemler.Controls.Add(btnSil, 1, 0);
            islemler.Controls.Add(btnYenile, 2, 0);
            var btnFis = Dugme("Kabul Fişi");
            islemler.Controls.Add(btnFis, 3, 0);
            panel.Controls.Add(islemler, 0, 3);
            var bilgi = Etiket("", 10, Koyu); panel.Controls.Add(bilgi, 0, 4);
            int istek = 0;
            bool formAcik = false;
            int SeciliID() => liste.SelectedRows.Count == 1 ? Convert.ToInt32(liste.SelectedRows[0].Cells["ServisID"].Value) : 0;
            async Task Listele(int secilecek = 0)
            {
                int no = ++istek;
                string filtre = txtAra.Text.Trim();
                bilgi.Text = "Kayıtlar yükleniyor...";
                try
                {
                    var veri = await ServisSorgulaAsync(@"SELECT s.ServisID, m.Ad + N' ' + m.Soyad AS [Müşteri],
                        c.Marka + N' ' + c.Model AS [Cihaz], c.SeriNo AS [Seri No],
                        s.ArizaAciklamasi AS [Arıza], t.Ad + N' ' + t.Soyad AS [Teknisyen],
                        s.KabulTarihi AS [Kabul Tarihi], s.Oncelik AS [Öncelik], s.Durum
                        FROM dbo.Servis_Kayitlari s JOIN dbo.Cihazlar c ON c.CihazID=s.CihazID
                        JOIN dbo.Musteriler m ON m.MusteriID=c.MusteriID
                        JOIN dbo.Teknisyenler t ON t.TeknisyenID=s.TeknisyenID
                        WHERE CONVERT(nvarchar(20),s.ServisID) LIKE @Ara OR m.Ad + N' ' + m.Soyad LIKE @Ara
                        OR c.SeriNo LIKE @Ara OR s.ArizaAciklamasi LIKE @Ara
                        OR c.Marka + N' ' + c.Model LIKE @Ara ORDER BY s.ServisID ASC",
                        p => p.Add("@Ara", SqlDbType.NVarChar, 102).Value = "%" + filtre + "%");
                    if (panel.IsDisposed || no != istek) return;
                    liste.DataSource = veri;
                    liste.Columns["ServisID"].HeaderText = "Servis No";
                    liste.Columns["Kabul Tarihi"].DefaultCellStyle.Format = "dd.MM.yyyy";
                    foreach (DataGridViewColumn c in liste.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
                    liste.ClearSelection();
                    foreach (DataGridViewRow r in liste.Rows)
                        if (Convert.ToInt32(r.Cells["ServisID"].Value) == secilecek)
                        { liste.CurrentCell = r.Cells[0]; r.Selected = true; break; }
                    bilgi.Text = veri.Rows.Count + " servis kaydı";
                }
                catch (Exception ex) { if (!panel.IsDisposed && no == istek) bilgi.Text = "Listeleme hatası: " + ex.Message; }
            }
            async Task FormAc(int id)
            {
                if (formAcik) return;
                formAcik = true;
                try
                {
                    int sonuc = await ServisKabulFormuAsync(id);
                    if (sonuc != 0 && !panel.IsDisposed) { txtAra.Clear(); await Listele(sonuc); }
                }
                catch (Exception ex) { if (!panel.IsDisposed) MessageBox.Show(this, ex.Message, "Servis kabul"); }
                finally { formAcik = false; }
            }
            btnFis.Click += async (s, e) => { if (formAcik) return; formAcik = true; try { await ServisFisiAc(SeciliID(), false); } finally { formAcik = false; } };
            btnYeni.Click += async (s, e) => await FormAc(0);
            btnDuzenle.Click += async (s, e) => { int id = SeciliID(); if (id == 0) MessageBox.Show(this, "Bir servis seçiniz."); else await FormAc(id); };
            btnSil.Click += async (s, e) =>
            {
                if (formAcik) return;
                int id = SeciliID();
                if (id == 0) { MessageBox.Show(this, "Bir servis seçiniz."); return; }
                if (Convert.ToString(liste.SelectedRows[0].Cells["Durum"].Value) != "Bekliyor")
                { MessageBox.Show(this, "Yalnızca bekleyen servisler silinebilir."); return; }
                if (MessageBox.Show(this, $"{id} numaralı servis ve başlangıç geçmişi kalıcı olarak silinsin mi?",
                    "Servis Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                formAcik = true;
                btnSil.Enabled = false;
                try
                {
                    await ServisSilAsync(id);
                    if (!panel.IsDisposed)
                    {
                        await Listele();
                        if (!panel.IsDisposed) MessageBox.Show(this, "Servis kaydı silindi.");
                    }
                }
                catch (Exception ex)
                { if (!panel.IsDisposed) MessageBox.Show(this, "Servis silinemedi: " + ex.Message); }
                finally
                { formAcik = false; if (!panel.IsDisposed) btnSil.Enabled = true; }
            };
            btnYenile.Click += async (s, e) => await Listele(SeciliID());
            txtAra.TextChanged += async (s, e) => { await Task.Delay(250); if (!panel.IsDisposed) await Listele(); };
            liste.CellDoubleClick += async (s, e) => { if (e.RowIndex >= 0) await FormAc(SeciliID()); };
            icerik.Controls.Add(panel);
            _ = Listele();
        }

        private static async Task ServisSilAsync(int id)
        {
            using var b = Veritabani.BaglantiOlustur();
            await b.OpenAsync();
            using var cmd = new SqlCommand(@"
                SET XACT_ABORT ON;
                BEGIN TRY
                    BEGIN TRANSACTION;
                    IF NOT EXISTS (SELECT 1 FROM dbo.Servis_Kayitlari WITH (UPDLOCK, HOLDLOCK)
                                   WHERE ServisID = @ID AND Durum = N'Bekliyor'
                                     AND IscilikUcreti = 0 AND GarantiKapsaminda IS NULL
                                     AND NULLIF(LTRIM(RTRIM(OnarimAciklamasi)), N'') IS NULL)
                        THROW 50101, N'Yalnızca işlem görmemiş bekleyen servis silinebilir.', 1;
                    IF EXISTS (SELECT 1 FROM dbo.Servis_Parcalari WITH (UPDLOCK, HOLDLOCK) WHERE ServisID = @ID)
                        THROW 50102, N'Parça kullanımı bulunan servis silinemez.', 1;
                    IF EXISTS (SELECT 1 FROM dbo.Odemeler WITH (UPDLOCK, HOLDLOCK) WHERE ServisID = @ID)
                        THROW 50103, N'Ödeme kaydı bulunan servis silinemez.', 1;
                    IF EXISTS (SELECT 1 FROM dbo.Servis_Durum_Gecmisi WITH (UPDLOCK, HOLDLOCK)
                               WHERE ServisID = @ID AND (EskiDurum IS NOT NULL OR YeniDurum <> N'Bekliyor'))
                        THROW 50104, N'Durum değişikliği geçmişi bulunan servis silinemez.', 1;
                    DELETE FROM dbo.Servis_Durum_Gecmisi WHERE ServisID = @ID;
                    DELETE FROM dbo.Servis_Kayitlari WHERE ServisID = @ID AND Durum = N'Bekliyor';
                    IF @@ROWCOUNT <> 1 THROW 50105, N'Servis bulunamadı.', 1;
                    COMMIT TRANSACTION;
                END TRY
                BEGIN CATCH
                    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
                    THROW;
                END CATCH;", b) { CommandTimeout = 15 };
            cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
            await cmd.ExecuteNonQueryAsync();
        }

        private async Task<int> ServisKabulFormuAsync(int id)
        {
            var musteriler = await ServisSorgulaAsync("SELECT MusteriID, Ad + N' ' + Soyad AS AdSoyad FROM dbo.Musteriler ORDER BY Ad,Soyad");
            var cihazlar = await ServisSorgulaAsync(@"SELECT c.CihazID,c.MusteriID,c.Marka + N' ' + c.Model + N' (' + c.SeriNo + N')' AS Cihaz,
                g.SatinAlmaTarihi,g.GarantiBitisTarihi FROM dbo.Cihazlar c LEFT JOIN dbo.Garantiler g ON c.CihazID=g.CihazID ORDER BY c.CihazID");
            var teknisyenler = await ServisSorgulaAsync("SELECT TeknisyenID, Ad + N' ' + Soyad + N' - ' + UzmanlikAlani AS AdSoyad FROM dbo.Teknisyenler ORDER BY Ad,Soyad");
            if (musteriler.Rows.Count == 0 || teknisyenler.Rows.Count == 0) { MessageBox.Show(this, "Önce müşteri ve teknisyen kaydı oluşturunuz."); return 0; }
            DataRow eski = null;
            if (id != 0)
            {
                var dt = await ServisSorgulaAsync(@"SELECT s.*,c.MusteriID FROM dbo.Servis_Kayitlari s JOIN dbo.Cihazlar c ON c.CihazID=s.CihazID WHERE s.ServisID=@ID",
                    p => p.Add("@ID", SqlDbType.Int).Value = id);
                if (dt.Rows.Count == 0 || Convert.ToString(dt.Rows[0]["Durum"]) != "Bekliyor") { MessageBox.Show(this, "Yalnızca bekleyen servislerin kabul bilgileri düzenlenebilir."); return 0; }
                eski = dt.Rows[0];
            }
            if (IsDisposed || aktifSayfa != "Servis Kabul") return 0;
            using var pencere = new Form
            {
                Text = id == 0 ? "Yeni Servis Kabul" : "Servis Kabul Bilgilerini Düzenle",
                ClientSize = new Size(680, 740),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Krem,
                AutoScroll = true,
                MinimizeBox = false,
                Font = new Font("Segoe UI", 10)
            };
            var duzen = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Padding = new Padding(15) };
            pencere.Controls.Add(duzen);
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180)); duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            int satir = 0;
            void Alan(string ad, Control kontrol, int yukseklik = 38) { duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik)); duzen.Controls.Add(Etiket(ad, 10, Koyu, true), 0, satir); kontrol.Dock = DockStyle.Fill; duzen.Controls.Add(kontrol, 1, satir++); }
            ComboBox Secim(DataTable veri, string gorunen, string deger) => new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = gorunen, ValueMember = deger, DataSource = veri };
            var cmbM = Secim(musteriler, "AdSoyad", "MusteriID"); cmbM.SelectedIndex = -1;
            var cmbC = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Cihaz", ValueMember = "CihazID" };
            var cmbT = Secim(teknisyenler, "AdSoyad", "TeknisyenID"); cmbT.SelectedIndex = -1;
            var garanti = Etiket("Cihaz seçiniz.", 10, Koyu);
            var kabul = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = DateTime.Today, MaxDate = DateTime.Today };
            var tahmin = new DateTimePicker { Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false, Value = DateTime.Today.AddDays(3) };
            var oncelik = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }; oncelik.Items.AddRange(new object[] { "Düşük", "Normal", "Yüksek", "Acil" }); oncelik.SelectedIndex = 1;
            TextBox Metin(int uzunluk) => new TextBox { Multiline = true, MaxLength = uzunluk, ScrollBars = ScrollBars.Vertical };
            var ariza = Metin(255); var fizik = Metin(500); var aksesuar = Metin(500); var not = Metin(500);
            void GarantiGoster()
            {
                garanti.Text = "Cihaz seçiniz.";
                if (!(cmbC.SelectedItem is DataRowView r)) return;
                if (r["SatinAlmaTarihi"] == DBNull.Value || r["GarantiBitisTarihi"] == DBNull.Value) { garanti.Text = "Garanti bilinmiyor"; return; }
                DateTime bas = Convert.ToDateTime(r["SatinAlmaTarihi"]), bit = Convert.ToDateTime(r["GarantiBitisTarihi"]);
                garanti.Text = (kabul.Value.Date < bas.Date ? "Garanti başlamamış" : kabul.Value.Date > bit.Date ? "Garanti bitmiş" : "Garanti süresi geçerli") + " | " + bit.ToString("dd.MM.yyyy") + "\nGaranti onayı: inceleme bekliyor";
            }
            void CihazYukle()
            {
                var secenek = cihazlar.Clone();
                if (cmbM.SelectedValue is int mid) foreach (DataRow r in cihazlar.Rows) if (Convert.ToInt32(r["MusteriID"]) == mid) secenek.ImportRow(r);
                cmbC.DataSource = secenek; cmbC.SelectedIndex = -1; GarantiGoster();
            }
            cmbM.SelectedValueChanged += (s, e) => CihazYukle(); cmbC.SelectedValueChanged += (s, e) => GarantiGoster(); kabul.ValueChanged += (s, e) => GarantiGoster();
            Alan("Müşteri", cmbM); Alan("Cihaz", cmbC); Alan("Garanti", garanti, 58); Alan("Teknisyen", cmbT);
            Alan("Arıza açıklaması *", ariza, 65); Alan("Fiziksel durum", fizik, 58); Alan("Aksesuarlar", aksesuar, 58); Alan("Müşteri notu", not, 58);
            Alan("Kabul tarihi", kabul); Alan("Tahmini teslim (isteğe bağlı)", tahmin); Alan("Öncelik", oncelik);
            if (eski != null)
            {
                cmbM.Enabled = false; cmbC.Enabled = false;
                ariza.Text = Convert.ToString(eski["ArizaAciklamasi"]); fizik.Text = Convert.ToString(eski["FizikselDurum"]);
                aksesuar.Text = Convert.ToString(eski["TeslimAlinanAksesuarlar"]); not.Text = Convert.ToString(eski["MusteriNotu"]);
                kabul.Value = Convert.ToDateTime(eski["KabulTarihi"]); kabul.Enabled = false;
                if (eski["TahminiTeslimTarihi"] != DBNull.Value) { tahmin.Value = Convert.ToDateTime(eski["TahminiTeslimTarihi"]); tahmin.Checked = true; }
                oncelik.SelectedItem = Convert.ToString(eski["Oncelik"]);
            }
            var kaydet = Dugme("Servis Kaydını Kaydet"); var vazgec = Dugme("Vazgeç");
            duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 50)); duzen.Controls.Add(vazgec, 0, satir); duzen.Controls.Add(kaydet, 1, satir);
            int sonuc = 0; bool kaydediliyor = false;
            vazgec.Click += (s, e) => pencere.Close(); pencere.FormClosing += (s, e) => { if (kaydediliyor) e.Cancel = true; };
            kaydet.Click += async (s, e) =>
            {
                if (!(cmbM.SelectedValue is int mid) || !(cmbC.SelectedValue is int cid) || !(cmbT.SelectedValue is int tid) || string.IsNullOrWhiteSpace(ariza.Text)) { MessageBox.Show(pencere, "Müşteri, cihaz, teknisyen ve arıza açıklaması zorunludur."); return; }
                if (tahmin.Checked && tahmin.Value.Date < kabul.Value.Date) { MessageBox.Show(pencere, "Tahmini teslim tarihi kabul tarihinden önce olamaz."); return; }
                kaydediliyor = true; kaydet.Enabled = false; vazgec.Enabled = false;
                try
                {
                    using var b = Veritabani.BaglantiOlustur(); await b.OpenAsync();
                    string sql = id == 0 ? @"DECLARE @Yeni TABLE (ServisID int);
                        INSERT INTO dbo.Servis_Kayitlari (CihazID,TeknisyenID,ArizaAciklamasi,KabulTarihi,Durum,IscilikUcreti,GarantiKapsaminda,FizikselDurum,TeslimAlinanAksesuarlar,TahminiTeslimTarihi,MusteriNotu,Oncelik)
                        OUTPUT INSERTED.ServisID INTO @Yeni SELECT @Cihaz,@Teknisyen,@Ariza,@Kabul,N'Bekliyor',0,NULL,@Fizik,@Aksesuar,@Tahmin,@Not,@Oncelik
                        WHERE EXISTS(SELECT 1 FROM dbo.Cihazlar WHERE CihazID=@Cihaz AND MusteriID=@Musteri); SELECT ServisID FROM @Yeni;" :
                        @"DECLARE @Degisen TABLE (ServisID int); UPDATE dbo.Servis_Kayitlari SET TeknisyenID=@Teknisyen,ArizaAciklamasi=@Ariza,FizikselDurum=@Fizik,TeslimAlinanAksesuarlar=@Aksesuar,TahminiTeslimTarihi=@Tahmin,MusteriNotu=@Not,Oncelik=@Oncelik OUTPUT INSERTED.ServisID INTO @Degisen WHERE ServisID=@ID AND Durum=N'Bekliyor'; SELECT ServisID FROM @Degisen;";
                    using var cmd = new SqlCommand(sql, b) { CommandTimeout = 15 }; var p = cmd.Parameters;
                    p.Add("@ID", SqlDbType.Int).Value = id; p.Add("@Musteri", SqlDbType.Int).Value = mid; p.Add("@Cihaz", SqlDbType.Int).Value = cid; p.Add("@Teknisyen", SqlDbType.Int).Value = tid;
                    p.Add("@Ariza", SqlDbType.NVarChar, 255).Value = ariza.Text.Trim(); p.Add("@Kabul", SqlDbType.Date).Value = kabul.Value.Date;
                    object Bos(string x) => string.IsNullOrWhiteSpace(x) ? (object)DBNull.Value : x.Trim();
                    p.Add("@Fizik", SqlDbType.NVarChar, 500).Value = Bos(fizik.Text); p.Add("@Aksesuar", SqlDbType.NVarChar, 500).Value = Bos(aksesuar.Text); p.Add("@Not", SqlDbType.NVarChar, 500).Value = Bos(not.Text);
                    p.Add("@Tahmin", SqlDbType.Date).Value = tahmin.Checked ? (object)tahmin.Value.Date : DBNull.Value; p.Add("@Oncelik", SqlDbType.NVarChar, 15).Value = oncelik.Text;
                    var deger = await cmd.ExecuteScalarAsync(); if (deger == null || deger == DBNull.Value) throw new InvalidOperationException("Kayıt oluşturulamadı veya servis artık beklemiyor.");
                    sonuc = Convert.ToInt32(deger); kaydediliyor = false; pencere.DialogResult = DialogResult.OK; pencere.Close();
                }
                catch (Exception ex) { MessageBox.Show(pencere, "Kayıt hatası: " + ex.Message); }
                finally { kaydediliyor = false; if (!pencere.IsDisposed) { kaydet.Enabled = true; vazgec.Enabled = true; } }
            };
            pencere.Shown += (s, e) =>
            {
                if (eski == null)
                {
                    cmbM.SelectedIndex = -1;
                    CihazYukle();
                    cmbT.SelectedIndex = -1;
                    return;
                }
                cmbM.SelectedValue = Convert.ToInt32(eski["MusteriID"]);
                CihazYukle();
                cmbC.SelectedValue = Convert.ToInt32(eski["CihazID"]);
                cmbT.SelectedValue = Convert.ToInt32(eski["TeknisyenID"]);
                GarantiGoster();
                if (!(cmbM.SelectedValue is int m) || m != Convert.ToInt32(eski["MusteriID"]) ||
                    !(cmbC.SelectedValue is int c) || c != Convert.ToInt32(eski["CihazID"]) ||
                    !(cmbT.SelectedValue is int t) || t != Convert.ToInt32(eski["TeknisyenID"]))
                {
                    kaydet.Enabled = false;
                    MessageBox.Show(pencere, "Servisin mevcut müşteri, cihaz veya teknisyen bilgisi seçilemedi. Formu kapatıp tekrar açınız.");
                }
            };
            pencere.ShowDialog(this); return sonuc;
        }
    }
}
