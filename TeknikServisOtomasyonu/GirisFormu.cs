using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace TeknikServisOtomasyonu
{
    public sealed class GirisFormu : Form
    {
        private readonly TextBox kullanici = new TextBox { MaxLength = 50, Dock = DockStyle.Fill };
        private readonly TextBox sifre = new TextBox { MaxLength = 128, UseSystemPasswordChar = true, Dock = DockStyle.Fill };
        private readonly TextBox ad = new TextBox { MaxLength = 50, Dock = DockStyle.Fill };
        private readonly TextBox soyad = new TextBox { MaxLength = 50, Dock = DockStyle.Fill };
        private readonly TextBox tekrar = new TextBox { MaxLength = 128, UseSystemPasswordChar = true, Dock = DockStyle.Fill };
        private readonly Button gir = new Button { Dock = DockStyle.Fill, Text = "Giriş Yap", FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.FromArgb(64, 83, 58), Enabled = false };
        private readonly Label durum = new Label { AutoSize = false, Dock = DockStyle.Fill, ForeColor = Color.FromArgb(150, 45, 45), TextAlign = ContentAlignment.MiddleCenter };
        private readonly TableLayoutPanel panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Padding = new Padding(28), AutoScroll = true };
        private bool ilk, mesgul;
        public GirisFormu()
        {
            Text = "İMT Teknik Servis | Giriş"; StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(440, 530); MinimumSize = new Size(420, 500);
            BackColor = Color.FromArgb(245, 245, 239); Font = new Font("Segoe UI", 11);
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); Controls.Add(panel);
            AcceptButton = gir; gir.Click += async (_, _) => await Islem();
            Shown += async (_, _) => await Hazirla();
            FormClosing += (_, e) => { if (mesgul) e.Cancel = true; };
            Ekran(false); durum.Text = "Veritabanı kontrol ediliyor...";
        }
        private void Satir(Control c, int yukseklik)
        { int i = panel.RowCount++; panel.RowStyles.Add(new RowStyle(SizeType.Absolute, yukseklik)); panel.Controls.Add(c, 0, i); }
        private void Alan(string baslik, TextBox kutu)
        { Satir(new Label { Text = baslik, Dock = DockStyle.Fill, TextAlign = ContentAlignment.BottomLeft }, 25); Satir(kutu, 35); }
        private void Ekran(bool kurulum)
        {
            panel.SuspendLayout(); panel.Controls.Clear(); panel.RowStyles.Clear(); panel.RowCount = 0;
            Satir(new Label { Text = "İMT Teknik Servis", Font = new Font("Segoe UI", 22, FontStyle.Bold), ForeColor = Color.FromArgb(64, 83, 58), Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }, 58);
            Satir(new Label { Text = kurulum ? "İlk yönetici hesabını oluştur" : "Kullanıcı girişi", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }, 30);
            if (kurulum) { Alan("Ad", ad); Alan("Soyad", soyad); }
            Alan("Kullanıcı adı", kullanici); Alan("Şifre", sifre);
            if (kurulum) Alan("Şifre tekrar", tekrar);
            var goster = new CheckBox { Text = "Şifreyi göster", Dock = DockStyle.Fill };
            sifre.UseSystemPasswordChar = tekrar.UseSystemPasswordChar = true;
            goster.CheckedChanged += (_, _) => { sifre.UseSystemPasswordChar = tekrar.UseSystemPasswordChar = !goster.Checked; };
            Satir(goster, 32); gir.Text = kurulum ? "Yönetici Hesabı Oluştur" : "Giriş Yap"; Satir(gir, 44); Satir(durum, 65);
            ClientSize = new Size(440, kurulum ? 650 : 455); panel.ResumeLayout();
        }
        private async Task Hazirla()
        {
            try { using var cn = Veritabani.BaglantiOlustur(); await cn.OpenAsync(); using var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.Kullanicilar", cn); ilk = Convert.ToInt32(await cmd.ExecuteScalarAsync()) == 0; Ekran(ilk); durum.Text = ""; gir.Enabled = true; }
            catch (Exception ex) { durum.Text = "Veritabanına bağlanılamadı."; MessageBox.Show(this, ex.Message, "Bağlantı hatası"); }
        }
        private async Task Islem()
        {
            if (mesgul) return;
            string u = kullanici.Text.Trim(), p = sifre.Text;
            if (u.Length < 4 || u.Length > 50 || string.IsNullOrWhiteSpace(p) || u.IndexOfAny(new[] { ' ', '\t', '\r', '\n' }) >= 0) { durum.Text = "Geçerli kullanıcı adı ve şifre giriniz."; return; }
            if (ilk && (string.IsNullOrWhiteSpace(ad.Text) || string.IsNullOrWhiteSpace(soyad.Text) || p.Length < 12 || p != tekrar.Text)) { durum.Text = "Ad ve soyad zorunlu; şifre en az 12 karakter ve tekrar ile aynı olmalı."; return; }
            mesgul = true; gir.Enabled = false; durum.Text = "İşlem yapılıyor...";
            try
            {
                using var cn = Veritabani.BaglantiOlustur(); await cn.OpenAsync();
                if (ilk)
                {
                    byte[] salt = SifreGuvenligi.SaltOlustur(); byte[] hash = await Task.Run(() => SifreGuvenligi.HashOlustur(p, salt));
                    using var tr = cn.BeginTransaction(IsolationLevel.Serializable);
                    using var cmd = new SqlCommand(@"IF EXISTS (SELECT 1 FROM dbo.Kullanicilar WITH (TABLOCKX,HOLDLOCK)) THROW 50001,N'İlk hesap zaten oluşturulmuş.',1;
INSERT dbo.Kullanicilar (RolID,Ad,Soyad,KullaniciAdi,SifreHash,SifreSalt,SifreIterasyon) SELECT RolID,@ad,@soyad,@u,@h,@s,@i FROM dbo.Roller WHERE RolAdi=N'Yönetici';", cn, tr);
                    cmd.Parameters.Add("@ad", SqlDbType.NVarChar, 50).Value = ad.Text.Trim(); cmd.Parameters.Add("@soyad", SqlDbType.NVarChar, 50).Value = soyad.Text.Trim(); cmd.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = u; cmd.Parameters.Add("@h", SqlDbType.VarBinary, 32).Value = hash; cmd.Parameters.Add("@s", SqlDbType.VarBinary, 32).Value = salt; cmd.Parameters.Add("@i", SqlDbType.Int).Value = SifreGuvenligi.Iterasyon;
                    if (await cmd.ExecuteNonQueryAsync() != 1) throw new InvalidOperationException("Yönetici rolü bulunamadı."); tr.Commit();
                    ilk = false; Ekran(false); sifre.Clear(); tekrar.Clear(); durum.Text = "Hesap oluşturuldu. Şimdi giriş yapınız."; return;
                }
                int? id = null, teknisyen = null; string isim = "", rol = ""; bool aktif = false; byte[] salt2 = new byte[32], hash2 = new byte[32]; int iter = SifreGuvenligi.Iterasyon;
                using (var cmd = new SqlCommand(@"SELECT k.KullaniciID,k.Ad,k.Soyad,r.RolAdi,k.TeknisyenID,k.AktifMi,k.SifreSalt,k.SifreHash,k.SifreIterasyon FROM dbo.Kullanicilar k JOIN dbo.Roller r ON r.RolID=k.RolID WHERE k.KullaniciAdi=@u", cn))
                {
                    cmd.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = u;
                    using var rd = await cmd.ExecuteReaderAsync();
                    if (await rd.ReadAsync()) { id = rd.GetInt32(0); isim = rd.GetString(1) + " " + rd.GetString(2); rol = rd.GetString(3); teknisyen = rd.IsDBNull(4) ? null : rd.GetInt32(4); aktif = rd.GetBoolean(5); salt2 = (byte[])rd[6]; hash2 = (byte[])rd[7]; iter = rd.GetInt32(8); }
                }
                bool parola = await Task.Run(() => SifreGuvenligi.Dogrula(p, salt2, hash2, iter));
                bool basarili = id.HasValue && aktif && parola && ((rol is "Yönetici" or "Personel") || (rol == "Teknisyen" && teknisyen.HasValue));
                using (var tr = cn.BeginTransaction())
                {
                    using var log = new SqlCommand(@"INSERT dbo.Giris_Gecmisi(KullaniciID,DenenenKullaniciAdi,BasariliMi,Aciklama) VALUES(@id,@u,@ok,@a); IF @ok=1 UPDATE dbo.Kullanicilar SET SonGirisTarihi=SYSDATETIME() WHERE KullaniciID=@id;", cn, tr);
                    log.Parameters.Add("@id", SqlDbType.Int).Value = (object?)id ?? DBNull.Value; log.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = u; log.Parameters.Add("@ok", SqlDbType.Bit).Value = basarili; log.Parameters.Add("@a", SqlDbType.NVarChar, 150).Value = basarili ? "Başarılı giriş" : "Giriş reddedildi"; await log.ExecuteNonQueryAsync(); tr.Commit();
                }
                if (!basarili) { durum.Text = "Giriş başarısız. Bilgilerinizi kontrol edin."; sifre.Clear(); await Task.Delay(1000); return; }
                Oturum.Baslat(id!.Value, u, isim, rol, teknisyen); sifre.Clear(); mesgul = false; DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { durum.Text = "İşlem tamamlanamadı."; MessageBox.Show(this, ex.Message, "İşlem hatası"); }
            finally { mesgul = false; if (!IsDisposed) gir.Enabled = true; }
        }
    }
}
