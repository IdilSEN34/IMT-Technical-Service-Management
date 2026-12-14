using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TeknikServisOtomasyonu
{
    public partial class Form1
    {
        private async Task<DataTable> StokSorgu(string sql, Action<SqlParameterCollection>? param = null)
        {
            using var cn = Veritabani.BaglantiOlustur();
            await cn.OpenAsync();
            using var cmd = new SqlCommand(sql, cn) { CommandTimeout = 15 };
            param?.Invoke(cmd.Parameters);
            using var rd = await cmd.ExecuteReaderAsync();
            var dt = new DataTable(); dt.Load(rd); return dt;
        }

        private DataGridView StokTablo()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Ada;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Koyu;
            g.DefaultCellStyle.SelectionBackColor = Soluk;
            g.DefaultCellStyle.SelectionForeColor = Koyu;
            g.AlternatingRowsDefaultCellStyle.BackColor = Krem;
            return g;
        }

        private void StokSayfasiOlustur()
        {
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Krem, Padding = new Padding(20), ColumnCount = 1, RowCount = 8 };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            panel.Controls.Add(Etiket("Stok Yönetimi", 20, Koyu, true), 0, 0);
            var kartlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1 };
            string[] basliklar = { "Parça çeşidi", "Toplam stok adedi", "Kritik stok (0–5)", "Toplam stok değeri" };
            var sayilar = new Label[4];
            for (int i = 0; i < 4; i++)
            {
                kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
                var kart = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Soluk, RowCount = 2, ColumnCount = 1 };
                kart.RowStyles.Add(new RowStyle(SizeType.Percent, 35)); kart.RowStyles.Add(new RowStyle(SizeType.Percent, 65));
                kart.Controls.Add(new Label { Text = basliklar[i], Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Koyu }, 0, 0);
                sayilar[i] = new Label { Text = "—", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Koyu, Font = new Font("Segoe UI", 16, FontStyle.Bold) };
                kart.Controls.Add(sayilar[i], 0, 1); kartlar.Controls.Add(kart, i, 0);
            }
            panel.Controls.Add(kartlar, 0, 1);
            var arama = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            arama.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); arama.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170)); arama.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            var txt = new TextBox { Dock = DockStyle.Fill, MaxLength = 100, PlaceholderText = "Parça adı veya numarası ara...", Font = new Font("Segoe UI", 12) };
            var filtre = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            filtre.Items.AddRange(new object[] { "Tümü", "Kritik stok", "Tükenenler" }); filtre.SelectedIndex = 0;
            var yeni = Dugme("Yeni Parça"); arama.Controls.Add(txt, 0, 0); arama.Controls.Add(filtre, 1, 0); arama.Controls.Add(yeni, 2, 0); panel.Controls.Add(arama, 0, 2);
            var liste = StokTablo(); panel.Controls.Add(liste, 0, 3);
            var butonlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 1 };
            var duzenle = Dugme("Parçayı Düzenle"); var giris = Dugme("Stok Girişi"); var cikis = Dugme("Stok Çıkışı"); var sil = Dugme("Parçayı Sil"); var yenile = Dugme("Listeyi Yenile");
            sil.BackColor = ColorTranslator.FromHtml("#B85C5C");
            Control[] dugmeler = { duzenle, giris, cikis, sil, yenile };
            for (int i = 0; i < 5; i++) { butonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20)); butonlar.Controls.Add(dugmeler[i], i, 0); }
            panel.Controls.Add(butonlar, 0, 4);
            panel.Controls.Add(Etiket("Parçanın Kullanıldığı Servisler", 14, Koyu, true), 0, 5);
            var servisler = StokTablo(); panel.Controls.Add(servisler, 0, 6);
            var bilgi = Etiket("", 10, Koyu); panel.Controls.Add(bilgi, 0, 7);
            bool yukleniyor = false, mesgul = false; int listeIstek = 0, detayIstek = 0;
            bool Aktif() => !panel.IsDisposed && !panel.Disposing && panel.Parent != null;
            int ID() => liste.SelectedRows.Count == 1 && liste.Columns.Contains("ParcaID") ? Convert.ToInt32(liste.SelectedRows[0].Cells["ParcaID"].Value) : 0;
            void Butonlar() { yeni.Enabled = yenile.Enabled = !mesgul; duzenle.Enabled = giris.Enabled = cikis.Enabled = sil.Enabled = !mesgul && !yukleniyor && ID() != 0; }
            async Task Detay()
            {
                if (!Aktif() || yukleniyor) return;
                int istek = ++detayIstek, id = ID(); servisler.DataSource = null; Butonlar();
                if (id == 0) return;
                try
                {
                    var dt = await StokSorgu(@"SELECT sp.ServisID AS [Servis No], m.Ad+N' '+m.Soyad AS [Müşteri], c.Marka+N' '+c.Model AS [Cihaz], sp.Adet, sp.BirimFiyat AS [Birim Fiyat], sp.Tutar, s.Durum FROM dbo.Servis_Parcalari sp JOIN dbo.Servis_Kayitlari s ON s.ServisID=sp.ServisID JOIN dbo.Cihazlar c ON c.CihazID=s.CihazID JOIN dbo.Musteriler m ON m.MusteriID=c.MusteriID WHERE sp.ParcaID=@ID ORDER BY sp.ServisID", p => p.Add("@ID", SqlDbType.Int).Value = id);
                    if (!Aktif() || istek != detayIstek || ID() != id) return;
                    servisler.DataSource = dt;
                    servisler.Columns["Birim Fiyat"].DefaultCellStyle.Format = "N2"; servisler.Columns["Tutar"].DefaultCellStyle.Format = "N2";
                }
                catch (Exception ex) { if (Aktif() && istek == detayIstek) bilgi.Text = "Detay hatası: " + ex.Message; }
            }
            async Task Listele(int secilecek = 0)
            {
                if (!Aktif()) return;
                int istek = ++listeIstek; ++detayIstek; yukleniyor = true; Butonlar();
                int ilk = liste.FirstDisplayedScrollingRowIndex; string aranan = txt.Text.Trim(); int f = filtre.SelectedIndex;
                try
                {
                    var dt = await StokSorgu(@"SELECT ParcaID,ParcaAdi,BirimFiyat,StokMiktari,CASE WHEN StokMiktari=0 THEN N'Tükendi' WHEN StokMiktari<=5 THEN N'Kritik' ELSE N'Normal' END AS Durum FROM dbo.Yedek_Parcalar WHERE (ParcaAdi LIKE @A OR CONVERT(nvarchar(20),ParcaID) LIKE @A) AND (@F=0 OR (@F=1 AND StokMiktari<=5) OR (@F=2 AND StokMiktari=0)) ORDER BY ParcaID", p => { p.Add("@A", SqlDbType.NVarChar, 102).Value = "%" + aranan + "%"; p.Add("@F", SqlDbType.Int).Value = f; });
                    var ozet = await StokSorgu(@"SELECT COUNT(*) AS Cesit, COALESCE(SUM(CONVERT(bigint,StokMiktari)),0) AS Adet, (SELECT COUNT(*) FROM dbo.vw_KritikStok) AS Kritik, COALESCE(SUM(CONVERT(decimal(38,2),StokMiktari*BirimFiyat)),0) AS Deger FROM dbo.Yedek_Parcalar");
                    if (!Aktif() || istek != listeIstek) return;
                    liste.DataSource = dt;
                    string[] kolon = { "ParcaID", "ParcaAdi", "BirimFiyat", "StokMiktari" }; string[] ad = { "Parça No", "Parça Adı", "Birim Fiyat (TL)", "Stok" };
                    for (int i = 0; i < kolon.Length; i++) liste.Columns[kolon[i]].HeaderText = ad[i];
                    liste.Columns["BirimFiyat"].DefaultCellStyle.Format = "N2";
                    foreach (DataGridViewColumn c in liste.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
                    liste.ClearSelection();
                    foreach (DataGridViewRow r in liste.Rows)
                    {
                        string durum = Convert.ToString(r.Cells["Durum"].Value) ?? "";
                        if (durum == "Tükendi") r.Cells["Durum"].Style.ForeColor = Color.Firebrick;
                        else if (durum == "Kritik") r.Cells["Durum"].Style.ForeColor = Color.DarkGoldenrod;
                        if (Convert.ToInt32(r.Cells["ParcaID"].Value) == secilecek) { liste.CurrentCell = r.Cells["ParcaAdi"]; r.Selected = true; }
                    }
                    if (ilk >= 0 && ilk < liste.Rows.Count) liste.FirstDisplayedScrollingRowIndex = ilk;
                    var o = ozet.Rows[0]; for (int i = 0; i < 3; i++) sayilar[i].Text = Convert.ToString(o[i]) ?? "0";
                    sayilar[3].Text = Convert.ToDecimal(o[3]).ToString("N2") + " TL";
                    bilgi.Text = dt.Rows.Count + " parça listelendi. Sayaçlar tüm stok içindir.";
                }
                catch (Exception ex) { if (Aktif() && istek == listeIstek) { liste.DataSource = null; servisler.DataSource = null; foreach (var l in sayilar) l.Text = "—"; bilgi.Text = "Listeleme hatası: " + ex.Message; } }
                finally { if (Aktif() && istek == listeIstek) { yukleniyor = false; Butonlar(); } }
                if (Aktif() && istek == listeIstek) await Detay();
            }
            var zamanlayici = new System.Windows.Forms.Timer { Interval = 300 };
            zamanlayici.Tick += async (s, e) => { zamanlayici.Stop(); await Listele(ID()); };
            txt.TextChanged += (s, e) => { zamanlayici.Stop(); zamanlayici.Start(); };
            filtre.SelectedIndexChanged += async (s, e) => await Listele(ID());
            liste.SelectionChanged += async (s, e) => { if (!yukleniyor) await Detay(); };
            panel.Disposed += (s, e) => zamanlayici.Dispose();
            yenile.Click += async (s, e) => await Listele(ID());
            async Task FormAc(int id, int hareket)
            {
                if (mesgul || !Aktif()) return;
                mesgul = true; Butonlar();
                try
                {
                    int sonuc = StokKayitFormu(id, hareket);
                    if (sonuc != 0 && Aktif()) { if (id == 0) { txt.Clear(); filtre.SelectedIndex = 0; zamanlayici.Stop(); } await Listele(sonuc); }
                }
                finally { mesgul = false; if (Aktif()) Butonlar(); }
            }
            yeni.Click += async (s, e) => await FormAc(0, 0);
            duzenle.Click += async (s, e) => { if (ID() != 0) await FormAc(ID(), 0); };
            giris.Click += async (s, e) => { if (ID() != 0) await FormAc(ID(), 1); };
            cikis.Click += async (s, e) => { if (ID() != 0) await FormAc(ID(), -1); };
            sil.Click += async (s, e) =>
            {
                int id = ID(); if (id == 0 || mesgul) return;
                if (MessageBox.Show(this, "Seçilen parça silinsin mi? Stok miktarı sıfır olmalı ve servis kullanımı bulunmamalı.", "Parça Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                mesgul = true; Butonlar();
                try
                {
                    using var cn = Veritabani.BaglantiOlustur(); await cn.OpenAsync();
                    using var cmd = new SqlCommand(@"DELETE FROM dbo.Yedek_Parcalar WHERE ParcaID=@ID AND StokMiktari=0 AND NOT EXISTS (SELECT 1 FROM dbo.Servis_Parcalari WHERE ParcaID=@ID); SELECT @@ROWCOUNT;", cn) { CommandTimeout = 15 };
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                    if (Convert.ToInt32(await cmd.ExecuteScalarAsync()) == 0) MessageBox.Show(this, "Parça bulunamadı, stok miktarı sıfır değil veya servislerde kullanılmış. Silinmedi.");
                    else { if (Aktif()) await Listele(); MessageBox.Show(this, "Parça silindi."); }
                }
                catch (SqlException ex) when (ex.Number == 547) { MessageBox.Show(this, "Servislerde kullanılan parça silinemez."); }
                catch (Exception ex) { MessageBox.Show(this, "Silme hatası: " + ex.Message); }
                finally { mesgul = false; if (Aktif()) Butonlar(); }
            };
            icerik.Controls.Add(panel); Butonlar(); _ = Listele();
        }

        // hareket: 0 = yeni/düzenle, 1 = stok girişi, -1 = stok çıkışı
        private int StokKayitFormu(int id, int hareket)
        {
            int sonuc = 0; bool hazir = id == 0, yaziliyor = false;
            string baslik = hareket == 1 ? "Stok Girişi" : hareket == -1 ? "Stok Çıkışı" : id == 0 ? "Yeni Parça" : "Parçayı Düzenle";
            using var pencere = new Form { Text = baslik, ClientSize = new Size(570, 370), StartPosition = FormStartPosition.CenterParent, BackColor = Krem, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, Font = new Font("Segoe UI", 11) };
            var form = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 2, RowCount = 6 };
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 175)); form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 6; i++) form.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 6));
            var ust = Etiket(baslik, 18, Koyu, true); form.Controls.Add(ust, 0, 0); form.SetColumnSpan(ust, 2);
            var ad = new TextBox { Dock = DockStyle.Fill, MaxLength = 100, ReadOnly = hareket != 0 };
            var fiyat = new TextBox { Dock = DockStyle.Fill, MaxLength = 30, Text = "0", ReadOnly = hareket != 0 };
            var stok = new TextBox { Dock = DockStyle.Fill, MaxLength = 12, Text = "0", ReadOnly = id != 0 };
            var miktar = new TextBox { Dock = DockStyle.Fill, MaxLength = 12 };
            form.Controls.Add(Etiket("Parça adı", 11, Koyu), 0, 1); form.Controls.Add(ad, 1, 1);
            form.Controls.Add(Etiket("Birim fiyat (TL)", 11, Koyu), 0, 2); form.Controls.Add(fiyat, 1, 2);
            form.Controls.Add(Etiket(id == 0 ? "Başlangıç stoku" : "Mevcut stok", 11, Koyu), 0, 3); form.Controls.Add(stok, 1, 3);
            if (hareket != 0) { form.Controls.Add(Etiket("İşlem adedi", 11, Koyu), 0, 4); form.Controls.Add(miktar, 1, 4); }
            else if (id != 0) { var not = Etiket("Stok miktarı giriş/çıkış ile değiştirilir.", 10, Koyu); form.Controls.Add(not, 0, 4); form.SetColumnSpan(not, 2); }
            var kaydet = Dugme("Kaydet"); var vazgec = Dugme("Vazgeç"); vazgec.DialogResult = DialogResult.Cancel;
            form.Controls.Add(vazgec, 0, 5); form.Controls.Add(kaydet, 1, 5); pencere.Controls.Add(form); pencere.AcceptButton = kaydet; pencere.CancelButton = vazgec; kaydet.Enabled = hazir;
            pencere.FormClosing += (s, e) => { if (yaziliyor) e.Cancel = true; };
            pencere.Shown += async (s, e) =>
            {
                if (id == 0) return;
                try
                {
                    var dt = await StokSorgu("SELECT ParcaAdi,BirimFiyat,StokMiktari FROM dbo.Yedek_Parcalar WHERE ParcaID=@ID", p => p.Add("@ID", SqlDbType.Int).Value = id);
                    if (pencere.IsDisposed) return;
                    if (dt.Rows.Count != 1) { MessageBox.Show(pencere, "Parça bulunamadı."); pencere.Close(); return; }
                    var r = dt.Rows[0]; ad.Text = Convert.ToString(r[0]); fiyat.Text = Convert.ToDecimal(r[1]).ToString("0.00"); stok.Text = Convert.ToString(r[2]); hazir = true; kaydet.Enabled = true;
                    if (hareket != 0) miktar.Focus();
                }
                catch (Exception ex) { if (!pencere.IsDisposed) { MessageBox.Show(pencere, "Yükleme hatası: " + ex.Message); pencere.Close(); } }
            };
            kaydet.Click += async (s, e) =>
            {
                if (!hazir || yaziliyor) return;
                decimal bedel = 0; int adet = 0;
                void Uyar(string mesaj, Control kutu) { MessageBox.Show(pencere, mesaj, "Geçersiz giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning); kutu.Focus(); }
                if (hareket == 0)
                {
                    if (!Regex.IsMatch(ad.Text.Trim(), @"\p{L}")) { Uyar("Parça adı boş veya sadece sayı/sembol olamaz.", ad); return; }
                    if (!decimal.TryParse(fiyat.Text.Trim(), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.CurrentCulture, out bedel) || bedel < 0 || bedel > 99999999.99m || decimal.Round(bedel, 2) != bedel) { Uyar("Birim fiyat 0 ile 99.999.999,99 arasında, en fazla iki ondalık basamaklı olmalı.", fiyat); return; }
                    if (id == 0 && (!int.TryParse(stok.Text.Trim(), out adet) || adet < 0)) { Uyar("Başlangıç stoku sıfır veya pozitif tam sayı olmalı.", stok); return; }
                }
                else if (!int.TryParse(miktar.Text.Trim(), out adet) || adet <= 0) { Uyar("İşlem adedi pozitif tam sayı olmalı.", miktar); return; }
                yaziliyor = true; kaydet.Enabled = vazgec.Enabled = false;
                try
                {
                    using var cn = Veritabani.BaglantiOlustur(); await cn.OpenAsync();
                    string sql = hareket == 1 ? @"UPDATE dbo.Yedek_Parcalar SET StokMiktari=StokMiktari+@Adet WHERE ParcaID=@ID AND CONVERT(bigint,StokMiktari)+@Adet<=2147483647; SELECT @@ROWCOUNT;" : hareket == -1 ? @"UPDATE dbo.Yedek_Parcalar SET StokMiktari=StokMiktari-@Adet WHERE ParcaID=@ID AND StokMiktari>=@Adet; SELECT @@ROWCOUNT;" : id == 0 ? @"DECLARE @Yeni TABLE (ID int); INSERT INTO dbo.Yedek_Parcalar(ParcaAdi,BirimFiyat,StokMiktari) OUTPUT INSERTED.ParcaID INTO @Yeni VALUES(@Ad,@Fiyat,@Adet); SELECT ID FROM @Yeni;" : @"UPDATE dbo.Yedek_Parcalar SET ParcaAdi=@Ad,BirimFiyat=@Fiyat WHERE ParcaID=@ID; SELECT @@ROWCOUNT;";
                    using var cmd = new SqlCommand(sql, cn) { CommandTimeout = 15 };
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id; cmd.Parameters.Add("@Adet", SqlDbType.Int).Value = adet;
                    cmd.Parameters.Add("@Ad", SqlDbType.NVarChar, 100).Value = ad.Text.Trim(); var fp = cmd.Parameters.Add("@Fiyat", SqlDbType.Decimal); fp.Precision = 10; fp.Scale = 2; fp.Value = bedel;
                    int n = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    if (n == 0) { MessageBox.Show(pencere, hareket == -1 ? "Yetersiz stok veya parça bulunamadı. İşlem yapılmadı." : "Kayıt bulunamadı veya stok üst sınırı aşıldı. İşlem yapılmadı."); return; }
                    sonuc = id == 0 ? n : id; yaziliyor = false; pencere.DialogResult = DialogResult.OK; pencere.Close();
                }
                catch (Exception ex) { MessageBox.Show(pencere, "Kayıt hatası: " + ex.Message); }
                finally { yaziliyor = false; if (!pencere.IsDisposed) { kaydet.Enabled = hazir; vazgec.Enabled = true; } }
            };
            pencere.ShowDialog(this); return sonuc;
        }
    }
}
