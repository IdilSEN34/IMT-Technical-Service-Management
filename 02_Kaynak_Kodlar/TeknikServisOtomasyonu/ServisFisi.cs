using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace TeknikServisOtomasyonu
{
    public partial class Form1
    {
        private async Task ServisFisiAc(int id, bool teslim)
        {
            if (id <= 0) { MessageBox.Show(this, "Bir servis seçiniz."); return; }
            try
            {
                string sayfa = teslim ? "Onarım Yönetimi" : "Servis Kabul";
                if (formOturumID != Oturum.KullaniciID || !Yetkilendirme.SayfaYetkisi(sayfa))
                    throw new UnauthorizedAccessException("Fiş görüntüleme yetkiniz yok.");
                int? kapsam = Oturum.Rol == "Teknisyen" ? Oturum.TeknisyenID : null;
                if (Oturum.Rol == "Teknisyen" && !kapsam.HasValue) throw new UnauthorizedAccessException();
                var satirlar = new List<string>();
                using (var cn = Veritabani.BaglantiOlustur())
                {
                    await cn.OpenAsync();
                    using var tr = cn.BeginTransaction(IsolationLevel.Serializable);
                    using (var cmd = new SqlCommand(@"SELECT s.*, m.Ad+N' '+m.Soyad AS Musteri, c.Marka+N' '+c.Model AS Cihaz, c.CihazTuru,c.SeriNo,t.Ad+N' '+t.Soyad AS Teknisyen,
 b.ParcaToplam,b.ToplamOnarimBedeli,b.MusteriBorcu,b.Odenen,b.KalanBorc
 FROM dbo.Servis_Kayitlari s JOIN dbo.Cihazlar c ON c.CihazID=s.CihazID
 JOIN dbo.Musteriler m ON m.MusteriID=c.MusteriID JOIN dbo.Teknisyenler t ON t.TeknisyenID=s.TeknisyenID
 LEFT JOIN dbo.vw_ServisBorcDurumu b ON b.ServisID=s.ServisID
 WHERE s.ServisID=@ID AND (@Kapsam IS NULL OR s.TeknisyenID=@Kapsam)", cn, tr))
                    {
                        cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                        cmd.Parameters.Add("@Kapsam", SqlDbType.Int).Value = (object?)kapsam ?? DBNull.Value;
                        using var r = await cmd.ExecuteReaderAsync();
                        if (!await r.ReadAsync()) throw new InvalidOperationException("Servis bulunamadı veya erişim yetkiniz yok.");
                        if (teslim && (Convert.ToString(r["Durum"]) != "Tamamlandı" || r["TeslimTarihi"] == DBNull.Value))
                            throw new InvalidOperationException("Teslim fişi yalnızca tamamlanan servisler için oluşturulur.");
                        string Metin(string k) => r[k] == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(r[k])) ? "Belirtilmedi" : Convert.ToString(r[k])!;
                        string Tarih(string k) => r[k] == DBNull.Value ? "Belirtilmedi" : Convert.ToDateTime(r[k]).ToString("dd.MM.yyyy");
                        string Para(string k) => r[k] == DBNull.Value ? "Belirsiz" : Convert.ToDecimal(r[k]).ToString("N2") + " TL";
                        satirlar.Add("Servis No: " + id);
                        satirlar.Add("Müşteri: " + Metin("Musteri"));
                        satirlar.Add("Cihaz: " + Metin("CihazTuru") + " / " + Metin("Cihaz"));
                        satirlar.Add("Seri No: " + Metin("SeriNo"));
                        satirlar.Add("Teknisyen: " + Metin("Teknisyen"));
                        satirlar.Add("Kabul tarihi: " + Tarih("KabulTarihi"));
                        satirlar.Add("Arıza: " + Metin("ArizaAciklamasi"));
                        if (!teslim)
                        {
                            satirlar.Add("Fiziksel durum: " + Metin("FizikselDurum"));
                            satirlar.Add("Aksesuarlar: " + Metin("TeslimAlinanAksesuarlar"));
                            satirlar.Add("Müşteri notu: " + Metin("MusteriNotu"));
                            satirlar.Add("Öncelik: " + Metin("Oncelik"));
                            satirlar.Add("Tahmini teslim: " + Tarih("TahminiTeslimTarihi"));
                        }
                        else
                        {
                            satirlar.Add("Teslim tarihi: " + Tarih("TeslimTarihi"));
                            satirlar.Add("Onarım: " + Metin("OnarimAciklamasi"));
                            satirlar.Add("Garanti: " + (r["GarantiKapsaminda"] == DBNull.Value ? "Karar bekliyor" : Convert.ToBoolean(r["GarantiKapsaminda"]) ? "Garanti kapsamında" : "Garanti dışında"));
                            satirlar.Add("İşçilik: " + Para("IscilikUcreti"));
                            satirlar.Add("Parça bedeli: " + Para("ParcaToplam"));
                            satirlar.Add("Toplam onarım bedeli: " + Para("ToplamOnarimBedeli"));
                            satirlar.Add("Müşteri borcu: " + Para("MusteriBorcu"));
                            satirlar.Add("Ödenen: " + Para("Odenen"));
                            satirlar.Add("Güncel kalan borç: " + Para("KalanBorc"));
                        }
                    }
                    if (teslim)
                    {
                        satirlar.Add("KULLANILAN PARÇALAR");
                        using var cmd = new SqlCommand(@"SELECT y.ParcaAdi,p.Adet,p.BirimFiyat,p.Tutar FROM dbo.Servis_Parcalari p JOIN dbo.Yedek_Parcalar y ON y.ParcaID=p.ParcaID WHERE p.ServisID=@ID ORDER BY p.ParcaID", cn, tr);
                        cmd.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                        using var r = await cmd.ExecuteReaderAsync();
                        bool varMi = false;
                        while (await r.ReadAsync()) { varMi = true; satirlar.Add($"{r[0]} | {r[1]} adet x {Convert.ToDecimal(r[2]):N2} TL = {Convert.ToDecimal(r[3]):N2} TL"); }
                        if (!varMi) satirlar.Add("Parça kullanılmadı.");
                    }
                    tr.Commit();
                }
                if (IsDisposed || Disposing || formOturumID != Oturum.KullaniciID) return;
                satirlar.Add("Fiş oluşturma: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                satirlar.Add("Düzenleyen: " + Oturum.AdSoyad);
                satirlar.Add(" ");
                satirlar.Add("Müşteri imzası: __________________");
                satirlar.Add("Yetkili imzası: __________________");
                FisOnizleme(id, teslim, satirlar);
            }
            catch (Exception ex) { if (!IsDisposed && !Disposing) MessageBox.Show(this, ex.Message, "Servis fişi", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void FisOnizleme(int id, bool teslim, List<string> satirlar)
        {
            string baslikMetni = teslim ? "SERVİS TESLİM FİŞİ" : "SERVİS KABUL FİŞİ";
            using var belge = new PrintDocument();
            belge.DocumentName = (teslim ? "Teslim_" : "Kabul_") + id;
            belge.DefaultPageSettings.Margins = new Margins(55, 55, 50, 50);
            using var yazi = new Font("Segoe UI", 11);
            using var baslikFont = new Font("Segoe UI", 19, FontStyle.Bold);
            using var altFont = new Font("Segoe UI", 13, FontStyle.Bold);
            using var firca = new SolidBrush(Color.FromArgb(64, 83, 58));
            using var format = new StringFormat(StringFormat.GenericDefault);
            string kalan = string.Join("\n\n", satirlar); int sayfaNo = 0;
            belge.BeginPrint += (_, _) => { kalan = string.Join("\n\n", satirlar); sayfaNo = 0; };
            belge.PrintPage += (_, e) =>
            {
                var g = e.Graphics!; var a = e.MarginBounds; sayfaNo++;
                g.DrawString("İMT TEKNİK SERVİS", baslikFont, firca, a.Left, a.Top);
                g.DrawString(baslikMetni + "  |  " + id, altFont, firca, a.Left, a.Top + 38);
                g.DrawLine(Pens.DarkGray, a.Left, a.Top + 66, a.Right, a.Top + 66);
                var alan = new RectangleF(a.Left, a.Top + 82, a.Width, a.Height - 115);
                g.MeasureString(kalan, yazi, alan.Size, format, out int karakter, out int _);
                if (karakter <= 0 && kalan.Length > 0) throw new InvalidOperationException("Yazdırma alanı çok küçük.");
                if (karakter > 0) { g.DrawString(kalan.Substring(0, karakter), yazi, Brushes.Black, alan, format); kalan = kalan.Substring(karakter); }
                g.DrawString("Sayfa " + sayfaNo, yazi, firca, a.Left, a.Bottom - 20);
                e.HasMorePages = kalan.Length > 0;
            };
            using var pencere = new Form { Text = baslikMetni, Width = 900, Height = 750, StartPosition = FormStartPosition.CenterParent, BackColor = Krem };
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            var onizleme = new PrintPreviewControl { Dock = DockStyle.Fill, Document = belge, AutoZoom = true };
            var yazdir = Dugme("Yazdır / PDF Olarak Kaydet");
            yazdir.Click += (_, _) => { try { using var dialog = new PrintDialog { Document = belge, UseEXDialog = true }; if (dialog.ShowDialog(pencere) == DialogResult.OK) belge.Print(); } catch (Exception ex) { MessageBox.Show(pencere, ex.Message, "Yazdırma hatası"); } };
            panel.Controls.Add(onizleme, 0, 0); panel.Controls.Add(yazdir, 0, 1); pencere.Controls.Add(panel); pencere.ShowDialog(this);
        }
    }
}
