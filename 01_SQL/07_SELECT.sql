-- İMT Teknik Servis | Güncel 14.12.2026 betiğinden ayrıldı.
USE [TeknikServisDB_Revize1];
GO
SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;
GO
USE TeknikServisDB_Revize1;
GO

SELECT DB_NAME() AS AktifVeritabani;

SELECT name AS TabloAdi
FROM sys.tables
WHERE is_ms_shipped = 0
ORDER BY name;

SELECT name AS ViewAdi
FROM sys.views
WHERE is_ms_shipped = 0
ORDER BY name;

SELECT
    name AS TriggerAdi,
    OBJECT_NAME(parent_id) AS TabloAdi,
    CASE
        WHEN is_disabled = 0 THEN N'Aktif'
        ELSE N'Pasif'
    END AS Durum
FROM sys.triggers
WHERE parent_class = 1
ORDER BY name;


SELECT
    name AS SequenceAdi,
    start_value AS BaslangicDegeri,
    current_value AS MevcutDeger,
    increment AS ArtisMiktari
FROM sys.sequences;

SELECT N'Musteriler' AS Tablo,
       MAX(MusteriID) AS EnBuyukID
FROM Musteriler

UNION ALL

SELECT N'Cihazlar', MAX(CihazID)
FROM Cihazlar

UNION ALL

SELECT N'Teknisyenler', MAX(TeknisyenID)
FROM Teknisyenler

UNION ALL

SELECT N'Servis_Kayitlari', MAX(ServisID)
FROM Servis_Kayitlari

UNION ALL

SELECT N'Yedek_Parcalar', MAX(ParcaID)
FROM Yedek_Parcalar

UNION ALL

SELECT N'Odemeler', MAX(OdemeID)
FROM Odemeler;

SELECT * FROM vw_AnaSayfa;

SELECT *
FROM vw_GarantiSorgulama
WHERE SeriNo IN (
    N'AC001',
    N'SA002',
    N'HP004'
);


SELECT
    m.MusteriID,
    m.Ad,
    m.Soyad,

    (SELECT COUNT(*)
     FROM Musteri_Iletisim i
     WHERE i.MusteriID = m.MusteriID)
        AS IletisimSayisi,

    (SELECT COUNT(*)
     FROM Musteri_Adresleri a
     WHERE a.MusteriID = m.MusteriID)
        AS AdresSayisi,

    (SELECT COUNT(*)
     FROM Cihazlar c
     WHERE c.MusteriID = m.MusteriID)
        AS CihazSayisi

FROM Musteriler m
ORDER BY m.MusteriID;

SELECT
    name AS SequenceAdi,
    current_value AS MevcutDeger,
    last_used_value AS SonKullanilanDeger
FROM sys.sequences;

SELECT *
FROM vw_GarantiSorgulama
WHERE SeriNo IN (
    N'AC001',
    N'SA002',
    N'HP004'
);

SELECT * FROM vw_AnaSayfa;

SELECT @@TRANCOUNT AS AcikTransactionSayisi;
GO
USE TeknikServisDB_Revize1;
GO

SELECT *
FROM Musteriler
WHERE LEN(TRIM(Ad)) = 0
   OR LEN(TRIM(Soyad)) = 0
   OR Ad LIKE '%[0-9]%'
   OR Soyad LIKE '%[0-9]%';

SELECT *
FROM Cihazlar
WHERE LEN(TRIM(CihazTuru)) = 0
   OR LEN(TRIM(Marka)) = 0
   OR LEN(TRIM(Model)) = 0
   OR LEN(TRIM(SeriNo)) = 0
   OR Marka COLLATE Turkish_100_BIN2
      NOT LIKE N'%[A-Za-zÇĞİÖŞÜçğıöşü]%';

SELECT *
FROM Musteri_Adresleri
WHERE LEN(TRIM(Il)) = 0
   OR LEN(TRIM(Ilce)) = 0
   OR (
       PostaKodu IS NOT NULL
       AND (
           LEN(PostaKodu) <> 5
           OR PostaKodu LIKE '%[^0-9]%'
       )
   );

SELECT *
FROM Teknisyenler
WHERE LEN(TRIM(Ad)) = 0
   OR LEN(TRIM(Soyad)) = 0
   OR Ad LIKE '%[0-9]%'
   OR Soyad LIKE '%[0-9]%';

SELECT *
FROM Yedek_Parcalar
WHERE LEN(TRIM(ParcaAdi)) = 0;
GO
SELECT * FROM dbo.[vw_ServisBorcDurumu];
GO
SELECT * FROM dbo.[vw_ServisDetaylari];
GO
SELECT * FROM dbo.[vw_CihazGarantiDurumu];
GO
SELECT * FROM dbo.[vw_TeknisyenIsYuku];
GO
SELECT * FROM dbo.[vw_KritikStok];
GO
SELECT * FROM dbo.[vw_AylikGelir];
GO
SELECT * FROM dbo.[vw_AnaSayfa];
GO
SELECT * FROM dbo.[vw_GarantiSorgulama];
GO
SELECT * FROM dbo.[vw_KullaniciDetaylari];
GO
