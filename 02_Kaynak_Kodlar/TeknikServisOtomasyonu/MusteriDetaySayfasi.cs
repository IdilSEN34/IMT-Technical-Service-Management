using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Net.Mail;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace TeknikServisOtomasyonu
{
    public partial class Form1
    {
        private bool IletisimFormu(int musteriID, int iletisimID = 0,
            string tur = "Telefon", string deger = "")
        {
            using var pencere = new Form
            {
                Text = iletisimID == 0 ? "Yeni İletişim" : "İletişimi Düzenle",
                ClientSize = new Size(480, 245), StartPosition = FormStartPosition.CenterParent,
                BackColor = Krem, Font = new Font("Segoe UI", 11),
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false
            };
            var cmb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
            cmb.Items.AddRange(new object[] { "Telefon", "E-posta" });
            cmb.SelectedIndex = tur == "E-posta" ? 1 : 0;
            var txt = new TextBox { Text = deger, MaxLength = 100, Dock = DockStyle.Fill };
            var duzen = DetayFormDuzeni(4);
            duzen.Controls.Add(Etiket(pencere.Text, 18, Koyu, true), 0, 0);
            duzen.SetColumnSpan(duzen.GetControlFromPosition(0, 0)!, 2);
            duzen.Controls.Add(Etiket("Tür", 11, Koyu), 0, 1);
            duzen.Controls.Add(cmb, 1, 1);
            duzen.Controls.Add(Etiket("Telefon / E-posta", 11, Koyu), 0, 2);
            duzen.Controls.Add(txt, 1, 2);
            Button kaydet = Dugme("Kaydet"), vazgec = Dugme("Vazgeç");
            DetayFormButonlari(pencere, duzen, kaydet, vazgec, 3);
            kaydet.Click += (s, e) =>
            {
                string metin = txt.Text.Trim();
                if (cmb.Text == "Telefon")
                {
                    metin = Regex.Replace(metin, @"[\s()-]", "");
                    if (!Regex.IsMatch(metin, @"^\+?[0-9]{7,15}$"))
                    { MessageBox.Show("Geçerli bir telefon numarası giriniz."); return; }
                }
                else if (!MailAddress.TryCreate(metin, out var mail) || mail.Address != metin)
                { MessageBox.Show("Geçerli bir e-posta giriniz."); return; }
                try
                {
                    using var baglanti = Veritabani.BaglantiOlustur();
                    baglanti.Open();
                    string sql = iletisimID == 0
                        ? "INSERT INTO dbo.Musteri_Iletisim (MusteriID, Tur, Deger) VALUES (@M, @Tur, @Deger)"
                        : "UPDATE dbo.Musteri_Iletisim SET Tur=@Tur, Deger=@Deger WHERE IletisimID=@ID AND MusteriID=@M";
                    using var komut = new SqlCommand(sql, baglanti);
                    komut.Parameters.Add("@M", SqlDbType.Int).Value = musteriID;
                    komut.Parameters.Add("@ID", SqlDbType.Int).Value = iletisimID;
                    komut.Parameters.Add("@Tur", SqlDbType.NVarChar, 20).Value = cmb.Text;
                    komut.Parameters.Add("@Deger", SqlDbType.NVarChar, 100).Value = metin;
                    if (komut.ExecuteNonQuery() == 0) { MessageBox.Show("Kayıt bulunamadı."); return; }
                    pencere.DialogResult = DialogResult.OK;
                }
                catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                { MessageBox.Show("Bu iletişim bilgisi zaten kayıtlı."); }
                catch (Exception ex) { MessageBox.Show("Kayıt hatası: " + ex.Message); }
            };
            return pencere.ShowDialog(this) == DialogResult.OK;
        }

        private bool AdresFormu(int musteriID, DataGridViewRow? seciliSatir = null)
        {
            int id = seciliSatir == null ? 0 : Convert.ToInt32(seciliSatir.Cells["AdresID"].Value);
            using var pencere = new Form
            {
                Text = id == 0 ? "Yeni Adres" : "Adresi Düzenle",
                ClientSize = new Size(560, 560), StartPosition = FormStartPosition.CenterParent,
                BackColor = Krem, Font = new Font("Segoe UI", 11), AutoScroll = true,
                FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false
            };
            var duzen = DetayFormDuzeni(10);
            var baslikAdres = Etiket(pencere.Text, 18, Koyu, true);
            duzen.Controls.Add(baslikAdres, 0, 0);
            duzen.SetColumnSpan(baslikAdres, 2);
            var cmb = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cmb.Items.AddRange(new object[] { "Ev", "İş", "Diğer" });
            cmb.SelectedIndex = 0;
            if (seciliSatir != null) cmb.SelectedItem = Convert.ToString(seciliSatir.Cells["AdresTuru"].Value);
            if (cmb.SelectedIndex < 0) cmb.SelectedIndex = 0;
            duzen.Controls.Add(Etiket("Adres Türü", 11, Koyu), 0, 1);
            duzen.Controls.Add(cmb, 1, 1);
            string[] adlar = { "İl", "İlçe", "Mahalle", "Cadde / Sokak", "Bina No", "Daire No", "Posta Kodu" };
            string[] sutunlar = { "Il", "Ilce", "Mahalle", "CaddeSokak", "BinaNo", "DaireNo", "PostaKodu" };
            int[] uzunluklar = { 50, 50, 100, 100, 10, 10, 5 };
            var kutular = new TextBox[7];
            for (int i = 0; i < 7; i++)
            {
                kutular[i] = new TextBox { Dock = DockStyle.Fill, MaxLength = uzunluklar[i] };
                if (seciliSatir != null) kutular[i].Text = Convert.ToString(seciliSatir.Cells[sutunlar[i]].Value) ?? "";
                duzen.Controls.Add(Etiket(adlar[i], 11, Koyu), 0, i + 2);
                duzen.Controls.Add(kutular[i], 1, i + 2);
            }
            Button kaydet = Dugme("Kaydet"), vazgec = Dugme("Vazgeç");
            DetayFormButonlari(pencere, duzen, kaydet, vazgec, 9);
            kaydet.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(kutular[0].Text) || string.IsNullOrWhiteSpace(kutular[1].Text))
                { MessageBox.Show("İl ve ilçe zorunludur."); return; }
                string posta = kutular[6].Text.Trim();
                if (posta != "" && !Regex.IsMatch(posta, @"^[0-9]{5}$"))
                { MessageBox.Show("Posta kodu 5 rakam olmalıdır."); return; }
                try
                {
                    using var baglanti = Veritabani.BaglantiOlustur();
                    baglanti.Open();
                    string sql = id == 0 ? @"INSERT INTO dbo.Musteri_Adresleri
                        (MusteriID, AdresTuru, Il, Ilce, Mahalle, CaddeSokak, BinaNo, DaireNo, PostaKodu)
                        VALUES (@M, @Tur, @Il, @Ilce, @Mahalle, @CaddeSokak, @BinaNo, @DaireNo, @PostaKodu)"
                        : @"UPDATE dbo.Musteri_Adresleri SET AdresTuru=@Tur, Il=@Il, Ilce=@Ilce,
                        Mahalle=@Mahalle, CaddeSokak=@CaddeSokak, BinaNo=@BinaNo, DaireNo=@DaireNo,
                        PostaKodu=@PostaKodu WHERE AdresID=@ID AND MusteriID=@M";
                    using var komut = new SqlCommand(sql, baglanti);
                    komut.Parameters.Add("@M", SqlDbType.Int).Value = musteriID;
                    komut.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                    komut.Parameters.Add("@Tur", SqlDbType.NVarChar, 20).Value = cmb.Text;
                    for (int i = 0; i < 7; i++)
                    {
                        string metin = kutular[i].Text.Trim();
                        komut.Parameters.Add("@" + sutunlar[i], SqlDbType.NVarChar, uzunluklar[i]).Value =
                            metin == "" ? (object)DBNull.Value : metin;
                    }
                    if (komut.ExecuteNonQuery() == 0) { MessageBox.Show("Adres bulunamadı."); return; }
                    pencere.DialogResult = DialogResult.OK;
                }
                catch (Exception ex) { MessageBox.Show("Adres hatası: " + ex.Message); }
            };
            return pencere.ShowDialog(this) == DialogResult.OK;
        }

        private bool MusteriDetaySil(int musteriID, int kayitID, bool iletisimMi)
        {
            if (MessageBox.Show("Seçilen kayıt silinsin mi?", "Kayıt Silme", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return false;
            try
            {
                using var baglanti = Veritabani.BaglantiOlustur();
                baglanti.Open();
                string sql = iletisimMi
                    ? "DELETE FROM dbo.Musteri_Iletisim WHERE IletisimID=@ID AND MusteriID=@M"
                    : "DELETE FROM dbo.Musteri_Adresleri WHERE AdresID=@ID AND MusteriID=@M";
                using var komut = new SqlCommand(sql, baglanti);
                komut.Parameters.Add("@ID", SqlDbType.Int).Value = kayitID;
                komut.Parameters.Add("@M", SqlDbType.Int).Value = musteriID;
                if (komut.ExecuteNonQuery() == 0) { MessageBox.Show("Kayıt bulunamadı."); return false; }
                return true;
            }
            catch (Exception ex) { MessageBox.Show("Silme hatası: " + ex.Message); return false; }
        }

        private TableLayoutPanel DetayFormDuzeni(int satirSayisi)
        {
            var duzen = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true,
                ColumnCount = 2, RowCount = satirSayisi, Padding = new Padding(20) };
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            duzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            for (int i = 0; i < satirSayisi; i++) duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            return duzen;
        }

        private void DetayFormButonlari(Form pencere, TableLayoutPanel duzen, Button kaydet, Button vazgec, int satir)
        {
            vazgec.BackColor = Ada;
            vazgec.ForeColor = Koyu;
            vazgec.DialogResult = DialogResult.Cancel;
            duzen.Controls.Add(vazgec, 0, satir);
            duzen.Controls.Add(kaydet, 1, satir);
            pencere.Controls.Add(duzen);
            pencere.AcceptButton = kaydet;
            pencere.CancelButton = vazgec;
        }
    }
}
