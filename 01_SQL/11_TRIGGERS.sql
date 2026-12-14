-- İMT Teknik Servis | Güncel 14.12.2026 betiğinden ayrıldı.
-- Mevcut net stok tekrar düşmesin diye örnek verilerden SONRA çalıştırılır.
USE [TeknikServisDB_Revize1];
GO
SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;
GO
CREATE TRIGGER [dbo].[trg_GarantiDegisiklikKontrol]
ON [dbo].[Garantiler]
AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM Servis_Kayitlari s
        INNER JOIN deleted d
        ON s.CihazID = d.CihazID
        LEFT JOIN Garantiler g
        ON s.CihazID = g.CihazID

        WHERE s.GarantiKapsaminda = 1
        AND (
            g.CihazID IS NULL
            OR s.KabulTarihi < g.SatinAlmaTarihi
            OR s.KabulTarihi > g.GarantiBitisTarihi
        )
    )
    BEGIN
        THROW 50002,
        N'Mevcut garanti onayları geçersiz hale getirilemez.',
        1;
    END;
END;
GO

ALTER TABLE [dbo].[Garantiler] ENABLE TRIGGER [trg_GarantiDegisiklikKontrol]
GO

CREATE   TRIGGER [dbo].[trg_OdemeKontrol]
ON [dbo].[Odemeler]
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Garanti kapsamında olan veya garanti kararı
    -- henüz verilmemiş servislere ödeme yapılamaz.

    IF EXISTS (
        SELECT 1
        FROM inserted i
        INNER JOIN Servis_Kayitlari s
        ON i.ServisID = s.ServisID
        WHERE s.GarantiKapsaminda = 1
           OR s.GarantiKapsaminda IS NULL
    )
    BEGIN
        THROW 50004,
        N'Bu servis için ödeme alınamaz.',
        1;
    END;

    -- Ödeme tarihi kabul tarihinden önce olamaz.

    IF EXISTS (
        SELECT 1
        FROM inserted i
        INNER JOIN Servis_Kayitlari s
        ON i.ServisID = s.ServisID
        WHERE i.OdemeTarihi < s.KabulTarihi
    )
    BEGIN
        THROW 50005,
        N'Ödeme tarihi servis kabul tarihinden önce olamaz.',
        1;
    END;

    -- Müşteri toplam borcundan fazla ödeme yapamaz.

    IF EXISTS (
        SELECT 1
        FROM vw_ServisBorcDurumu v
        INNER JOIN inserted i
        ON v.ServisID = i.ServisID
        WHERE v.KalanBorc < 0
    )
    BEGIN
        THROW 50006,
        N'Ödeme tutarı kalan borcu aşamaz.',
        1;
    END;

END;
GO

ALTER TABLE [dbo].[Odemeler] ENABLE TRIGGER [trg_OdemeKontrol]
GO

CREATE   TRIGGER [dbo].[trg_ServisBorcKontrol]
ON [dbo].[Servis_Kayitlari]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Yeni borç, önceden ödenen tutardan az olamaz.
    -- Garanti kararı bekleyen serviste ödeme bulunamaz.

    IF EXISTS (
        SELECT 1
        FROM vw_ServisBorcDurumu v
        INNER JOIN inserted i
        ON v.ServisID = i.ServisID
        WHERE v.KalanBorc < 0
        OR (
            v.GarantiKapsaminda IS NULL
            AND v.Odenen > 0
        )
    )
    BEGIN
        THROW 50007,
        N'Mevcut ödemeler nedeniyle servis bilgileri değiştirilemez.',
        1;
    END;

    -- Kabul tarihi, mevcut ödeme tarihlerini geçemez.

    IF EXISTS (
        SELECT 1
        FROM Odemeler o
        INNER JOIN inserted i
        ON o.ServisID = i.ServisID
        WHERE o.OdemeTarihi < i.KabulTarihi
    )
    BEGIN
        THROW 50008,
        N'Servis kabul tarihi ödeme tarihinden sonra olamaz.',
        1;
    END;

END;
GO

ALTER TABLE [dbo].[Servis_Kayitlari] ENABLE TRIGGER [trg_ServisBorcKontrol]
GO

