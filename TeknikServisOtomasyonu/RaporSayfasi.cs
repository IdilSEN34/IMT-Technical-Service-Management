using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TeknikServisOtomasyonu
{
    public partial class Form1
    {
        private async Task<DataTable> RaporSorgu(string sql, DateTime bas, DateTime bit)
        {
            using var cn = Veritabani.BaglantiOlustur();
            await cn.OpenAsync();
            using var cmd = new SqlCommand(sql, cn) { CommandTimeout = 30 };
            cmd.Parameters.Add("@Bas", SqlDbType.Date).Value = bas.Date;
            cmd.Parameters.Add("@Bit", SqlDbType.Date).Value = bit.Date;
            using var reader = await cmd.ExecuteReaderAsync();
            var dt = new DataTable(); dt.Load(reader); return dt;
        }

        private void RaporSayfasiOlustur()
        {
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Krem, Padding = new Padding(16), ColumnCount = 1, RowCount = 6 };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 125));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            panel.Controls.Add(Etiket("Raporlar ve İstatistikler", 20, Koyu, true), 0, 0);
            var filtre = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 2 };
            filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            filtre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            filtre.RowStyles.Add(new RowStyle(SizeType.Percent, 40)); filtre.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
            var bas = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short, Value = new DateTime(DateTime.Today.Year, 1, 1) };
            var bit = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            filtre.Controls.Add(new Label { Text = "Başlangıç tarihi", Dock = DockStyle.Fill, ForeColor = Koyu }, 0, 0);
            filtre.Controls.Add(new Label { Text = "Bitiş tarihi", Dock = DockStyle.Fill, ForeColor = Koyu }, 1, 0);
            filtre.Controls.Add(bas, 0, 1); filtre.Controls.Add(bit, 1, 1);
            var getir = Dugme("Raporla"); getir.Dock = DockStyle.Fill; filtre.Controls.Add(getir, 2, 0); filtre.SetRowSpan(getir, 2);
            panel.Controls.Add(filtre, 0, 1);
            var kartlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1 };
            string[] adlar = { "Kabul edilen servis", "Tamamlanan (kabul grubu)", "Dönem tahsilatı", "Güncel kalan alacak (kabul grubu)" };
            var sayilar = new Label[4];
            for (int i = 0; i < 4; i++)
            {
                kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
                var kart = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Soluk, RowCount = 2, ColumnCount = 1 };
                kart.RowStyles.Add(new RowStyle(SizeType.Percent, 40)); kart.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
                kart.Controls.Add(new Label { Text = adlar[i], Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Koyu }, 0, 0);
                sayilar[i] = new Label { Text = "—", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Koyu, Font = new Font("Segoe UI", 16, FontStyle.Bold) };
                kart.Controls.Add(sayilar[i], 0, 1); kartlar.Controls.Add(kart, i, 0);
            }
            panel.Controls.Add(kartlar, 0, 2);
            var secim = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            string[] raporlar = { "Genel servis durumu", "Finansal durum", "Aylık tahsilat", "Teknisyen iş yükü", "Güncel stok", "En çok kullanılan parçalar", "Garanti kararları", "Cihaz marka ve türleri", "Ortalama onarım süresi", "Müşteri servis ve borç raporu" };
            secim.Items.AddRange(raporlar); secim.SelectedIndex = 0;
            var aktar = Dugme("CSV Dışarı Aktar"); aktar.Dock = DockStyle.Fill; aktar.Enabled = false;
            var arac = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            arac.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75)); arac.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            arac.Controls.Add(secim, 0, 0); arac.Controls.Add(aktar, 1, 0); panel.Controls.Add(arac, 0, 3);
            var alan = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            alan.RowStyles.Add(new RowStyle(SizeType.Percent, 62)); alan.RowStyles.Add(new RowStyle(SizeType.Percent, 38));
            var tablo = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, EnableHeadersVisualStyles = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false };
            tablo.ColumnHeadersDefaultCellStyle.BackColor = Ada; tablo.ColumnHeadersDefaultCellStyle.ForeColor = Koyu;
            tablo.DefaultCellStyle.SelectionBackColor = Soluk; tablo.DefaultCellStyle.SelectionForeColor = Koyu; tablo.AlternatingRowsDefaultCellStyle.BackColor = Krem;
            tablo.DefaultCellStyle.NullValue = "Belirsiz";
            var grafik = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            alan.Controls.Add(tablo, 0, 0); alan.Controls.Add(grafik, 0, 1); panel.Controls.Add(alan, 0, 4);
            var bilgi = new Label { Dock = DockStyle.Fill, ForeColor = Koyu, TextAlign = ContentAlignment.MiddleLeft };
            panel.Controls.Add(bilgi, 0, 5);
            DataTable? veri = null; int grafikSutun = -1; int istek = 0; string sonRapor = ""; DateTime sonBas = bas.Value, sonBit = bit.Value;
            string[] sorgular = {
                @"SELECT Durum, COUNT(*) AS [Servis sayısı] FROM dbo.Servis_Kayitlari WHERE KabulTarihi BETWEEN @Bas AND @Bit GROUP BY Durum ORDER BY Durum",
                @"SELECT v.ServisID AS [Servis no], d.Musteri AS [Müşteri], v.IscilikUcreti AS [İşçilik], v.ParcaToplam AS [Parça bedeli], v.ToplamOnarimBedeli AS [Onarım bedeli], v.MusteriBorcu AS [Müşteri borcu], v.Odenen AS [Ödenen], v.KalanBorc AS [Kalan borç] FROM dbo.vw_ServisBorcDurumu v JOIN dbo.vw_ServisDetaylari d ON d.ServisID=v.ServisID WHERE d.KabulTarihi BETWEEN @Bas AND @Bit ORDER BY v.ServisID",
                @"SELECT CONVERT(char(7), OdemeTarihi, 120) AS [Ay], SUM(OdemeTutari) AS [Tahsilat], COUNT(*) AS [Ödeme sayısı] FROM dbo.Odemeler WHERE OdemeTarihi BETWEEN @Bas AND @Bit GROUP BY CONVERT(char(7), OdemeTarihi, 120) ORDER BY [Ay]",
                @"SELECT t.Ad+N' '+t.Soyad AS [Teknisyen], COUNT(s.ServisID) AS [Toplam], SUM(CASE WHEN s.Durum=N'Bekliyor' THEN 1 ELSE 0 END) AS [Bekleyen], SUM(CASE WHEN s.Durum=N'Onarımda' THEN 1 ELSE 0 END) AS [Onarımda], SUM(CASE WHEN s.Durum=N'Tamamlandı' THEN 1 ELSE 0 END) AS [Tamamlanan] FROM dbo.Teknisyenler t LEFT JOIN dbo.Servis_Kayitlari s ON s.TeknisyenID=t.TeknisyenID AND s.KabulTarihi BETWEEN @Bas AND @Bit GROUP BY t.TeknisyenID,t.Ad,t.Soyad ORDER BY [Toplam] DESC,t.TeknisyenID",
                @"SELECT p.ParcaAdi AS [Parça], p.StokMiktari AS [Stok], p.BirimFiyat AS [Birim fiyat], p.StokMiktari*p.BirimFiyat AS [Stok değeri], CASE WHEN p.StokMiktari=0 THEN N'Tükendi' WHEN k.ParcaID IS NOT NULL THEN N'Kritik' ELSE N'Normal' END AS [Durum] FROM dbo.Yedek_Parcalar p LEFT JOIN dbo.vw_KritikStok k ON k.ParcaID=p.ParcaID ORDER BY p.StokMiktari,p.ParcaID",
                @"SELECT p.ParcaAdi AS [Parça], SUM(CONVERT(bigint,sp.Adet)) AS [Kullanılan adet], SUM(sp.Tutar) AS [Toplam bedel] FROM dbo.Servis_Parcalari sp JOIN dbo.Yedek_Parcalar p ON p.ParcaID=sp.ParcaID JOIN dbo.Servis_Kayitlari s ON s.ServisID=sp.ServisID WHERE s.KabulTarihi BETWEEN @Bas AND @Bit GROUP BY p.ParcaID,p.ParcaAdi ORDER BY [Kullanılan adet] DESC,p.ParcaID",
                @"SELECT CASE WHEN GarantiKapsaminda=1 THEN N'Garanti kapsamında' WHEN GarantiKapsaminda=0 THEN N'Garanti dışında' ELSE N'Karar verilmedi' END AS [Garanti kararı], COUNT(*) AS [Servis sayısı] FROM dbo.Servis_Kayitlari WHERE KabulTarihi BETWEEN @Bas AND @Bit GROUP BY GarantiKapsaminda ORDER BY [Servis sayısı] DESC",
                @"SELECT c.Marka+N' / '+c.CihazTuru AS [Marka ve tür], COUNT(*) AS [Servis sayısı] FROM dbo.Servis_Kayitlari s JOIN dbo.Cihazlar c ON c.CihazID=s.CihazID WHERE s.KabulTarihi BETWEEN @Bas AND @Bit GROUP BY c.Marka,c.CihazTuru ORDER BY [Servis sayısı] DESC",
                @"SELECT c.CihazTuru AS [Cihaz türü], AVG(CAST(DATEDIFF(day,s.KabulTarihi,s.TeslimTarihi) AS decimal(18,2))) AS [Ortalama gün], COUNT(*) AS [Tamamlanan servis] FROM dbo.Servis_Kayitlari s JOIN dbo.Cihazlar c ON c.CihazID=s.CihazID WHERE s.Durum=N'Tamamlandı' AND s.TeslimTarihi IS NOT NULL AND s.KabulTarihi BETWEEN @Bas AND @Bit GROUP BY c.CihazTuru ORDER BY [Ortalama gün] DESC",
                @"SELECT m.Ad+N' '+m.Soyad AS [Müşteri], COUNT(s.ServisID) AS [Servis sayısı], SUM(v.MusteriBorcu) AS [Belirlenen borç], SUM(v.Odenen) AS [Ödenen], SUM(v.KalanBorc) AS [Kalan borç], SUM(CASE WHEN v.GarantiKapsaminda IS NULL THEN 1 ELSE 0 END) AS [Karar bekleyen] FROM dbo.Musteriler m JOIN dbo.Cihazlar c ON c.MusteriID=m.MusteriID JOIN dbo.Servis_Kayitlari s ON s.CihazID=c.CihazID JOIN dbo.vw_ServisBorcDurumu v ON v.ServisID=s.ServisID WHERE s.KabulTarihi BETWEEN @Bas AND @Bit GROUP BY m.MusteriID,m.Ad,m.Soyad ORDER BY [Servis sayısı] DESC,m.MusteriID"
            };
            grafik.Paint += (o, e) => {
                var g = e.Graphics; g.Clear(Color.White);
                using var font = new Font("Segoe UI", 10); using var f = new SolidBrush(Koyu); using var bar = new SolidBrush(Ada);
                if (veri == null || veri.Rows.Count == 0 || grafikSutun < 0) { g.DrawString("Grafik için veri bulunmuyor.", font, f, 10, 10); return; }
                int n = Math.Min(8, veri.Rows.Count); decimal max = 0;
                for (int i = 0; i < n; i++) if (veri.Rows[i][grafikSutun] != DBNull.Value) max = Math.Max(max, Convert.ToDecimal(veri.Rows[i][grafikSutun]));
                int h = Math.Max(1, (grafik.ClientSize.Height - 26) / n); int sol = Math.Min(200, grafik.ClientSize.Width / 3); int gen = Math.Max(0, grafik.ClientSize.Width - sol - 110);
                for (int i = 0; i < n; i++) { var r = veri.Rows[i]; decimal v = r[grafikSutun] == DBNull.Value ? 0 : Convert.ToDecimal(r[grafikSutun]); int y = 18 + i * h; string metin = Convert.ToString(r[0]) ?? ""; if (metin.Length > 25) metin = metin.Substring(0, 22) + "..."; g.DrawString(metin, font, f, 5, y); if (max > 0) g.FillRectangle(bar, sol, y, (float)(gen * (v / max)), Math.Max(1, h - 5)); g.DrawString(v.ToString("0.##"), font, f, sol + gen + 5, y); }
            };
            async Task Yukle()
            {
                int no = ++istek; aktar.Enabled = false;
                if (bas.Value.Date > bit.Value.Date) { MessageBox.Show(this, "Başlangıç tarihi bitiş tarihinden sonra olamaz."); return; }
                int idx = secim.SelectedIndex; if (idx < 0) return;
                DateTime b = bas.Value.Date, t = bit.Value.Date; bilgi.Text = "Rapor yükleniyor...";
                try
                {
                    var dt = await RaporSorgu(sorgular[idx], b, t);
                    var k = await RaporSorgu(@"SELECT COUNT(*) AS Toplam, COALESCE(SUM(CASE WHEN s.Durum=N'Tamamlandı' THEN 1 ELSE 0 END),0) AS Tamamlanan, (SELECT COALESCE(SUM(OdemeTutari),0) FROM dbo.Odemeler WHERE OdemeTarihi BETWEEN @Bas AND @Bit) AS Gelir, COALESCE(SUM(v.KalanBorc),0) AS Kalan FROM dbo.Servis_Kayitlari s JOIN dbo.vw_ServisBorcDurumu v ON v.ServisID=s.ServisID WHERE s.KabulTarihi BETWEEN @Bas AND @Bit", b, t);
                    if (panel.IsDisposed || no != istek) return;
                    veri = dt; tablo.DataSource = dt; grafikSutun = idx == 1 ? -1 : 1; grafik.Invalidate();
                    for (int i = 0; i < 4; i++) sayilar[i].Text = i < 2 ? Convert.ToString(k.Rows[0][i]) ?? "0" : Convert.ToDecimal(k.Rows[0][i]).ToString("N2") + " TL";
                    foreach (DataGridViewColumn c in tablo.Columns) if (dt.Columns[c.DataPropertyName].DataType == typeof(decimal)) c.DefaultCellStyle.Format = "N2";
                    sonRapor = raporlar[idx]; sonBas = b; sonBit = t; aktar.Enabled = true;
                    bilgi.Text = idx == 4 ? "Stok anlık durumdur; tarih filtresi stok tablosuna uygulanmaz." : idx == 2 ? "Tahsilat ödeme tarihine göre; diğer servis raporları kabul tarihine göre hesaplanır." : "Kabul tarihine göre seçilen servislerin güncel durumu. Grafik en fazla ilk 8 satırı gösterir.";
                }
                catch (Exception ex) { if (!panel.IsDisposed && no == istek) { veri = null; tablo.DataSource = null; grafik.Invalidate(); foreach (var l in sayilar) l.Text = "—"; bilgi.Text = "Rapor yüklenemedi."; MessageBox.Show(this, ex.Message, "Rapor hatası"); } }
            }
            aktar.Click += (o, e) => {
                if (veri == null) return;
                using var dlg = new SaveFileDialog { Filter = "CSV dosyası (*.csv)|*.csv", FileName = "Rapor_" + sonBas.ToString("yyyyMMdd") + "_" + sonBit.ToString("yyyyMMdd") + ".csv" };
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using var w = new StreamWriter(dlg.FileName, false, new UTF8Encoding(true));
                    string Hucre(object x) { string s = x == DBNull.Value ? "" : Convert.ToString(x, CultureInfo.GetCultureInfo("tr-TR")) ?? ""; if (x is string && s.Length > 0 && "=+-@\t\r\n".Contains(s[0])) s = "'" + s; return "\"" + s.Replace("\"", "\"\"") + "\""; }
                    var satir = new string[veri.Columns.Count]; for (int i = 0; i < satir.Length; i++) satir[i] = Hucre(veri.Columns[i].ColumnName); w.WriteLine(string.Join(";", satir));
                    foreach (DataRow r in veri.Rows) { for (int i = 0; i < satir.Length; i++) satir[i] = Hucre(r[i]); w.WriteLine(string.Join(";", satir)); }
                    MessageBox.Show(this, sonRapor + " dışarı aktarıldı.");
                }
                catch (Exception ex) { MessageBox.Show(this, ex.Message, "CSV hatası"); }
            };
            getir.Click += async (o, e) => await Yukle(); secim.SelectedIndexChanged += async (o, e) => await Yukle();
            bas.ValueChanged += (o, e) => { ++istek; aktar.Enabled = false; bilgi.Text = "Tarih değişti. Raporla butonuna basın."; };
            bit.ValueChanged += (o, e) => { ++istek; aktar.Enabled = false; bilgi.Text = "Tarih değişti. Raporla butonuna basın."; };
            icerik.Controls.Add(panel); _ = Yukle();
        }
    }
}
