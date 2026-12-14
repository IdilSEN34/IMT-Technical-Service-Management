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
        private async Task<DataTable> OdemeSorgu(string sql, Action<SqlParameterCollection>? param = null)
        {
            using var cn = Veritabani.BaglantiOlustur();
            await cn.OpenAsync();
            using var cmd = new SqlCommand(sql, cn) { CommandTimeout = 20 };
            param?.Invoke(cmd.Parameters);
            using var rd = await cmd.ExecuteReaderAsync();
            var dt = new DataTable(); dt.Load(rd); return dt;
        }

        private DataGridView OdemeTablo()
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

        private string OdemePara(object v) => v == DBNull.Value || v == null ? "Belirsiz" : Convert.ToDecimal(v).ToString("N2") + " TL";

        private void OdemeSayfasiOlustur()
        {
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Krem, Padding = new Padding(20), ColumnCount = 1, RowCount = 8 };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 120));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
            panel.Controls.Add(Etiket("Ödeme İşlemleri", 20, Koyu, true), 0, 0);
            var kartlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            string[] basliklar = { "Toplam müşteri borcu", "Toplam tahsilat", "Kalan alacak" };
            var sayilar = new Label[3];
            for (int i = 0; i < 3; i++)
            {
                kartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
                var kart = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Soluk, RowCount = 2, ColumnCount = 1 };
                kart.RowStyles.Add(new RowStyle(SizeType.Percent, 35)); kart.RowStyles.Add(new RowStyle(SizeType.Percent, 65));
                kart.Controls.Add(new Label { Text = basliklar[i], Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Koyu }, 0, 0);
                sayilar[i] = new Label { Text = "—", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Koyu, Font = new Font("Segoe UI", 16, FontStyle.Bold) };
                kart.Controls.Add(sayilar[i], 0, 1); kartlar.Controls.Add(kart, i, 0);
            }
            panel.Controls.Add(kartlar, 0, 1);
            var arama = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            arama.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); arama.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220)); arama.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
            var txt = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Servis no, müşteri veya seri no ara...", MaxLength = 100, Font = new Font("Segoe UI", 12) };
            var filtre = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            filtre.Items.AddRange(new object[] { "Tümü", "Borçlu", "Borcu kapalı", "Garanti kapsamında", "Garanti kararı bekliyor" }); filtre.SelectedIndex = 0;
            var yenile = Dugme("Yenile"); arama.Controls.Add(txt, 0, 0); arama.Controls.Add(filtre, 1, 0); arama.Controls.Add(yenile, 2, 0); panel.Controls.Add(arama, 0, 2);
            var servis = OdemeTablo(); var odemeler = OdemeTablo(); panel.Controls.Add(servis, 0, 3);
            var detay = new Label { Dock = DockStyle.Fill, ForeColor = Koyu, BackColor = Soluk, Padding = new Padding(10), Font = new Font("Segoe UI", 11), Text = "Servis seçiniz.", TextAlign = ContentAlignment.MiddleLeft };
            panel.Controls.Add(detay, 0, 4); panel.Controls.Add(Etiket("Ödeme Geçmişi", 14, Koyu, true), 0, 5); panel.Controls.Add(odemeler, 0, 6);
            var butonlar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
            var yeni = Dugme("Yeni Ödeme Al"); var duzenle = Dugme("Ödemeyi Düzenle"); var sil = Dugme("Ödemeyi Sil"); sil.BackColor = Color.IndianRed;
            for (int i = 0; i < 3; i++) butonlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
            butonlar.Controls.Add(yeni, 0, 0); butonlar.Controls.Add(duzenle, 1, 0); butonlar.Controls.Add(sil, 2, 0); panel.Controls.Add(butonlar, 0, 7);
            bool yukleniyor = false, islem = false, detayYukleniyor = false; int listeSurum = 0, detaySurum = 0;
            int Secili(DataGridView g, string kolon) => g.CurrentRow?.DataBoundItem is DataRowView r ? Convert.ToInt32(r[kolon]) : 0;
            void ButonDurumu()
            {
                var r = servis.CurrentRow?.DataBoundItem as DataRowView;
                bool uygun = !islem && !yukleniyor && !detayYukleniyor && r != null;
                yeni.Enabled = uygun && r!["GarantiKapsaminda"] != DBNull.Value && !Convert.ToBoolean(r["GarantiKapsaminda"]) && r["KalanBorc"] != DBNull.Value && Convert.ToDecimal(r["KalanBorc"]) > 0;
                duzenle.Enabled = sil.Enabled = uygun && Secili(odemeler, "OdemeID") > 0;
            }
            void Bicim(DataGridView g)
            {
                foreach (DataGridViewColumn c in g.Columns) { c.SortMode = DataGridViewColumnSortMode.NotSortable; if (c.ValueType == typeof(decimal)) { c.DefaultCellStyle.Format = "N2"; c.DefaultCellStyle.NullValue = "Belirsiz"; } if (c.ValueType == typeof(DateTime)) c.DefaultCellStyle.Format = "dd.MM.yyyy"; }
            }
            async Task DetayGetir(int tercih = 0)
            {
                int surum = ++detaySurum, id = Secili(servis, "ServisID");
                detayYukleniyor = true; odemeler.DataSource = null; detay.Text = "Servis seçiniz."; ButonDurumu();
                if (id == 0 || panel.IsDisposed) { detayYukleniyor = false; ButonDurumu(); return; }
                try
                {
                    var dt = await OdemeSorgu("SELECT OdemeID,OdemeTarihi,OdemeTuru,OdemeTutari FROM dbo.Odemeler WHERE ServisID=@ID ORDER BY OdemeID", p => p.Add("@ID", SqlDbType.Int).Value = id);
                    if (panel.IsDisposed || surum != detaySurum || id != Secili(servis, "ServisID")) return;
                    odemeler.DataSource = dt; Bicim(odemeler);
                    odemeler.Columns["OdemeID"].HeaderText = "Ödeme No"; odemeler.Columns["OdemeTarihi"].HeaderText = "Tarih"; odemeler.Columns["OdemeTuru"].HeaderText = "Ödeme Türü"; odemeler.Columns["OdemeTutari"].HeaderText = "Tutar (TL)";
                    if (tercih > 0) foreach (DataGridViewRow rr in odemeler.Rows) if (Convert.ToInt32(rr.Cells["OdemeID"].Value) == tercih) { odemeler.CurrentCell = rr.Cells[0]; break; }
                    if (servis.CurrentRow?.DataBoundItem is DataRowView r)
                        detay.Text = $"Servis {id}   |   İşçilik: {OdemePara(r["IscilikUcreti"])}   |   Parça: {OdemePara(r["ParcaToplam"])}   |   Toplam: {OdemePara(r["ToplamOnarimBedeli"])}\nMüşteri borcu: {OdemePara(r["MusteriBorcu"])}   |   Ödenen: {OdemePara(r["Odenen"])}   |   Kalan: {OdemePara(r["KalanBorc"])}";
                }
                catch (Exception ex) { if (!panel.IsDisposed && surum == detaySurum) MessageBox.Show(this, ex.Message, "Ödeme geçmişi hatası"); }
                finally { if (!panel.IsDisposed && surum == detaySurum) { detayYukleniyor = false; ButonDurumu(); } }
            }
            async Task Listele(int tercih = 0, int odemeTercih = 0)
            {
                int surum = ++listeSurum; ++detaySurum; if (tercih == 0) tercih = Secili(servis, "ServisID");
                yukleniyor = true; ButonDurumu(); string q = txt.Text.Trim(); int f = filtre.SelectedIndex;
                try
                {
                    var dt = await OdemeSorgu(@"SELECT v.ServisID,m.Ad+N' '+m.Soyad AS Musteri,c.Marka+N' '+c.Model AS Cihaz,c.SeriNo,s.Durum,
 v.GarantiKapsaminda,CASE WHEN v.GarantiKapsaminda=1 THEN N'Garanti kapsamında' WHEN v.GarantiKapsaminda=0 THEN N'Garanti dışında' ELSE N'Karar bekliyor' END AS Garanti,
 v.IscilikUcreti,v.ParcaToplam,v.ToplamOnarimBedeli,v.MusteriBorcu,v.Odenen,v.KalanBorc
 FROM dbo.vw_ServisBorcDurumu v JOIN dbo.Servis_Kayitlari s ON s.ServisID=v.ServisID JOIN dbo.Cihazlar c ON c.CihazID=s.CihazID JOIN dbo.Musteriler m ON m.MusteriID=c.MusteriID
 WHERE (CONVERT(nvarchar(20),v.ServisID) LIKE @Q OR m.Ad+N' '+m.Soyad LIKE @Q OR c.SeriNo LIKE @Q)
 AND (@F=0 OR (@F=1 AND v.KalanBorc>0) OR (@F=2 AND v.GarantiKapsaminda=0 AND v.KalanBorc=0) OR (@F=3 AND v.GarantiKapsaminda=1) OR (@F=4 AND v.GarantiKapsaminda IS NULL)) ORDER BY v.ServisID", p => { p.Add("@Q", SqlDbType.NVarChar, 102).Value = "%" + q + "%"; p.Add("@F", SqlDbType.Int).Value = f; });
                    var toplam = await OdemeSorgu("SELECT COALESCE(SUM(MusteriBorcu),0),COALESCE(SUM(Odenen),0),COALESCE(SUM(KalanBorc),0) FROM dbo.vw_ServisBorcDurumu");
                    if (panel.IsDisposed || surum != listeSurum) return;
                    servis.DataSource = dt; Bicim(servis);
                    foreach (string k in new[] { "GarantiKapsaminda", "IscilikUcreti", "ParcaToplam", "ToplamOnarimBedeli" }) servis.Columns[k].Visible = false;
                    servis.Columns["ServisID"].HeaderText = "Servis No"; servis.Columns["Musteri"].HeaderText = "Müşteri"; servis.Columns["SeriNo"].HeaderText = "Seri No"; servis.Columns["MusteriBorcu"].HeaderText = "Borç (TL)"; servis.Columns["Odenen"].HeaderText = "Ödenen (TL)"; servis.Columns["KalanBorc"].HeaderText = "Kalan (TL)";
                    if (tercih > 0) foreach (DataGridViewRow rr in servis.Rows) if (Convert.ToInt32(rr.Cells["ServisID"].Value) == tercih) { servis.CurrentCell = rr.Cells[0]; break; }
                    for (int i = 0; i < 3; i++) sayilar[i].Text = OdemePara(toplam.Rows[0][i]);
                    yukleniyor = false; await DetayGetir(odemeTercih);
                }
                catch (Exception ex) { if (!panel.IsDisposed && surum == listeSurum) MessageBox.Show(this, ex.Message, "Ödeme listesi hatası"); }
                finally { if (!panel.IsDisposed && surum == listeSurum) { yukleniyor = false; ButonDurumu(); } }
            }
            servis.SelectionChanged += async (s, e) => { if (!yukleniyor && !panel.IsDisposed) await DetayGetir(); };
            odemeler.SelectionChanged += (s, e) => ButonDurumu();
            txt.TextChanged += async (s, e) => await Listele(); filtre.SelectedIndexChanged += async (s, e) => await Listele(); yenile.Click += async (s, e) => await Listele();
            async Task FormAc(bool edit)
            {
                int sid = Secili(servis, "ServisID"), oid = edit ? Secili(odemeler, "OdemeID") : 0;
                if (islem || sid == 0 || (edit && oid == 0)) return;
                islem = true; ButonDurumu();
                try { int sonuc = OdemeKayitFormu(sid, oid); if (sonuc > 0 && !panel.IsDisposed) await Listele(sid, sonuc); }
                finally { islem = false; if (!panel.IsDisposed) ButonDurumu(); }
            }
            yeni.Click += async (s, e) => await FormAc(false); duzenle.Click += async (s, e) => await FormAc(true);
            sil.Click += async (s, e) =>
            {
                int sid = Secili(servis, "ServisID"), oid = Secili(odemeler, "OdemeID"); if (islem || sid == 0 || oid == 0) return;
                if (MessageBox.Show(this, "Ödeme kaydı silinsin mi? Kalan borç yeniden hesaplanacak.", "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                islem = true; ButonDurumu();
                try { var dt = await OdemeSorgu("DECLARE @Silinen TABLE(ID int); DELETE FROM dbo.Odemeler OUTPUT DELETED.OdemeID INTO @Silinen WHERE OdemeID=@OID AND ServisID=@SID; SELECT ID FROM @Silinen;", p => { p.Add("@OID", SqlDbType.Int).Value = oid; p.Add("@SID", SqlDbType.Int).Value = sid; }); if (dt.Rows.Count != 1) MessageBox.Show(this, "Ödeme bulunamadı."); if (!panel.IsDisposed) await Listele(sid); }
                catch (Exception ex) { MessageBox.Show(this, ex.Message, "Silme hatası"); }
                finally { islem = false; if (!panel.IsDisposed) ButonDurumu(); }
            };
            icerik.Controls.Add(panel); ButonDurumu(); _ = Listele();
        }

        private int OdemeKayitFormu(int servisID, int odemeID)
        {
            int sonuc = 0; bool hazir = false, yaziliyor = false; decimal limit = 0; DateTime kabul = DateTime.Today;
            using var pencere = new Form { Text = odemeID == 0 ? "Yeni Ödeme Al" : "Ödemeyi Düzenle", StartPosition = FormStartPosition.CenterParent, ClientSize = new Size(600, 410), BackColor = Krem, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
            var form = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 2, RowCount = 6 };
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35)); form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
            foreach (int h in new[] { 48, 72, 52, 52, 52, 60 }) form.RowStyles.Add(new RowStyle(SizeType.Absolute, h));
            var baslik = Etiket(pencere.Text, 18, Koyu, true); form.Controls.Add(baslik, 0, 0); form.SetColumnSpan(baslik, 2);
            var bilgi = new Label { Dock = DockStyle.Fill, ForeColor = Koyu, Text = "Yükleniyor...", TextAlign = ContentAlignment.MiddleLeft }; form.Controls.Add(bilgi, 0, 1); form.SetColumnSpan(bilgi, 2);
            var tutar = new TextBox { Dock = DockStyle.Fill, MaxLength = 30 };
            var tarih = new DateTimePicker { Dock = DockStyle.Fill, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            var tur = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList }; tur.Items.AddRange(new object[] { "Nakit", "Kart", "Havale/EFT" }); tur.SelectedIndex = 0;
            form.Controls.Add(Etiket("Ödeme tutarı (TL)", 11, Koyu), 0, 2); form.Controls.Add(tutar, 1, 2);
            form.Controls.Add(Etiket("Ödeme tarihi", 11, Koyu), 0, 3); form.Controls.Add(tarih, 1, 3);
            form.Controls.Add(Etiket("Ödeme türü", 11, Koyu), 0, 4); form.Controls.Add(tur, 1, 4);
            var kaydet = Dugme("Kaydet"); var vazgec = Dugme("Vazgeç"); vazgec.DialogResult = DialogResult.Cancel; kaydet.Enabled = false;
            form.Controls.Add(vazgec, 0, 5); form.Controls.Add(kaydet, 1, 5); pencere.Controls.Add(form); pencere.AcceptButton = kaydet; pencere.CancelButton = vazgec;
            pencere.FormClosing += (s, e) => { if (yaziliyor) e.Cancel = true; };
            pencere.Shown += async (s, e) =>
            {
                try
                {
                    var dt = await OdemeSorgu(@"SELECT s.KabulTarihi,v.GarantiKapsaminda,v.KalanBorc,o.OdemeTutari,o.OdemeTarihi,o.OdemeTuru FROM dbo.Servis_Kayitlari s JOIN dbo.vw_ServisBorcDurumu v ON v.ServisID=s.ServisID LEFT JOIN dbo.Odemeler o ON o.ServisID=s.ServisID AND o.OdemeID=@OID WHERE s.ServisID=@SID", p => { p.Add("@SID", SqlDbType.Int).Value = servisID; p.Add("@OID", SqlDbType.Int).Value = odemeID; });
                    if (pencere.IsDisposed) return;
                    if (dt.Rows.Count != 1) { MessageBox.Show(pencere, "Servis bulunamadı."); pencere.Close(); return; }
                    var r = dt.Rows[0];
                    if (r[1] == DBNull.Value || Convert.ToBoolean(r[1]) || r[2] == DBNull.Value || (odemeID != 0 && r[3] == DBNull.Value)) { MessageBox.Show(pencere, "Garanti kararı veya ödeme kaydı bu işleme uygun değil."); pencere.Close(); return; }
                    kabul = Convert.ToDateTime(r[0]).Date; limit = Convert.ToDecimal(r[2]);
                    if (odemeID != 0) { limit += Convert.ToDecimal(r[3]); tutar.Text = Convert.ToDecimal(r[3]).ToString("0.00"); tarih.Value = Convert.ToDateTime(r[4]); string eski = Convert.ToString(r[5]) ?? ""; if (!tur.Items.Contains(eski)) tur.Items.Add(eski); tur.SelectedItem = eski; }
                    if (limit <= 0 || kabul > DateTime.Today) { MessageBox.Show(pencere, "Ödeme alınabilecek borç veya geçerli kabul tarihi yok."); pencere.Close(); return; }
                    bilgi.Text = $"Servis No: {servisID}\nBu işlem için en fazla: {OdemePara(limit)}"; hazir = true; kaydet.Enabled = true; tutar.Focus();
                }
                catch (Exception ex) { if (!pencere.IsDisposed) { MessageBox.Show(pencere, ex.Message, "Yükleme hatası"); pencere.Close(); } }
            };
            kaydet.Click += async (s, e) =>
            {
                if (!hazir || yaziliyor) return;
                void Uyar(string mesaj, Control kutu) { MessageBox.Show(pencere, mesaj, "Geçersiz giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning); kutu.Focus(); }
                if (!decimal.TryParse(tutar.Text.Trim(), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.CurrentCulture, out decimal bedel) || bedel <= 0 || bedel > 99999999.99m || decimal.Round(bedel, 2) != bedel) { Uyar("Tutar pozitif olmalı ve en fazla iki ondalık basamak içermeli.", tutar); return; }
                if (bedel > limit) { Uyar("Ödeme tutarı izin verilen borcu aşamaz.", tutar); return; }
                if (tarih.Value.Date < kabul || tarih.Value.Date > DateTime.Today) { Uyar("Ödeme tarihi kabul tarihi ile bugün arasında olmalı.", tarih); return; }
                if (tur.SelectedItem == null) { Uyar("Ödeme türünü seçiniz.", tur); return; }
                yaziliyor = true; kaydet.Enabled = vazgec.Enabled = false;
                try
                {
                    using var cn = Veritabani.BaglantiOlustur(); await cn.OpenAsync(); using var tx = cn.BeginTransaction(IsolationLevel.Serializable);
                    try
                    {
                        using var cmd = new SqlCommand(@"DECLARE @Kabul date,@Garanti bit,@Borc decimal(38,2),@Eski decimal(10,2)=0;
SELECT @Kabul=KabulTarihi,@Garanti=GarantiKapsaminda FROM dbo.Servis_Kayitlari WITH(UPDLOCK,HOLDLOCK) WHERE ServisID=@SID;
IF @Kabul IS NULL OR @Garanti IS NULL OR @Garanti<>0 THROW 51000,N'Garanti kararı ödeme almaya uygun değil.',1;
IF @Tarih<@Kabul OR @Tarih>CONVERT(date,GETDATE()) THROW 51000,N'Ödeme tarihi geçersiz.',1;
IF @OID<>0 BEGIN SELECT @Eski=OdemeTutari FROM dbo.Odemeler WITH(UPDLOCK,HOLDLOCK) WHERE OdemeID=@OID AND ServisID=@SID; IF @@ROWCOUNT=0 THROW 51000,N'Ödeme bulunamadı.',1; END;
SELECT @Borc=KalanBorc FROM dbo.vw_ServisBorcDurumu WHERE ServisID=@SID;
IF @Borc IS NULL OR @Tutar<=0 OR @Tutar>@Borc+@Eski THROW 51000,N'Ödeme kalan borcu aşamaz.',1;
DECLARE @Sonuc TABLE(ID int);
IF @OID=0 INSERT INTO dbo.Odemeler(ServisID,OdemeTarihi,OdemeTutari,OdemeTuru) OUTPUT INSERTED.OdemeID INTO @Sonuc VALUES(@SID,@Tarih,@Tutar,@Tur);
ELSE UPDATE dbo.Odemeler SET OdemeTarihi=@Tarih,OdemeTutari=@Tutar,OdemeTuru=@Tur OUTPUT INSERTED.OdemeID INTO @Sonuc WHERE OdemeID=@OID AND ServisID=@SID;
SELECT ID FROM @Sonuc;", cn, tx) { CommandTimeout = 20 };
                        cmd.Parameters.Add("@SID", SqlDbType.Int).Value = servisID; cmd.Parameters.Add("@OID", SqlDbType.Int).Value = odemeID; cmd.Parameters.Add("@Tarih", SqlDbType.Date).Value = tarih.Value.Date;
                        var p = cmd.Parameters.Add("@Tutar", SqlDbType.Decimal); p.Precision = 10; p.Scale = 2; p.Value = bedel; cmd.Parameters.Add("@Tur", SqlDbType.NVarChar, 30).Value = tur.SelectedItem.ToString();
                        int id = Convert.ToInt32(await cmd.ExecuteScalarAsync()); if (id <= 0) throw new InvalidOperationException("Ödeme kaydedilemedi."); tx.Commit(); sonuc = id;
                    }
                    catch { if (tx.Connection != null) try { tx.Rollback(); } catch { } throw; }
                    yaziliyor = false; pencere.DialogResult = DialogResult.OK; pencere.Close();
                }
                catch (Exception ex) { MessageBox.Show(pencere, "Ödeme kaydedilemedi: " + ex.Message, "Kayıt hatası"); }
                finally { yaziliyor = false; if (!pencere.IsDisposed) { kaydet.Enabled = hazir; vazgec.Enabled = true; } }
            };
            pencere.ShowDialog(this); return sonuc;
        }
    }
}
