-- İMT Teknik Servis | Güncel 14.12.2026 betiğinden ayrıldı.

USE [TeknikServisDB_Revize1];
GO
SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;
GO
CREATE   VIEW [dbo].[vw_ServisBorcDurumu]
AS

SELECT
    s.ServisID,
    s.CihazID,
    s.GarantiKapsaminda,
    s.IscilikUcreti,

    -- Kullanılan parçaların toplam tutarı
    COALESCE(p.ParcaToplam, 0) AS ParcaToplam,

    -- İşçilik ve parçaların toplam bedeli
    s.IscilikUcreti + COALESCE(p.ParcaToplam, 0)
        AS ToplamOnarimBedeli,

    -- Garanti kararına göre müşteri borcu
    CASE
        WHEN s.GarantiKapsaminda = 1 THEN 0
        WHEN s.GarantiKapsaminda = 0
            THEN s.IscilikUcreti + COALESCE(p.ParcaToplam, 0)
        ELSE NULL
    END AS MusteriBorcu,

    -- Müşterinin şimdiye kadar yaptığı ödemeler
    COALESCE(o.Odenen, 0) AS Odenen,

    -- Müşterinin kalan borcu
    CASE
        WHEN s.GarantiKapsaminda = 1
            THEN 0 - COALESCE(o.Odenen, 0)

        WHEN s.GarantiKapsaminda = 0
            THEN s.IscilikUcreti
                 + COALESCE(p.ParcaToplam, 0)
                 - COALESCE(o.Odenen, 0)

        ELSE NULL
    END AS KalanBorc

FROM Servis_Kayitlari s

LEFT JOIN (
    SELECT ServisID, SUM(Tutar) AS ParcaToplam
    FROM Servis_Parcalari
    GROUP BY ServisID
) p ON s.ServisID = p.ServisID

LEFT JOIN (
    SELECT ServisID, SUM(OdemeTutari) AS Odenen
    FROM Odemeler
    GROUP BY ServisID
) o ON s.ServisID = o.ServisID;
GO

CREATE   VIEW [dbo].[vw_ServisDetaylari]
AS
SELECT
    s.ServisID,
    m.Ad + N' ' + m.Soyad AS Musteri,
    c.Marka,
    c.Model,
    c.SeriNo,
    t.Ad + N' ' + t.Soyad AS Teknisyen,
    s.ArizaAciklamasi,
    s.OnarimAciklamasi,
    s.KabulTarihi,
    s.TeslimTarihi,
    s.Durum,
    s.IscilikUcreti,
    s.GarantiKapsaminda
FROM Servis_Kayitlari s
INNER JOIN Cihazlar c
ON s.CihazID = c.CihazID
INNER JOIN Musteriler m
ON c.MusteriID = m.MusteriID
INNER JOIN Teknisyenler t
ON s.TeknisyenID = t.TeknisyenID;
GO

CREATE   VIEW [dbo].[vw_CihazGarantiDurumu]
AS
SELECT
    c.CihazID,
    c.Marka,
    c.Model,
    c.SeriNo,
    g.SatinAlmaTarihi,
    g.GarantiBitisTarihi,

    CASE
        WHEN g.CihazID IS NULL
            THEN N'Bilinmiyor'

        WHEN CAST(GETDATE() AS DATE)
             < g.SatinAlmaTarihi
            THEN N'Garanti başlamamış'

        WHEN CAST(GETDATE() AS DATE)
             <= g.GarantiBitisTarihi
            THEN N'Garanti devam ediyor'

        ELSE N'Garanti bitmiş'
    END AS GarantiDurumu

FROM Cihazlar c
LEFT JOIN Garantiler g
ON c.CihazID = g.CihazID;
GO

CREATE   VIEW [dbo].[vw_TeknisyenIsYuku]
AS
SELECT
    t.TeknisyenID,
    t.Ad,
    t.Soyad,
    t.UzmanlikAlani,

    COUNT(s.ServisID) AS ToplamServis,

    SUM(CASE WHEN s.Durum = N'Bekliyor'
        THEN 1 ELSE 0 END) AS Bekleyen,

    SUM(CASE WHEN s.Durum = N'Onarımda'
        THEN 1 ELSE 0 END) AS Onarimda,

    SUM(CASE WHEN s.Durum = N'Tamamlandı'
        THEN 1 ELSE 0 END) AS Tamamlanan

