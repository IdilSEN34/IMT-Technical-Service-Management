-- İMT Teknik Servis | Güncel 14.12.2026 betiğinden ayrıldı.
USE [TeknikServisDB_Revize1];
GO
SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;
GO
DECLARE @Bas date='20261101',@Bit date='20261214';
SELECT Durum,COUNT(*) ServisSayisi FROM dbo.Servis_Kayitlari WHERE KabulTarihi BETWEEN @Bas AND @Bit GROUP BY Durum;
SELECT CONVERT(char(7),OdemeTarihi,120) Ay,SUM(OdemeTutari) Tahsilat FROM dbo.Odemeler WHERE OdemeTarihi BETWEEN @Bas AND @Bit GROUP BY CONVERT(char(7),OdemeTarihi,120) ORDER BY Ay;
SELECT t.TeknisyenID,t.Ad,t.Soyad,COUNT(s.ServisID) Toplam FROM dbo.Teknisyenler t LEFT JOIN dbo.Servis_Kayitlari s ON s.TeknisyenID=t.TeknisyenID AND s.KabulTarihi BETWEEN @Bas AND @Bit GROUP BY t.TeknisyenID,t.Ad,t.Soyad;
SELECT * FROM dbo.vw_KritikStok;
SELECT SUM(CONVERT(decimal(38,2),BirimFiyat*StokMiktari)) StokDegeri FROM dbo.Yedek_Parcalar;
SELECT p.ParcaAdi,SUM(sp.Adet) KullanilanAdet,SUM(sp.Tutar) Bedel FROM dbo.Servis_Parcalari sp JOIN dbo.Yedek_Parcalar p ON p.ParcaID=sp.ParcaID JOIN dbo.Servis_Kayitlari s ON s.ServisID=sp.ServisID WHERE s.KabulTarihi BETWEEN @Bas AND @Bit GROUP BY p.ParcaID,p.ParcaAdi;
SELECT GarantiKapsaminda,COUNT(*) ServisSayisi FROM dbo.Servis_Kayitlari WHERE KabulTarihi BETWEEN @Bas AND @Bit GROUP BY GarantiKapsaminda;
SELECT c.Marka,c.CihazTuru,COUNT(*) ServisSayisi FROM dbo.Servis_Kayitlari s JOIN dbo.Cihazlar c ON c.CihazID=s.CihazID WHERE s.KabulTarihi BETWEEN @Bas AND @Bit GROUP BY c.Marka,c.CihazTuru;
SELECT c.CihazTuru,AVG(CAST(DATEDIFF(day,s.KabulTarihi,s.TeslimTarihi) AS decimal(18,2))) OrtalamaGun FROM dbo.Servis_Kayitlari s JOIN dbo.Cihazlar c ON c.CihazID=s.CihazID WHERE s.Durum=N'Tamamlandı' AND s.KabulTarihi BETWEEN @Bas AND @Bit GROUP BY c.CihazTuru;
SELECT m.MusteriID,m.Ad,m.Soyad,COUNT(s.ServisID) ServisSayisi,SUM(b.KalanBorc) KalanBorc FROM dbo.Musteriler m JOIN dbo.Cihazlar c ON c.MusteriID=m.MusteriID JOIN dbo.Servis_Kayitlari s ON s.CihazID=c.CihazID JOIN dbo.vw_ServisBorcDurumu b ON b.ServisID=s.ServisID WHERE s.KabulTarihi BETWEEN @Bas AND @Bit GROUP BY m.MusteriID,m.Ad,m.Soyad;
GO
