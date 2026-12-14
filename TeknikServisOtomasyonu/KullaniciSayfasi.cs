using System;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TeknikServisOtomasyonu
{
    public partial class Form1
    {
        private DataTable KullaniciSorgu(string sql, Action<SqlParameterCollection>? param = null)
        {
            Yetkilendirme.YoneticiGerekli();
            using var cn = Veritabani.BaglantiOlustur(); cn.Open();
            using var cmd = new SqlCommand(sql, cn); cmd.CommandTimeout = 15; param?.Invoke(cmd.Parameters);
            using var da = new SqlDataAdapter(cmd); var dt = new DataTable(); da.Fill(dt); return dt;
        }
        private void KullaniciYaz(string sql, Action<SqlParameterCollection> param)
        {
            Yetkilendirme.YoneticiGerekli();
            using var cn = Veritabani.BaglantiOlustur(); cn.Open();
            using var tr = cn.BeginTransaction(IsolationLevel.Serializable);
            using var cmd = new SqlCommand(sql, cn, tr); cmd.CommandTimeout = 15; param(cmd.Parameters);
            cmd.Parameters.Add("@Oturum", SqlDbType.Int).Value = Oturum.KullaniciID;
            using var kontrol = new SqlCommand("SELECT COUNT(*) FROM dbo.Kullanicilar k JOIN dbo.Roller r ON r.RolID=k.RolID WHERE k.KullaniciID=@id AND k.AktifMi=1 AND r.RolAdi=N'Yönetici'", cn, tr);
            kontrol.Parameters.Add("@id", SqlDbType.Int).Value = Oturum.KullaniciID;
            if (Convert.ToInt32(kontrol.ExecuteScalar()) != 1) throw new UnauthorizedAccessException("Yönetici yetkisi artık geçerli değil.");
            cmd.ExecuteNonQuery(); tr.Commit();
        }
        private DataGridView KullaniciTablo()
        {
            var g = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, MultiSelect = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, EnableHeadersVisualStyles = false };
            g.ColumnHeadersDefaultCellStyle.BackColor = Ada; g.ColumnHeadersDefaultCellStyle.ForeColor = Koyu; g.DefaultCellStyle.SelectionBackColor = Soluk; g.DefaultCellStyle.SelectionForeColor = Koyu; return g;
        }
        private void KullaniciSayfasiOlustur()
        {
            Yetkilendirme.YoneticiGerekli();
            var p = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(12), BackColor = Krem };
            p.RowStyles.Add(new RowStyle(SizeType.Absolute, 44)); p.RowStyles.Add(new RowStyle(SizeType.Absolute, 45)); p.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); p.RowStyles.Add(new RowStyle(SizeType.Absolute, 55)); p.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            p.Controls.Add(Etiket("Kullanıcı Yönetimi", 20, Koyu, true), 0, 0);
            var ara = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Kullanıcı adı, ad, soyad veya rol ara...", MaxLength = 100 };
            p.Controls.Add(ara, 0, 1); var g = KullaniciTablo(); p.Controls.Add(g, 0, 2);
            var bar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 1 };
            for (int i = 0; i < 5; i++) bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
            var yeni = Dugme("Yeni Kullanıcı"); var duzen = Dugme("Düzenle"); var sifre = Dugme("Şifre Sıfırla"); var aktif = Dugme("Aktif / Pasif"); var log = Dugme("Giriş Geçmişi");
            bar.Controls.Add(yeni, 0, 0); bar.Controls.Add(duzen, 1, 0); bar.Controls.Add(sifre, 2, 0); bar.Controls.Add(aktif, 3, 0); bar.Controls.Add(log, 4, 0); p.Controls.Add(bar, 0, 3);
            p.Controls.Add(Etiket("Oturum: " + Oturum.AdSoyad + " | " + Oturum.Rol, 10, Koyu), 0, 4); icerik.Controls.Add(p);
            int ID() => g.CurrentRow?.DataBoundItem is DataRowView r ? Convert.ToInt32(r["KullaniciID"]) : 0;
            void Liste(int sec = 0) { var dt = KullaniciSorgu("SELECT KullaniciID,KullaniciAdi AS [Kullanıcı Adı],Ad,Soyad,RolAdi AS Rol,HesapDurumu AS Durum,SonGirisTarihi AS [Son Giriş] FROM dbo.vw_KullaniciDetaylari WHERE KullaniciAdi LIKE @a OR Ad+N' '+Soyad LIKE @a OR RolAdi LIKE @a ORDER BY KullaniciID", q => q.Add("@a", SqlDbType.NVarChar, 102).Value = "%" + ara.Text.Trim() + "%"); g.DataSource = dt; foreach (DataGridViewColumn c in g.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable; foreach (DataGridViewRow r in g.Rows) if (Convert.ToInt32(r.Cells["KullaniciID"].Value) == sec) { g.CurrentCell = r.Cells[0]; r.Selected = true; break; } }
            void Islem(Action a) { try { a(); } catch (Exception ex) { MessageBox.Show(this, ex.Message, "İşlem hatası"); } }
            int Sec() { int id = ID(); if (id == 0) throw new InvalidOperationException("Kullanıcı seçiniz."); return id; }
            ara.TextChanged += (s, e) => Islem(() => Liste()); yeni.Click += (s, e) => Islem(() => { int id = KullaniciFormu(0, false); if (id > 0) Liste(id); });
            duzen.Click += (s, e) => Islem(() => { int id = Sec(); if (KullaniciFormu(id, false) > 0) Liste(id); });
            sifre.Click += (s, e) => Islem(() => { int id = Sec(); if (KullaniciFormu(id, true) > 0) Liste(id); });
            aktif.Click += (s, e) => Islem(() => { int id = Sec(); if (id == Oturum.KullaniciID) throw new InvalidOperationException("Kendi hesabınızı pasifleştiremezsiniz."); if (MessageBox.Show(this, "Hesap durumu değiştirilsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return; KullaniciYaz("UPDATE dbo.Kullanicilar SET AktifMi=1-AktifMi WHERE KullaniciID=@id AND KullaniciID<>@Oturum", q => q.Add("@id", SqlDbType.Int).Value = id); Liste(id); });
            log.Click += (s, e) => Islem(() => { using var f = new Form { Text = "Giriş Geçmişi", StartPosition = FormStartPosition.CenterParent, Size = new Size(950, 520) }; var t = KullaniciTablo(); t.DataSource = KullaniciSorgu("SELECT TOP (1000) GirisID,DenenenKullaniciAdi,GirisTarihi,BasariliMi,Aciklama FROM dbo.Giris_Gecmisi ORDER BY GirisID DESC"); f.Controls.Add(t); f.ShowDialog(this); });
            Islem(() => Liste());
        }
        private int KullaniciFormu(int id, bool sadeceSifre)
        {
            Yetkilendirme.YoneticiGerekli();
            DataRow? eski = null; if (id != 0) { var dt = KullaniciSorgu("SELECT KullaniciID,RolID,TeknisyenID,Ad,Soyad,KullaniciAdi FROM dbo.Kullanicilar WHERE KullaniciID=@id", p => p.Add("@id", SqlDbType.Int).Value = id); if (dt.Rows.Count != 1) throw new InvalidOperationException("Kullanıcı bulunamadı."); eski = dt.Rows[0]; }
            var roller = KullaniciSorgu("SELECT RolID,RolAdi FROM dbo.Roller ORDER BY RolID");
            var teknisyenler = KullaniciSorgu("SELECT t.TeknisyenID,t.Ad,t.Soyad,t.Ad+N' '+t.Soyad AS Isim FROM dbo.Teknisyenler t WHERE NOT EXISTS(SELECT 1 FROM dbo.Kullanicilar k WHERE k.TeknisyenID=t.TeknisyenID AND k.KullaniciID<>@id) ORDER BY t.TeknisyenID", p => p.Add("@id", SqlDbType.Int).Value = id);
            using var f = new Form { Text = sadeceSifre ? "Şifre Sıfırla" : id == 0 ? "Yeni Kullanıcı" : "Kullanıcı Düzenle", StartPosition = FormStartPosition.CenterParent, Size = new Size(590, 540), MinimumSize = new Size(550, 500), BackColor = Krem };
            var t = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 9, Padding = new Padding(18) }; t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145)); t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); for (int i = 0; i < 9; i++) t.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 9)); f.Controls.Add(t);
            var rol = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "RolAdi", ValueMember = "RolID", DataSource = roller };
            var tek = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Isim", ValueMember = "TeknisyenID", DataSource = teknisyenler };
            TextBox Alan(int max, bool gizli = false) => new TextBox { Dock = DockStyle.Fill, MaxLength = max, UseSystemPasswordChar = gizli };
            var ad = Alan(50); var soyad = Alan(50); var kullanici = Alan(50); var parola = Alan(128, true); var tekrar = Alan(128, true); var goster = new CheckBox { Text = "Şifreyi göster", Dock = DockStyle.Fill };
            void Satir(string isim, Control c, int i) { t.Controls.Add(Etiket(isim, 10, Koyu), 0, i); t.Controls.Add(c, 1, i); }
            Satir("Rol", rol, 0); Satir("Teknisyen", tek, 1); Satir("Ad", ad, 2); Satir("Soyad", soyad, 3); Satir("Kullanıcı adı", kullanici, 4); Satir("Şifre", parola, 5); Satir("Şifre tekrar", tekrar, 6); t.Controls.Add(goster, 1, 7);
            bool yukleniyor = true;
            void RolDegisti() { bool istek = rol.SelectedValue is int rid && rid == 3; tek.Enabled = istek && !sadeceSifre; ad.ReadOnly = soyad.ReadOnly = istek || sadeceSifre; if (istek && tek.SelectedItem is DataRowView tr) { ad.Text = Convert.ToString(tr["Ad"]) ?? ""; soyad.Text = Convert.ToString(tr["Soyad"]) ?? ""; } }
            rol.SelectedIndexChanged += (s, e) => { if (!yukleniyor) RolDegisti(); }; tek.SelectedIndexChanged += (s, e) => { if (!yukleniyor) RolDegisti(); };
            f.Shown += (s, e) => { if (eski != null) { rol.SelectedValue = Convert.ToInt32(eski["RolID"]); if (eski["TeknisyenID"] != DBNull.Value) tek.SelectedValue = Convert.ToInt32(eski["TeknisyenID"]); ad.Text = Convert.ToString(eski["Ad"]) ?? ""; soyad.Text = Convert.ToString(eski["Soyad"]) ?? ""; kullanici.Text = Convert.ToString(eski["KullaniciAdi"]) ?? ""; } else { rol.SelectedValue = 2; tek.SelectedIndex = -1; } yukleniyor = false; RolDegisti(); if (id == Oturum.KullaniciID || sadeceSifre) rol.Enabled = false; if (sadeceSifre) { tek.Enabled = false; kullanici.ReadOnly = true; } };
            bool sifreGerekli = id == 0 || sadeceSifre; parola.Enabled = tekrar.Enabled = goster.Enabled = sifreGerekli; goster.CheckedChanged += (s, e) => parola.UseSystemPasswordChar = tekrar.UseSystemPasswordChar = !goster.Checked;
            var kay = Dugme("Kaydet"); var vaz = Dugme("Vazgeç"); t.Controls.Add(vaz, 0, 8); t.Controls.Add(kay, 1, 8); vaz.Click += (s, e) => f.Close(); int sonuc = 0;
            kay.Click += (s, e) => {
                try
                {
                    if (rol.SelectedValue is not int rid) throw new Exception("Rol seçiniz."); int? tid = rid == 3 && tek.SelectedValue is int v ? v : null;
                    if (rid == 3 && !tid.HasValue) throw new Exception("Teknisyen seçiniz.");
                    if (!sadeceSifre && (!Regex.IsMatch(ad.Text.Trim(), @"^\p{L}+(?:[ '\-]\p{L}+)*$") || !Regex.IsMatch(soyad.Text.Trim(), @"^\p{L}+(?:[ '\-]\p{L}+)*$"))) throw new Exception("Ad ve soyad geçersiz.");
                    if (!Regex.IsMatch(kullanici.Text.Trim(), @"^[\p{L}\p{N}_.-]{4,50}$")) throw new Exception("Kullanıcı adı en az 4 karakter olmalı; boşluk içeremez.");
                    byte[]? salt = null, hash = null; if (sifreGerekli) { if (parola.Text.Length < 12 || parola.Text != tekrar.Text || string.IsNullOrWhiteSpace(parola.Text)) throw new Exception("Şifre en az 12 karakter olmalı ve tekrar alanıyla eşleşmelidir."); salt = SifreGuvenligi.SaltOlustur(); hash = SifreGuvenligi.HashOlustur(parola.Text, salt); }
                    string sql = sadeceSifre ? "UPDATE dbo.Kullanicilar SET SifreHash=@h,SifreSalt=@s,SifreIterasyon=@i WHERE KullaniciID=@id" : id == 0 ? "INSERT dbo.Kullanicilar(RolID,TeknisyenID,Ad,Soyad,KullaniciAdi,SifreHash,SifreSalt,SifreIterasyon) VALUES(@r,@t,@a,@b,@u,@h,@s,@i)" : "UPDATE dbo.Kullanicilar SET RolID=@r,TeknisyenID=@t,Ad=@a,Soyad=@b,KullaniciAdi=@u WHERE KullaniciID=@id AND (KullaniciID<>@Oturum OR RolID=@r)";
                    KullaniciYaz(sql, q => { q.Add("@id", SqlDbType.Int).Value = id; q.Add("@r", SqlDbType.Int).Value = rid; q.Add("@t", SqlDbType.Int).Value = (object?)tid ?? DBNull.Value; q.Add("@a", SqlDbType.NVarChar, 50).Value = ad.Text.Trim(); q.Add("@b", SqlDbType.NVarChar, 50).Value = soyad.Text.Trim(); q.Add("@u", SqlDbType.NVarChar, 50).Value = kullanici.Text.Trim(); if (sifreGerekli) { q.Add("@h", SqlDbType.VarBinary, 32).Value = hash!; q.Add("@s", SqlDbType.VarBinary, 32).Value = salt!; q.Add("@i", SqlDbType.Int).Value = SifreGuvenligi.Iterasyon; } });
                    sonuc = id == 0 ? Convert.ToInt32(KullaniciSorgu("SELECT KullaniciID FROM dbo.Kullanicilar WHERE KullaniciAdi=@u", q => q.Add("@u", SqlDbType.NVarChar, 50).Value = kullanici.Text.Trim()).Rows[0][0]) : id; f.Close();
                }
                catch (Exception ex) { MessageBox.Show(f, ex.Message, "Kayıt hatası"); }
            };
            f.ShowDialog(this); return sonuc;
        }
    }
}
