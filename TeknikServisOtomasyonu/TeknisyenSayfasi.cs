using System;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TeknikServisOtomasyonu
{
    public partial class Form1
    {
        private async Task<DataTable> TeknisyenSorgu(string sql, Action<SqlParameterCollection>? param = null)
        {
            using var cn = Veritabani.BaglantiOlustur();
            await cn.OpenAsync();
            using var cmd = new SqlCommand(sql, cn) { CommandTimeout = 15 };
            param?.Invoke(cmd.Parameters);
            using var rd = await cmd.ExecuteReaderAsync();
            var dt = new DataTable();
            dt.Load(rd);
            return dt;
        }

        private DataGridView TeknisyenTablo()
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

        private void TeknisyenSayfasiOlustur()
        {
            var panel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Krem,
                Padding = new Padding(20),
                ColumnCount = 1,
                RowCount = 8
            };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            panel.Controls.Add(Etiket("Teknisyen Yönetimi", 20, Koyu, true), 0, 0);
            var arama = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            arama.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            arama.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            var txt = new TextBox
            {
                Dock = DockStyle.Fill,
                MaxLength = 100,
                PlaceholderText = "Ad, soyad, telefon veya uzmanlık ara...",
                Font = new Font("Segoe UI", 12)
            };
            var yeni = Dugme("Yeni Teknisyen");
            arama.Controls.Add(txt, 0, 0); arama.Controls.Add(yeni, 1, 0);
            panel.Controls.Add(arama, 0, 1);
            var liste = TeknisyenTablo(); panel.Controls.Add(liste, 0, 2);
            var butonlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3 };
            for (int i = 0; i < 3; i++) butonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
            var duzenle = Dugme("Teknisyeni Düzenle"); var sil = Dugme("Teknisyeni Sil"); var yenile = Dugme("Listeyi Yenile");
            sil.BackColor = ColorTranslator.FromHtml("#B85C5C");
            butonlar.Controls.Add(duzenle, 0, 0); butonlar.Controls.Add(sil, 1, 0); butonlar.Controls.Add(yenile, 2, 0);
            panel.Controls.Add(butonlar, 0, 3);
            var kartlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4 };
            string[] adlar = { "ToplamServis", "Bekleyen", "Onarimda", "Tamamlanan" };
            string[] basliklar = { "Toplam servis", "Bekleyen", "Onarımda", "Tamamlanan" };
            var sayilar = new Label[4];
            for (int i = 0; i < 4; i++)
            {
                kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
                var kart = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Soluk, RowCount = 2, ColumnCount = 1 };
                kart.RowStyles.Add(new RowStyle(SizeType.Percent, 35)); kart.RowStyles.Add(new RowStyle(SizeType.Percent, 65));
                kart.Controls.Add(new Label { Text = basliklar[i], Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Koyu }, 0, 0);
                sayilar[i] = new Label { Text = "—", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Koyu, Font = new Font("Segoe UI", 17, FontStyle.Bold) };
                kart.Controls.Add(sayilar[i], 0, 1); kartlar.Controls.Add(kart, i, 0);
            }
            panel.Controls.Add(kartlar, 0, 4);
            var filtre = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
            filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
            var baslik = Etiket("Teknisyene Atanan Servisler", 14, Koyu, true);
            var durum = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            durum.Items.AddRange(new object[] { "Tümü", "Bekliyor", "Onarımda", "Tamamlandı" }); durum.SelectedIndex = 0;
            filtre.Controls.Add(baslik, 0, 0); filtre.Controls.Add(durum, 1, 0); panel.Controls.Add(filtre, 0, 5);
            var servisler = TeknisyenTablo(); panel.Controls.Add(servisler, 0, 6);
            var bilgi = Etiket("", 10, Koyu); panel.Controls.Add(bilgi, 0, 7);
            int listeIstek = 0, detayIstek = 0; bool yukleniyor = false, mesgul = false;
            bool Aktif() => !panel.IsDisposed && !panel.Disposing && panel.Parent != null;
            int ID() => liste.SelectedRows.Count == 1 ? Convert.ToInt32(liste.SelectedRows[0].Cells["TeknisyenID"].Value) : 0;
            void Butonlar() { yeni.Enabled = !mesgul; duzenle.Enabled = sil.Enabled = !mesgul && !yukleniyor && ID() != 0; }
            async Task Detay()
            {
                if (!Aktif() || yukleniyor) return;
                int istek = ++detayIstek, id = ID(); string secim = durum.Text;
                servisler.DataSource = null;
                foreach (var l in sayilar) l.Text = "—";
                Butonlar();
                if (id == 0) return;
                try
                {
                    var ozet = await TeknisyenSorgu("SELECT ToplamServis,Bekleyen,Onarimda,Tamamlanan FROM dbo.vw_TeknisyenIsYuku WHERE TeknisyenID=@ID", p => p.Add("@ID", SqlDbType.Int).Value = id);
                    var dt = await TeknisyenSorgu(@"SELECT s.ServisID AS [Servis No], m.Ad+N' '+m.Soyad AS [Müşteri], c.Marka+N' '+c.Model AS [Cihaz], s.ArizaAciklamasi AS [Arıza], s.KabulTarihi AS [Kabul Tarihi], s.Durum
                        FROM dbo.Servis_Kayitlari s JOIN dbo.Cihazlar c ON c.CihazID=s.CihazID JOIN dbo.Musteriler m ON m.MusteriID=c.MusteriID
                        WHERE s.TeknisyenID=@ID AND (@Durum=N'Tümü' OR s.Durum=@Durum) ORDER BY s.ServisID ASC", p => { p.Add("@ID", SqlDbType.Int).Value = id; p.Add("@Durum", SqlDbType.NVarChar, 30).Value = secim; });
                    if (!Aktif() || istek != detayIstek || ID() != id) return;
                    if (ozet.Rows.Count > 0) for (int i = 0; i < 4; i++) sayilar[i].Text = Convert.ToString(ozet.Rows[0][adlar[i]]) ?? "0";
                    servisler.DataSource = dt;
                }
                catch (Exception ex) { if (Aktif() && istek == detayIstek) bilgi.Text = "Detay hatası: " + ex.Message; }
            }
            async Task Listele(int secilecek = 0)
            {
                if (!Aktif()) return;
                int istek = ++listeIstek; ++detayIstek; yukleniyor = true; Butonlar();
                int ilk = liste.FirstDisplayedScrollingRowIndex;
                try
                {
                    var dt = await TeknisyenSorgu(@"SELECT TeknisyenID,Ad,Soyad,Telefon,UzmanlikAlani FROM dbo.Teknisyenler WHERE Ad+N' '+Soyad LIKE @A OR Telefon LIKE @A OR UzmanlikAlani LIKE @A ORDER BY TeknisyenID ASC", p => p.Add("@A", SqlDbType.NVarChar, 102).Value = "%" + txt.Text.Trim() + "%");
                    if (!Aktif() || istek != listeIstek) return;
                    liste.DataSource = dt;
                    liste.Columns["TeknisyenID"].HeaderText = "Teknisyen No";
                    liste.Columns["UzmanlikAlani"].HeaderText = "Uzmanlık Alanı";
                    foreach (DataGridViewColumn c in liste.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
                    liste.ClearSelection();
                    foreach (DataGridViewRow r in liste.Rows) if (Convert.ToInt32(r.Cells["TeknisyenID"].Value) == secilecek) { liste.CurrentCell = r.Cells["Ad"]; r.Selected = true; break; }
                    if (ilk >= 0 && ilk < liste.Rows.Count) liste.FirstDisplayedScrollingRowIndex = ilk;
                    bilgi.Text = dt.Rows.Count + " teknisyen listelendi.";
                }
                catch (Exception ex) { if (Aktif() && istek == listeIstek) { liste.DataSource = null; bilgi.Text = "Listeleme hatası: " + ex.Message; } }
                finally { if (Aktif() && istek == listeIstek) { yukleniyor = false; Butonlar(); } }
                if (Aktif() && istek == listeIstek) await Detay();
            }
            liste.SelectionChanged += async (s, e) => { if (!yukleniyor) await Detay(); };
            durum.SelectedIndexChanged += async (s, e) => await Detay();
            var zamanlayici = new System.Windows.Forms.Timer { Interval = 300 };
            zamanlayici.Tick += async (s, e) => { zamanlayici.Stop(); await Listele(); };
            txt.TextChanged += (s, e) => { zamanlayici.Stop(); zamanlayici.Start(); };
            panel.Disposed += (s, e) => zamanlayici.Dispose();
            yenile.Click += async (s, e) => await Listele(ID());
            async Task FormAc(int id)
            {
                if (mesgul || !Aktif()) return;
                mesgul = true; Butonlar();
                try
                {
                    int sonuc = TeknisyenKayitFormu(id);
                    if (sonuc != 0 && Aktif()) { zamanlayici.Stop(); txt.Clear(); zamanlayici.Stop(); await Listele(sonuc); }
                }
                finally { mesgul = false; if (Aktif()) Butonlar(); }
            }
            yeni.Click += async (s, e) => await FormAc(0);
            duzenle.Click += async (s, e) => { if (ID() != 0) await FormAc(ID()); };
            sil.Click += async (s, e) =>
            {
                int id = ID(); if (id == 0 || mesgul) return;
                if (MessageBox.Show(this, "Seçilen teknisyen silinsin mi?", "Teknisyen Silme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
                mesgul = true; Butonlar();
                try
                {
                    using var cn = Veritabani.BaglantiOlustur(); await cn.OpenAsync();
                    using var cmd = new SqlCommand(@"DELETE FROM dbo.Teknisyenler WHERE TeknisyenID=@ID AND NOT EXISTS (SELECT 1 FROM dbo.Servis_Kayitlari WHERE TeknisyenID=@ID)", cn) { CommandTimeout = 15 };
                    cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                    if (await cmd.ExecuteNonQueryAsync() == 0) MessageBox.Show(this, "Teknisyenin servis geçmişi var veya kayıt bulunamadı. Silinmedi.");
                    else { if (Aktif()) await Listele(); MessageBox.Show(this, "Teknisyen silindi."); }
                }
                catch (SqlException ex) when (ex.Number == 547) { MessageBox.Show(this, "İlişkili kayıtları olan teknisyen silinemez."); }
                catch (Exception ex) { MessageBox.Show(this, "Silme hatası: " + ex.Message); }
                finally { mesgul = false; if (Aktif()) Butonlar(); }
            };
            icerik.Controls.Add(panel); Butonlar();
            _ = Listele();
        }

        private int TeknisyenKayitFormu(int id)
        {
            int sonuc = 0;
            using var pencere = new Form { Text = id == 0 ? "Yeni Teknisyen" : "Teknisyeni Düzenle", ClientSize = new Size(540, 390), StartPosition = FormStartPosition.CenterParent, BackColor = Krem, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, Font = new Font("Segoe UI", 11) };
            var form = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 2, RowCount = 6 };
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145)); form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < 6; i++) form.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 6));
            var baslik = Etiket(pencere.Text, 18, Koyu, true); form.Controls.Add(baslik, 0, 0); form.SetColumnSpan(baslik, 2);
            string[] adlar = { "Ad", "Soyad", "Telefon", "Uzmanlık Alanı" }; int[] max = { 50, 50, 20, 100 }; var kutular = new TextBox[4];
            for (int i = 0; i < 4; i++) { kutular[i] = new TextBox { Dock = DockStyle.Fill, MaxLength = max[i] }; form.Controls.Add(Etiket(adlar[i], 11, Koyu), 0, i + 1); form.Controls.Add(kutular[i], 1, i + 1); }
            var kaydet = Dugme("Kaydet"); var vazgec = Dugme("Vazgeç"); vazgec.DialogResult = DialogResult.Cancel;
            form.Controls.Add(vazgec, 0, 5); form.Controls.Add(kaydet, 1, 5); pencere.Controls.Add(form); pencere.AcceptButton = kaydet; pencere.CancelButton = vazgec;
            bool hazir = id == 0, yaziliyor = false; kaydet.Enabled = hazir;
            pencere.Shown += async (s, e) =>
            {
                if (id == 0) return;
                try
                {
                    var dt = await TeknisyenSorgu("SELECT Ad,Soyad,Telefon,UzmanlikAlani FROM dbo.Teknisyenler WHERE TeknisyenID=@ID", p => p.Add("@ID", SqlDbType.Int).Value = id);
                    if (pencere.IsDisposed) return;
                    if (dt.Rows.Count != 1) { MessageBox.Show(pencere, "Teknisyen bulunamadı."); pencere.Close(); return; }
                    for (int i = 0; i < 4; i++) kutular[i].Text = Convert.ToString(dt.Rows[0][i]) ?? "";
                    hazir = true; kaydet.Enabled = true;
                }
                catch (Exception ex) { if (!pencere.IsDisposed) { MessageBox.Show(pencere, "Yükleme hatası: " + ex.Message); pencere.Close(); } }
            };
            pencere.FormClosing += (s, e) => { if (yaziliyor) e.Cancel = true; };
            kaydet.Click += async (s, e) =>
            {
                if (!hazir || yaziliyor) return;
                string ad = kutular[0].Text.Trim(), soyad = kutular[1].Text.Trim(), tel = Regex.Replace(kutular[2].Text.Trim(), @"[\s()-]", ""), uzman = kutular[3].Text.Trim();
                string isimDeseni = @"^[A-Za-zÇĞİÖŞÜçğıöşü]+(?:[ '\-][A-Za-zÇĞİÖŞÜçğıöşü]+)*$";
                if (!Regex.IsMatch(ad, isimDeseni) || !Regex.IsMatch(soyad, isimDeseni)) { MessageBox.Show(pencere, "Geçerli ad ve soyad giriniz (rakam veya geçersiz karakter kullanmayınız)."); return; }
                if (!Regex.IsMatch(tel, @"^\+?[0-9]{7,15}$")) { MessageBox.Show(pencere, "Geçerli bir telefon numarası giriniz."); return; }
                if (!Regex.IsMatch(uzman, @"\p{L}")) { MessageBox.Show(pencere, "Geçerli bir uzmanlık alanı giriniz."); return; }
                yaziliyor = true; kaydet.Enabled = vazgec.Enabled = false; foreach (var k in kutular) k.Enabled = false;
                try
                {
                    using var cn = Veritabani.BaglantiOlustur(); await cn.OpenAsync();
                    string sql = id == 0 ? @"INSERT INTO dbo.Teknisyenler (Ad,Soyad,Telefon,UzmanlikAlani) OUTPUT INSERTED.TeknisyenID VALUES (@Ad,@Soyad,@Tel,@Uzman)" : @"UPDATE dbo.Teknisyenler SET Ad=@Ad,Soyad=@Soyad,Telefon=@Tel,UzmanlikAlani=@Uzman WHERE TeknisyenID=@ID";
                    using var cmd = new SqlCommand(sql, cn) { CommandTimeout = 15 };
                    cmd.Parameters.Add("@Ad", SqlDbType.NVarChar, 50).Value = ad; cmd.Parameters.Add("@Soyad", SqlDbType.NVarChar, 50).Value = soyad; cmd.Parameters.Add("@Tel", SqlDbType.NVarChar, 20).Value = tel; cmd.Parameters.Add("@Uzman", SqlDbType.NVarChar, 100).Value = uzman;
                    if (id == 0) sonuc = Convert.ToInt32(await cmd.ExecuteScalarAsync());
                    else { cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id; if (await cmd.ExecuteNonQueryAsync() == 0) throw new InvalidOperationException("Teknisyen bulunamadı."); sonuc = id; }
                    yaziliyor = false; pencere.DialogResult = DialogResult.OK; pencere.Close();
                }
                catch (Exception ex) { MessageBox.Show(pencere, "Kayıt hatası: " + ex.Message); }
                finally { yaziliyor = false; if (!pencere.IsDisposed) { kaydet.Enabled = vazgec.Enabled = true; foreach (var k in kutular) k.Enabled = true; } }
            };
            return pencere.ShowDialog(this) == DialogResult.OK ? sonuc : 0;
        }
    }
}
