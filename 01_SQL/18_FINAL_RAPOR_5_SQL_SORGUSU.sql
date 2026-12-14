USE [TeknikServisDB_Revize1];
GO

-- 1. Birden fazla servis kaydı olan müşteriler
SELECT m.MusteriID, m.Ad, m.Soyad,
       COUNT(s.ServisID) AS ServisSayisi
FROM dbo.Musteriler m
INNER JOIN dbo.Cihazlar c ON m.MusteriID = c.MusteriID
INNER JOIN dbo.Servis_Kayitlari s ON c.CihazID = s.CihazID
GROUP BY m.MusteriID, m.Ad, m.Soyad
HAVING COUNT(s.ServisID) > 1
ORDER BY ServisSayisi DESC, m.MusteriID;
GO

-- 2. Teknisyen ve cihaz türüne göre birden fazla açık servis
SELECT t.TeknisyenID, t.Ad, t.Soyad, c.CihazTuru,
       COUNT(s.ServisID) AS AcikServisSayisi
FROM dbo.Teknisyenler t
INNER JOIN dbo.Servis_Kayitlari s ON t.TeknisyenID = s.TeknisyenID
INNER JOIN dbo.Cihazlar c ON s.CihazID = c.CihazID
WHERE s.Durum IN (N'Bekliyor', N'Onarımda')
GROUP BY t.TeknisyenID, t.Ad, t.Soyad, c.CihazTuru
HAVING COUNT(s.ServisID) > 1
ORDER BY AcikServisSayisi DESC, t.TeknisyenID, c.CihazTuru;
GO

-- 3. Markalara göre tahsil edilen toplam ödeme
SELECT c.Marka, COUNT(o.OdemeID) AS OdemeSayisi,
       SUM(o.OdemeTutari) AS ToplamTahsilat
FROM dbo.Cihazlar c
INNER JOIN dbo.Servis_Kayitlari s ON c.CihazID = s.CihazID
INNER JOIN dbo.Odemeler o ON s.ServisID = o.ServisID
GROUP BY c.Marka
HAVING SUM(o.OdemeTutari) > 0
ORDER BY ToplamTahsilat DESC, c.Marka;
GO

-- 4. Birden fazla adet kullanılan yedek parçalar
SELECT y.ParcaID, y.ParcaAdi,
       SUM(sp.Adet) AS KullanilanAdet,
       COUNT(DISTINCT s.ServisID) AS ServisSayisi,
       SUM(sp.Tutar) AS ToplamParcaTutari
FROM dbo.Yedek_Parcalar y
INNER JOIN dbo.Servis_Parcalari sp ON y.ParcaID = sp.ParcaID
INNER JOIN dbo.Servis_Kayitlari s ON sp.ServisID = s.ServisID
GROUP BY y.ParcaID, y.ParcaAdi
HAVING SUM(sp.Adet) > 1
ORDER BY KullanilanAdet DESC, y.ParcaID;
GO

-- 5. Marka ve teknisyene göre tamamlanan servislerin ortalama süresi (gün)
SELECT c.Marka, t.TeknisyenID, t.Ad, t.Soyad,
       COUNT(s.ServisID) AS TamamlananServisSayisi,
       CAST(AVG(CAST(DATEDIFF(DAY, s.KabulTarihi, s.TeslimTarihi)
           AS DECIMAL(10,2))) AS DECIMAL(10,2)) AS OrtalamaGun
FROM dbo.Cihazlar c
INNER JOIN dbo.Servis_Kayitlari s ON c.CihazID = s.CihazID
INNER JOIN dbo.Teknisyenler t ON s.TeknisyenID = t.TeknisyenID
WHERE s.Durum = N'Tamamlandı' AND s.TeslimTarihi IS NOT NULL
GROUP BY c.Marka, t.TeknisyenID, t.Ad, t.Soyad
HAVING COUNT(s.ServisID) >= 1
ORDER BY OrtalamaGun DESC, c.Marka, t.TeknisyenID;
GO
