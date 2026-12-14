namespace TeknikServisOtomasyonu
{
    internal static class Oturum
    {
        public static int KullaniciID { get; private set; }
        public static string KullaniciAdi { get; private set; } = "";
        public static string AdSoyad { get; private set; } = "";
        public static string Rol { get; private set; } = "";
        public static int? TeknisyenID { get; private set; }
        public static void Baslat(int id, string kullanici, string adSoyad, string rol, int? teknisyen)
        { KullaniciID = id; KullaniciAdi = kullanici; AdSoyad = adSoyad; Rol = rol; TeknisyenID = teknisyen; }
        public static void Kapat()
        { KullaniciID = 0; KullaniciAdi = AdSoyad = Rol = ""; TeknisyenID = null; }
    }
}