FROM Teknisyenler t
LEFT JOIN Servis_Kayitlari s
ON t.TeknisyenID = s.TeknisyenID

GROUP BY t.TeknisyenID, t.Ad,
         t.Soyad, t.UzmanlikAlani;
GO

CREATE   VIEW [dbo].[vw_KritikStok]
AS
SELECT ParcaID, ParcaAdi,
       BirimFiyat, StokMiktari
FROM Yedek_Parcalar
WHERE StokMiktari <= 5;
GO

CREATE   VIEW [dbo].[vw_AylikGelir]
AS
SELECT
    YEAR(OdemeTarihi) AS Yil,
    MONTH(OdemeTarihi) AS Ay,
    COUNT(*) AS OdemeSayisi,
    SUM(OdemeTutari) AS ToplamGelir
FROM Odemeler
GROUP BY YEAR(OdemeTarihi),
         MONTH(OdemeTarihi);
GO

CREATE   VIEW [dbo].[vw_AnaSayfa]
AS
SELECT
    (SELECT COUNT(*) FROM Musteriler)
        AS ToplamMusteri,

    (SELECT COUNT(*) FROM Cihazlar)
        AS ToplamCihaz,

    (SELECT COUNT(*) FROM Servis_Kayitlari
     WHERE Durum = N'Bekliyor')
        AS BekleyenServis,

    (SELECT COUNT(*) FROM Servis_Kayitlari
     WHERE Durum = N'Onarımda')
        AS DevamEdenServis,

    (SELECT COUNT(*) FROM Servis_Kayitlari
     WHERE Durum = N'Tamamlandı')
        AS TamamlananServis,

    (SELECT COUNT(*) FROM Yedek_Parcalar
     WHERE StokMiktari <= 5)
        AS KritikStok,

    (SELECT COALESCE(SUM(OdemeTutari), 0)
     FROM Odemeler
     WHERE YEAR(OdemeTarihi) = YEAR(GETDATE())
       AND MONTH(OdemeTarihi) = MONTH(GETDATE()))
        AS BuAyGelir;
GO

CREATE   VIEW [dbo].[vw_GarantiSorgulama]
AS
SELECT
    c.CihazID,
    c.SeriNo,
    c.CihazTuru,
    c.Marka,
    c.Model,
    m.Ad + N' ' + m.Soyad AS Musteri,
    g.SatinAlmaTarihi,
    g.GarantiBitisTarihi,

    CASE
        WHEN g.CihazID IS NULL
            THEN N'Garanti bilinmiyor'

        WHEN CAST(GETDATE() AS DATE) < g.SatinAlmaTarihi
            THEN N'Garanti başlamamış'

        WHEN CAST(GETDATE() AS DATE) <= g.GarantiBitisTarihi
            THEN N'Garanti devam ediyor'

        ELSE N'Garanti bitmiş'

    END AS GarantiDurumu,

    CASE
        WHEN g.CihazID IS NULL THEN NULL

        WHEN CAST(GETDATE() AS DATE) < g.SatinAlmaTarihi
            THEN NULL

        WHEN CAST(GETDATE() AS DATE) > g.GarantiBitisTarihi
            THEN 0

        ELSE DATEDIFF(
            DAY,
            CAST(GETDATE() AS DATE),
            g.GarantiBitisTarihi
        )
    END AS KalanGun

FROM Cihazlar c

INNER JOIN Musteriler m
ON c.MusteriID = m.MusteriID

LEFT JOIN Garantiler g
ON c.CihazID = g.CihazID;
GO

CREATE VIEW [dbo].[vw_KullaniciDetaylari]
AS
SELECT
    k.KullaniciID,
    k.Ad,
    k.Soyad,
    k.KullaniciAdi,
    r.RolAdi,
    k.TeknisyenID,
    k.AktifMi,

    CASE
        WHEN k.AktifMi = 1 THEN N'Aktif'
        ELSE N'Pasif'
    END AS HesapDurumu,

    k.OlusturmaTarihi,
    k.SonGirisTarihi

FROM dbo.Kullanicilar k
INNER JOIN dbo.Roller r
    ON k.RolID = r.RolID;
GO
