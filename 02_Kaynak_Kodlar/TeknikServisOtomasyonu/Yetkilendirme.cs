using System;
namespace TeknikServisOtomasyonu
{
    internal static class Yetkilendirme
    {
        public static bool YoneticiMi => Oturum.KullaniciID > 0 && Oturum.Rol == "Yönetici";
        public static bool SayfaYetkisi(string sayfa)
        {
            if (YoneticiMi) return true;
            if (Oturum.KullaniciID <= 0) return false;
            return Oturum.Rol switch
            {
                "Personel" => sayfa is "Ana Sayfa" or "Garanti Sorgulama" or "Müşteri Yönetimi" or "Cihaz Yönetimi" or "Servis Kabul" or "Ödeme İşlemleri",
                "Teknisyen" => Oturum.TeknisyenID.HasValue && sayfa is ("Ana Sayfa" or "Garanti Sorgulama" or "Onarım Yönetimi"),
                _ => false
            };
        }
        public static void YoneticiGerekli()
        {
            if (!YoneticiMi) throw new UnauthorizedAccessException("Bu işlem yalnızca yöneticiye açıktır.");
        }
    }
}