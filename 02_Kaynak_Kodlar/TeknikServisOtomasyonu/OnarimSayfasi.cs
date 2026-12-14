using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TeknikServisOtomasyonu
{
    public partial class Form1
    {
        private int? OnarimYetkiKapsami()
        {
            if (IsDisposed || Disposing || formOturumID != Oturum.KullaniciID || !Yetkilendirme.SayfaYetkisi("Onarım Yönetimi"))
                throw new UnauthorizedAccessException("Onarım işlemi için yetkiniz yok.");
            if (Yetkilendirme.YoneticiMi) return null;
            if (Oturum.Rol == "Teknisyen" && Oturum.TeknisyenID.HasValue) return Oturum.TeknisyenID.Value;
            throw new UnauthorizedAccessException("Teknisyen hesabı bağlı değil.");
        }

        private async Task<DataTable> OnarimSorgu(string sql, Action<SqlParameterCollection>? param = null)
        {
            int? kapsam = OnarimYetkiKapsami();
            using var cn = Veritabani.BaglantiOlustur();
            await cn.OpenAsync();
            using var cmd = new SqlCommand(sql, cn) { CommandTimeout = 15 };
            param?.Invoke(cmd.Parameters);
            cmd.Parameters.Add("@Kapsam", SqlDbType.Int).Value = (object?)kapsam ?? DBNull.Value;
            using var rd = await cmd.ExecuteReaderAsync();
            var dt = new DataTable();
            dt.Load(rd);
            return dt;
        }

        private async Task OnarimYaz(int id, string gerekliDurum, string sql, Action<SqlParameterCollection>? param = null)
        {
            int? kapsam = OnarimYetkiKapsami();
            using var cn = Veritabani.BaglantiOlustur();
            await cn.OpenAsync();
            using var tr = cn.BeginTransaction();
            try
            {
                using var kontrol = new SqlCommand("SELECT Durum FROM dbo.Servis_Kayitlari WITH (UPDLOCK,HOLDLOCK) WHERE ServisID=@ID AND (@Kapsam IS NULL OR TeknisyenID=@Kapsam)", cn, tr) { CommandTimeout = 15 };
                kontrol.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                kontrol.Parameters.Add("@Kapsam", SqlDbType.Int).Value = (object?)kapsam ?? DBNull.Value;
                var durum = Convert.ToString(await kontrol.ExecuteScalarAsync());
                if (durum != gerekliDurum) throw new InvalidOperationException("Servis durumu değişmiş veya kayıt bulunamadı. Listeyi yenileyiniz.");
                using var cmd = new SqlCommand(sql, cn, tr) { CommandTimeout = 15 };
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                param?.Invoke(cmd.Parameters);
                if (kapsam.HasValue && cmd.Parameters.Contains("@T") && Convert.ToInt32(cmd.Parameters["@T"].Value) != kapsam.Value)
                    throw new UnauthorizedAccessException("Teknisyen atamasını yalnızca yönetici değiştirebilir.");
                await cmd.ExecuteNonQueryAsync();
                tr.Commit();
            }
            catch
            {
                if (tr.Connection != null) tr.Rollback();
                throw;
            }
        }

        private DataGridView OnarimTablo()
        {
            var g = new DataGridView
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
            g.ColumnHeadersDefaultCellStyle.BackColor = Ada;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Koyu;
            g.DefaultCellStyle.SelectionBackColor = Soluk;
            g.DefaultCellStyle.SelectionForeColor = Koyu;
            return g;
        }

        private void OnarimSayfasiOlustur()
        {
            OnarimYetkiKapsami();
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Krem, Padding = new Padding(20), ColumnCount = 1, RowCount = 7 };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            panel.Controls.Add(Etiket("Onarım Kayıtları", 20, Koyu, true), 0, 0);
            var filtre = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3 };
            filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            var ara = new TextBox { Dock = DockStyle.Fill, MaxLength = 100, PlaceholderText = "Servis no, müşteri, seri no veya arıza...", Font = new Font("Segoe UI", 12) };
            var durum = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            durum.Items.AddRange(new object[] { "Tümü", "Bekliyor", "Onarımda", "Tamamlandı" }); durum.SelectedIndex = 0;
            var yenile = Dugme("Yenile");
            filtre.Controls.Add(ara, 0, 0); filtre.Controls.Add(durum, 1, 0); filtre.Controls.Add(yenile, 2, 0); panel.Controls.Add(filtre, 0, 1);
            var liste = OnarimTablo(); panel.Controls.Add(liste, 0, 2);
            var ust = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 };
            for (int i = 0; i < 4; i++) ust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            var baslat = Dugme("Onarımı Başlat"); var duzenle = Dugme("Onarım Bilgilerini Düzenle"); var bitir = Dugme("Tamamla ve Teslim Et");
            ust.Controls.Add(baslat, 0, 0); ust.Controls.Add(duzenle, 1, 0); ust.Controls.Add(bitir, 2, 0); panel.Controls.Add(ust, 0, 3);
            var fis = Dugme("Teslim Fişi"); ust.Controls.Add(fis, 3, 0);
            var sekme = new TabControl { Dock = DockStyle.Fill };
            var detay = OnarimTablo(); var parcalar = OnarimTablo(); var maliyet = OnarimTablo(); var gecmis = OnarimTablo();
            string[] basliklar = { "Onarım Bilgileri", "Kullanılan Parçalar", "Maliyet ve Borç", "Durum Geçmişi" };
            DataGridView[] tablolar = { detay, parcalar, maliyet, gecmis };
            for (int i = 0; i < tablolar.Length; i++) { var tab = new TabPage(basliklar[i]); tab.Controls.Add(tablolar[i]); sekme.TabPages.Add(tab); }
            panel.Controls.Add(sekme, 0, 4);
            var alt = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3 };
            for (int i = 0; i < 3; i++) alt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
            var ekle = Dugme("Parça Ekle"); var pDuzenle = Dugme("Parçayı Düzenle"); var sil = Dugme("Parçayı Sil"); sil.BackColor = ColorTranslator.FromHtml("#B85C5C");
            alt.Controls.Add(ekle, 0, 0); alt.Controls.Add(pDuzenle, 1, 0); alt.Controls.Add(sil, 2, 0); panel.Controls.Add(alt, 0, 5);
            var bilgi = Etiket("", 10, Koyu); panel.Controls.Add(bilgi, 0, 6);
            int listeIstek = 0, detayIstek = 0; bool yukleniyor = false, mesgul = false;
            bool Aktif() => !panel.IsDisposed && !panel.Disposing && panel.Parent != null;
            int ID() => liste.SelectedRows.Count == 1 ? Convert.ToInt32(liste.SelectedRows[0].Cells["ServisID"].Value) : 0;
            string Durum() => liste.SelectedRows.Count == 1 ? Convert.ToString(liste.SelectedRows[0].Cells["Durum"].Value) ?? "" : "";
            int ParcaID() => parcalar.SelectedRows.Count == 1 ? Convert.ToInt32(parcalar.SelectedRows[0].Cells["ParcaID"].Value) : 0;
            void Butonlar()
            {
                bool uygun = !mesgul && !yukleniyor && ID() != 0;
                baslat.Enabled = uygun && Durum() == "Bekliyor";
                duzenle.Enabled = bitir.Enabled = uygun && Durum() == "Onarımda";
                ekle.Enabled = uygun && Durum() == "Onarımda" && sekme.SelectedIndex == 1;
                pDuzenle.Enabled = sil.Enabled = ekle.Enabled && ParcaID() != 0;
                liste.Enabled = ara.Enabled = durum.Enabled = yenile.Enabled = !mesgul;
            }
            async Task DetayGetir()
            {
                int no = ++detayIstek; int id = ID();
                foreach (var g in tablolar) g.DataSource = null;
                Butonlar(); if (id == 0) return;
                string[] sql = {
                    @"SELECT ArizaAciklamasi AS [Arıza], OnarimAciklamasi AS [Onarım], FizikselDurum AS [Fiziksel Durum], TeslimAlinanAksesuarlar AS [Aksesuarlar], MusteriNotu AS [Müşteri Notu], CASE GarantiKapsaminda WHEN 1 THEN N'Garanti kapsamında' WHEN 0 THEN N'Garanti dışında' ELSE N'Karar bekliyor' END AS [Garanti Kararı], KabulTarihi AS [Kabul], TeslimTarihi AS [Teslim] FROM dbo.Servis_Kayitlari WHERE ServisID=@ID AND (@Kapsam IS NULL OR EXISTS (SELECT 1 FROM dbo.Servis_Kayitlari yetki WHERE yetki.ServisID=@ID AND yetki.TeknisyenID=@Kapsam))",
                    @"SELECT p.ParcaID, y.ParcaAdi AS [Parça], p.Adet, p.BirimFiyat AS [Birim Fiyat], p.Tutar FROM dbo.Servis_Parcalari p JOIN dbo.Yedek_Parcalar y ON p.ParcaID=y.ParcaID WHERE p.ServisID=@ID AND (@Kapsam IS NULL OR EXISTS (SELECT 1 FROM dbo.Servis_Kayitlari yetki WHERE yetki.ServisID=@ID AND yetki.TeknisyenID=@Kapsam)) ORDER BY p.ParcaID",
                    @"SELECT IscilikUcreti AS [İşçilik], ParcaToplam AS [Parça Bedeli], ToplamOnarimBedeli AS [Toplam], MusteriBorcu AS [Müşteri Borcu], Odenen AS [Ödenen], KalanBorc AS [Kalan Borç] FROM dbo.vw_ServisBorcDurumu WHERE ServisID=@ID AND (@Kapsam IS NULL OR EXISTS (SELECT 1 FROM dbo.Servis_Kayitlari yetki WHERE yetki.ServisID=@ID AND yetki.TeknisyenID=@Kapsam))",
                    @"SELECT EskiDurum AS [Eski Durum], YeniDurum AS [Yeni Durum], DegisimTarihi AS [Tarih] FROM dbo.Servis_Durum_Gecmisi WHERE ServisID=@ID AND (@Kapsam IS NULL OR EXISTS (SELECT 1 FROM dbo.Servis_Kayitlari yetki WHERE yetki.ServisID=@ID AND yetki.TeknisyenID=@Kapsam)) ORDER BY GecmisID" };
                try
                {
                    for (int i = 0; i < sql.Length; i++)
                    {
                        var dt = await OnarimSorgu(sql[i], p => p.Add("@ID", SqlDbType.Int).Value = id);
                        if (!Aktif() || no != detayIstek || ID() != id) return;
                        tablolar[i].DataSource = dt;
                        if (i == 1) parcalar.Columns["ParcaID"].Visible = false;
                        if (i == 2) foreach (DataGridViewColumn c in maliyet.Columns) { c.DefaultCellStyle.Format = "N2"; c.DefaultCellStyle.NullValue = "Karar bekliyor"; }
                        tablolar[i].ClearSelection();
                    }
                }
                catch (Exception ex) { if (Aktif() && no == detayIstek) bilgi.Text = "Detay hatası: " + ex.Message; }
                finally { if (Aktif() && no == detayIstek) Butonlar(); }
            }
            async Task Listele(int sec = 0)
            {
                int no = ++listeIstek; ++detayIstek; yukleniyor = true; Butonlar();
                string arama = ara.Text.Trim(), d = durum.Text;
                try
                {
                    var dt = await OnarimSorgu(@"SELECT s.ServisID, m.Ad+N' '+m.Soyad AS [Müşteri], c.Marka+N' '+c.Model AS [Cihaz], c.SeriNo AS [Seri No], s.ArizaAciklamasi AS [Arıza], t.Ad+N' '+t.Soyad AS [Teknisyen], s.Oncelik AS [Öncelik], s.Durum FROM dbo.Servis_Kayitlari s JOIN dbo.Cihazlar c ON s.CihazID=c.CihazID JOIN dbo.Musteriler m ON c.MusteriID=m.MusteriID JOIN dbo.Teknisyenler t ON s.TeknisyenID=t.TeknisyenID WHERE (@Kapsam IS NULL OR s.TeknisyenID=@Kapsam) AND (@Durum=N'Tümü' OR s.Durum=@Durum) AND (CONVERT(nvarchar(20),s.ServisID) LIKE @Ara OR m.Ad+N' '+m.Soyad LIKE @Ara OR c.SeriNo LIKE @Ara OR s.ArizaAciklamasi LIKE @Ara OR c.Marka+N' '+c.Model LIKE @Ara) ORDER BY s.ServisID", p => { p.Add("@Durum", SqlDbType.NVarChar, 30).Value = d; p.Add("@Ara", SqlDbType.NVarChar, 102).Value = "%" + arama + "%"; });
                    if (!Aktif() || no != listeIstek) return;
                    liste.DataSource = dt; liste.Columns["ServisID"].HeaderText = "Servis No";
                    foreach (DataGridViewColumn c in liste.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
                    liste.ClearSelection();
                    foreach (DataGridViewRow r in liste.Rows) if (Convert.ToInt32(r.Cells["ServisID"].Value) == sec) { liste.CurrentCell = r.Cells[0]; r.Selected = true; break; }
                    bilgi.Text = dt.Rows.Count + " servis kaydı";
                }
                catch (Exception ex) { if (Aktif() && no == listeIstek) { liste.DataSource = null; bilgi.Text = "Listeleme hatası: " + ex.Message; } }
                finally { if (Aktif() && no == listeIstek) { yukleniyor = false; Butonlar(); } }
                if (Aktif() && no == listeIstek) await DetayGetir();
            }
            async Task Islem(Func<Task> islem)
            {
                if (mesgul || yukleniyor || ID() == 0) return;
                int id = ID(); mesgul = true; Butonlar();
                try { await islem(); if (Aktif()) await Listele(id); }
                catch (Exception ex) { if (Aktif()) MessageBox.Show(this, ex.Message, "Onarım işlemi"); }
                finally { mesgul = false; if (Aktif()) Butonlar(); }
            }
            liste.SelectionChanged += async (s, e) => { if (Aktif() && !yukleniyor && !mesgul) await DetayGetir(); };
            parcalar.SelectionChanged += (s, e) => { if (Aktif()) Butonlar(); };
            sekme.SelectedIndexChanged += (s, e) => Butonlar();
            ara.TextChanged += async (s, e) => await Listele();
            durum.SelectedIndexChanged += async (s, e) => await Listele();
            yenile.Click += async (s, e) => await Listele(ID());
            fis.Click += async (s, e) => { if (mesgul || yukleniyor) return; mesgul = true; Butonlar(); try { await ServisFisiAc(ID(), true); } finally { mesgul = false; if (Aktif()) Butonlar(); } };
            baslat.Click += async (s, e) => { int id = ID(); await Islem(() => OnarimYaz(id, "Bekliyor", "UPDATE dbo.Servis_Kayitlari SET Durum=N'Onarımda' WHERE ServisID=@ID")); };
            duzenle.Click += async (s, e) => { int id = ID(); await Islem(() => OnarimBilgiFormu(id)); };
            bitir.Click += async (s, e) =>
            {
                int id = ID();
                if (MessageBox.Show(this, "Onarım tamamlanacak ve cihaz bugün teslim edilmiş olarak kaydedilecek. Kalan borç varsa ödeme ekranında takip edilecek. Devam edilsin mi?", "Teslim", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                await Islem(() => OnarimYaz(id, "Onarımda", @"IF EXISTS(SELECT 1 FROM dbo.Servis_Kayitlari WHERE ServisID=@ID AND (GarantiKapsaminda IS NULL OR NULLIF(LTRIM(RTRIM(OnarimAciklamasi)),N'') IS NULL OR KabulTarihi>CAST(GETDATE() AS date))) THROW 50020,N'Garanti kararı, onarım açıklaması ve geçerli kabul tarihi gereklidir.',1; UPDATE dbo.Servis_Kayitlari SET Durum=N'Tamamlandı',TeslimTarihi=CAST(GETDATE() AS date) WHERE ServisID=@ID;"));
            };
            ekle.Click += async (s, e) => { int id = ID(); await Islem(() => OnarimParcaFormu(id, 0)); };
            pDuzenle.Click += async (s, e) => { int id = ID(), pid = ParcaID(); if (pid != 0) await Islem(() => OnarimParcaFormu(id, pid)); };
            sil.Click += async (s, e) => { int id = ID(), pid = ParcaID(); if (pid == 0 || MessageBox.Show(this, "Parça kaydı silinsin mi? Stok otomatik iade edilir.", "Parça silme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return; await Islem(() => OnarimYaz(id, "Onarımda", "DELETE FROM dbo.Servis_Parcalari WHERE ServisID=@ID AND ParcaID=@P; IF @@ROWCOUNT=0 THROW 50021,N'Parça bulunamadı.',1;", p => p.Add("@P", SqlDbType.Int).Value = pid)); };
            icerik.Controls.Add(panel); Butonlar(); _ = Listele();
        }

        private TableLayoutPanel OnarimFormDuzen(Form f, int satir)
        {
            var g = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = satir };
            g.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155)); g.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < satir; i++) g.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / satir));
            f.Controls.Add(g); return g;
        }
        private void OnarimAlan(TableLayoutPanel g, string ad, Control c, int i) { g.Controls.Add(Etiket(ad, 11, Koyu, true), 0, i); c.Dock = DockStyle.Fill; g.Controls.Add(c, 1, i); }
        private bool OnarimTutarDogrula(Form pencere, TextBox kutu, string alan, out decimal tutar)
        {
            // Binlik ayırıcı kabul edilmez; ondalık ayırıcı Windows bölge ayarına göre kullanılır.
            string metin = kutu.Text.Trim();
            var kultur = CultureInfo.CurrentCulture;
            string ayirici = kultur.NumberFormat.NumberDecimalSeparator;
            int konum = metin.IndexOf(ayirici, StringComparison.Ordinal);
            bool fazlaOndalik = konum >= 0 && metin.Length - konum - ayirici.Length > 2;
            if (!decimal.TryParse(metin, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, kultur, out tutar)
                || tutar < 0 || tutar > 99999999.99M || fazlaOndalik)
            {
                MessageBox.Show(pencere, alan + " 0 ile 99999999" + ayirici + "99 arasında olmalı, en fazla iki ondalık basamak içermelidir. Binlik ayırıcı kullanmayınız.",
                    "Geçersiz tutar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                kutu.Focus(); kutu.SelectAll(); return false;
            }
            return true;
        }

        private async Task OnarimBilgiFormu(int id)
        {
            var dt = await OnarimSorgu("SELECT TeknisyenID,GarantiKapsaminda,OnarimAciklamasi,IscilikUcreti FROM dbo.Servis_Kayitlari WHERE ServisID=@ID AND (@Kapsam IS NULL OR EXISTS (SELECT 1 FROM dbo.Servis_Kayitlari yetki WHERE yetki.ServisID=@ID AND yetki.TeknisyenID=@Kapsam))", p => p.Add("@ID", SqlDbType.Int).Value = id);
            if (dt.Rows.Count != 1) throw new InvalidOperationException("Servis bulunamadı.");
            var t = await OnarimSorgu("SELECT TeknisyenID,Ad+N' '+Soyad+N' - '+UzmanlikAlani AS Ad FROM dbo.Teknisyenler WHERE (@Kapsam IS NULL OR TeknisyenID=@Kapsam) ORDER BY Ad,Soyad");
            var r = dt.Rows[0]; using var f = new Form { Text = "Onarım Bilgileri - " + id, ClientSize = new Size(650, 430), StartPosition = FormStartPosition.CenterParent, BackColor = Krem, Font = new Font("Segoe UI", 11), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
            var g = OnarimFormDuzen(f, 5);
            var teknisyen = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Ad", ValueMember = "TeknisyenID", DataSource = t };
            var garanti = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }; garanti.Items.AddRange(new object[] { "Karar bekliyor", "Garanti dışında", "Garanti kapsamında" }); garanti.SelectedIndex = r.IsNull("GarantiKapsaminda") ? 0 : Convert.ToBoolean(r["GarantiKapsaminda"]) ? 2 : 1;
            var aciklama = new TextBox { Multiline = true, MaxLength = 500, ScrollBars = ScrollBars.Vertical, Text = Convert.ToString(r["OnarimAciklamasi"]) ?? "" };
            var ucret = new TextBox { Text = Convert.ToDecimal(r["IscilikUcreti"]).ToString("0.00", CultureInfo.CurrentCulture) };
            OnarimAlan(g, "Teknisyen", teknisyen, 0); OnarimAlan(g, "Garanti kararı", garanti, 1); OnarimAlan(g, "Onarım açıklaması", aciklama, 2); OnarimAlan(g, "İşçilik ücreti", ucret, 3);
            var vaz = Dugme("Vazgeç"); vaz.DialogResult = DialogResult.Cancel; var kay = Dugme("Kaydet"); g.Controls.Add(vaz, 0, 4); g.Controls.Add(kay, 1, 4); f.CancelButton = vaz;
            teknisyen.Enabled = Yetkilendirme.YoneticiMi;
            f.Shown += (s, e) => teknisyen.SelectedValue = Convert.ToInt32(r["TeknisyenID"]);
            bool yaziliyor = false; f.FormClosing += (s, e) => { if (yaziliyor) e.Cancel = true; };
            kay.Click += async (s, e) => {
                if (yaziliyor) return; if (teknisyen.SelectedValue is not int tid) { MessageBox.Show(f, "Teknisyen seçiniz."); return; }
                if (!OnarimTutarDogrula(f, ucret, "İşçilik ücreti", out decimal iscilik)) return;
                yaziliyor = true; kay.Enabled = vaz.Enabled = false; try { await OnarimYaz(id, "Onarımda", "UPDATE dbo.Servis_Kayitlari SET TeknisyenID=@T,GarantiKapsaminda=@G,OnarimAciklamasi=@A,IscilikUcreti=@U WHERE ServisID=@ID", p => { p.Add("@T", SqlDbType.Int).Value = tid; p.Add("@G", SqlDbType.Bit).Value = garanti.SelectedIndex == 0 ? (object)DBNull.Value : garanti.SelectedIndex == 2; p.Add("@A", SqlDbType.NVarChar, 500).Value = string.IsNullOrWhiteSpace(aciklama.Text) ? (object)DBNull.Value : aciklama.Text.Trim(); var u = p.Add("@U", SqlDbType.Decimal); u.Precision = 10; u.Scale = 2; u.Value = iscilik; }); yaziliyor = false; f.DialogResult = DialogResult.OK; f.Close(); } catch (Exception ex) { MessageBox.Show(f, ex.Message); } finally { yaziliyor = false; if (!f.IsDisposed) { kay.Enabled = vaz.Enabled = true; } }
            };
            f.ShowDialog(this);
        }
        private async Task OnarimParcaFormu(int id, int pid)
        {
            var izin = await OnarimSorgu("SELECT ServisID FROM dbo.Servis_Kayitlari WHERE ServisID=@ID AND (@Kapsam IS NULL OR TeknisyenID=@Kapsam)", p => p.Add("@ID", SqlDbType.Int).Value = id);
            if (izin.Rows.Count != 1) throw new UnauthorizedAccessException("Bu servise erişim yetkiniz yok.");
            var stok = await OnarimSorgu("SELECT ParcaID,ParcaAdi+N' (Stok: '+CONVERT(nvarchar(20),StokMiktari)+N')' AS Ad,BirimFiyat FROM dbo.Yedek_Parcalar ORDER BY ParcaAdi");
            if (stok.Rows.Count == 0) throw new InvalidOperationException("Yedek parça kaydı yok.");
            DataRow? eski = null;
            if (pid != 0) { var dt = await OnarimSorgu("SELECT Adet,BirimFiyat FROM dbo.Servis_Parcalari WHERE ServisID=@ID AND ParcaID=@P AND (@Kapsam IS NULL OR EXISTS (SELECT 1 FROM dbo.Servis_Kayitlari yetki WHERE yetki.ServisID=@ID AND yetki.TeknisyenID=@Kapsam))", p => { p.Add("@ID", SqlDbType.Int).Value = id; p.Add("@P", SqlDbType.Int).Value = pid; }); if (dt.Rows.Count != 1) throw new InvalidOperationException("Parça kaydı bulunamadı."); eski = dt.Rows[0]; }
            using var f = new Form { Text = pid == 0 ? "Parça Ekle" : "Parçayı Düzenle", ClientSize = new Size(570, 290), StartPosition = FormStartPosition.CenterParent, BackColor = Krem, Font = new Font("Segoe UI", 11), FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
            var g = OnarimFormDuzen(f, 4);
            var parca = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Ad", ValueMember = "ParcaID", DataSource = stok };
            var adet = new TextBox { Text = (eski == null ? 1 : Convert.ToInt32(eski["Adet"])).ToString(CultureInfo.CurrentCulture) };
            var fiyat = new TextBox();
            void FiyatGetir() { if (pid == 0 && parca.SelectedItem is DataRowView v) fiyat.Text = Convert.ToDecimal(v["BirimFiyat"]).ToString("0.00", CultureInfo.CurrentCulture); }
            parca.SelectedIndexChanged += (s, e) => FiyatGetir();
            f.Shown += (s, e) => { if (pid != 0) { parca.SelectedValue = pid; parca.Enabled = false; fiyat.Text = Convert.ToDecimal(eski!["BirimFiyat"]).ToString("0.00", CultureInfo.CurrentCulture); } else { parca.SelectedIndex = 0; FiyatGetir(); } };
            OnarimAlan(g, "Yedek parça", parca, 0); OnarimAlan(g, "Adet", adet, 1); OnarimAlan(g, "Birim fiyat", fiyat, 2);
            var vaz = Dugme("Vazgeç"); vaz.DialogResult = DialogResult.Cancel; var kay = Dugme("Kaydet"); g.Controls.Add(vaz, 0, 3); g.Controls.Add(kay, 1, 3); f.CancelButton = vaz;
            bool yaziliyor = false; f.FormClosing += (s, e) => { if (yaziliyor) e.Cancel = true; };
            kay.Click += async (s, e) => {
                if (yaziliyor) return; if (parca.SelectedValue is not int pID) { MessageBox.Show(f, "Parça seçiniz."); return; }
                if (!int.TryParse(adet.Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int miktar) || miktar <= 0)
                {
                    MessageBox.Show(f, "Parça adedi pozitif bir tam sayı olmalıdır.", "Geçersiz adet", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    adet.Focus(); adet.SelectAll(); return;
                }
                if (!OnarimTutarDogrula(f, fiyat, "Birim fiyat", out decimal birimFiyat)) return;
                yaziliyor = true; kay.Enabled = vaz.Enabled = false; try { string sql = pid == 0 ? "IF EXISTS(SELECT 1 FROM dbo.Servis_Parcalari WHERE ServisID=@ID AND ParcaID=@P) THROW 50022,N'Bu parça zaten kayıtlı. Düzenle butonunu kullanınız.',1; INSERT INTO dbo.Servis_Parcalari(ServisID,ParcaID,Adet,BirimFiyat) VALUES(@ID,@P,@Adet,@Fiyat);" : "UPDATE dbo.Servis_Parcalari SET Adet=@Adet,BirimFiyat=@Fiyat WHERE ServisID=@ID AND ParcaID=@P; IF @@ROWCOUNT=0 THROW 50021,N'Parça bulunamadı.',1;"; await OnarimYaz(id, "Onarımda", sql, p => { p.Add("@P", SqlDbType.Int).Value = pID; p.Add("@Adet", SqlDbType.Int).Value = miktar; var u = p.Add("@Fiyat", SqlDbType.Decimal); u.Precision = 10; u.Scale = 2; u.Value = birimFiyat; }); yaziliyor = false; f.DialogResult = DialogResult.OK; f.Close(); } catch (Exception ex) { MessageBox.Show(f, ex.Message); } finally { yaziliyor = false; if (!f.IsDisposed) { kay.Enabled = vaz.Enabled = true; } }
            };
            f.ShowDialog(this);
        }
    }
}