CREATE   TRIGGER [dbo].[trg_ServisDurumGecmisi]
ON [dbo].[Servis_Kayitlari]
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Servis_Durum_Gecmisi
    (ServisID, EskiDurum, YeniDurum)

    SELECT
        i.ServisID,
        d.Durum,
        i.Durum

    FROM inserted i

    LEFT JOIN deleted d
    ON i.ServisID = d.ServisID

    WHERE d.ServisID IS NULL
       OR i.Durum <> d.Durum;
END;
GO

ALTER TABLE [dbo].[Servis_Kayitlari] ENABLE TRIGGER [trg_ServisDurumGecmisi]
GO

CREATE TRIGGER [dbo].[trg_ServisGarantiKontrol]
ON [dbo].[Servis_Kayitlari]
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        LEFT JOIN Garantiler g
        ON i.CihazID = g.CihazID

        WHERE i.GarantiKapsaminda = 1
        AND (
            g.CihazID IS NULL
            OR i.KabulTarihi < g.SatinAlmaTarihi
            OR i.KabulTarihi > g.GarantiBitisTarihi
        )
    )
    BEGIN
        THROW 50001,
        N'Geçerli garanti olmadan garanti onayı verilemez.',
        1;
    END;
END;
GO

ALTER TABLE [dbo].[Servis_Kayitlari] ENABLE TRIGGER [trg_ServisGarantiKontrol]
GO

CREATE   TRIGGER [dbo].[trg_ServisParcaBorcKontrol]
ON [dbo].[Servis_Parcalari]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM vw_ServisBorcDurumu v

        INNER JOIN (
            SELECT ServisID FROM inserted

            UNION

            SELECT ServisID FROM deleted

        ) AS EtkilenenServisler

        ON v.ServisID = EtkilenenServisler.ServisID

        WHERE v.KalanBorc < 0
        OR (
            v.GarantiKapsaminda IS NULL
            AND v.Odenen > 0
        )
    )
    BEGIN
        THROW 50009,
        N'Parça değişikliği mevcut ödemelerle uyumsuz.',
        1;
    END;

END;
GO

ALTER TABLE [dbo].[Servis_Parcalari] ENABLE TRIGGER [trg_ServisParcaBorcKontrol]
GO

CREATE TRIGGER [dbo].[trg_StokKontrol]
ON [dbo].[Servis_Parcalari]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Her parçanın stok değişimini tutan geçici tablo.
    DECLARE @StokDegisimi TABLE (
        ParcaID INT PRIMARY KEY,
        Degisim BIGINT
    );

    -- Silinen veya güncellenen eski kayıtlar stoğa eklenir.
    -- Yeni eklenen veya güncellenen kayıtlar stoktan düşülür.

    INSERT INTO @StokDegisimi (ParcaID, Degisim)
    SELECT ParcaID, SUM(Degisim)
    FROM (
        SELECT ParcaID, CAST(Adet AS BIGINT) AS Degisim
        FROM deleted

        UNION ALL

        SELECT ParcaID, -CAST(Adet AS BIGINT) AS Degisim
        FROM inserted
    ) AS Hareketler
    GROUP BY ParcaID;

    -- Yeterli stok olup olmadığı kontrol edilir.
    IF EXISTS (
        SELECT 1
        FROM Yedek_Parcalar y WITH (UPDLOCK, HOLDLOCK)
        INNER JOIN @StokDegisimi d
        ON y.ParcaID = d.ParcaID
        WHERE y.StokMiktari + d.Degisim < 0
    )
    BEGIN
        THROW 50003,
        N'Yetersiz stok! Parça kullanım işlemi gerçekleştirilemez.',
        1;
    END;

    -- Stok miktarları otomatik güncellenir.
    UPDATE y
    SET y.StokMiktari = y.StokMiktari + d.Degisim
    FROM Yedek_Parcalar y
    INNER JOIN @StokDegisimi d
    ON y.ParcaID = d.ParcaID
    WHERE d.Degisim <> 0;

END;
GO

ALTER TABLE [dbo].[Servis_Parcalari] ENABLE TRIGGER [trg_StokKontrol]
GO
