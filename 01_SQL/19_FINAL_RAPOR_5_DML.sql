-- Final raporu soru 7: bes DML ornegi (2 INSERT, 2 UPDATE, 1 DELETE).
-- Sadece ayri test veritabaninda, yeni sorgu sekmesinde calistirin.
-- USE satirini test veritabani adina gore degistirin.
USE [TeknikServisDB_Revize1];
GO
SET XACT_ABORT ON;
SET NOCOUNT ON;
IF @@TRANCOUNT <> 0
    THROW 50000, N'Açık transaction var; yeni sorgu sekmesi kullanın.', 1;
BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @MusteriID INT = NEXT VALUE FOR dbo.seq_MusteriID;
    DECLARE @ParcaID INT = NEXT VALUE FOR dbo.seq_ParcaID;

    -- 1. Yeni müşteri ekleme
    INSERT INTO dbo.Musteriler (MusteriID, Ad, Soyad)
    VALUES (@MusteriID, N'Deneme', N'Kaya');
    SELECT * FROM dbo.Musteriler WHERE MusteriID = @MusteriID;

    -- 2. Müşterinin soyadını güncelleme
    UPDATE dbo.Musteriler SET Soyad = N'Demir'
    WHERE MusteriID = @MusteriID;
    SELECT * FROM dbo.Musteriler WHERE MusteriID = @MusteriID;

    -- 3. Yeni yedek parça ekleme
    INSERT INTO dbo.Yedek_Parcalar (ParcaID, ParcaAdi, BirimFiyat, StokMiktari)
    VALUES (@ParcaID, N'Deneme Parçası', 100, 5);
    SELECT * FROM dbo.Yedek_Parcalar WHERE ParcaID = @ParcaID;

    -- 4. Yedek parçanın birim fiyatını güncelleme
    UPDATE dbo.Yedek_Parcalar SET BirimFiyat = 120
    WHERE ParcaID = @ParcaID;
    SELECT * FROM dbo.Yedek_Parcalar WHERE ParcaID = @ParcaID;

    -- 5. Eklenen ve kullanılmamış yedek parçayı silme
    DELETE FROM dbo.Yedek_Parcalar WHERE ParcaID = @ParcaID;
    SELECT @@ROWCOUNT AS SilinenSatirSayisi;

    -- Gösterim verileri kalıcı değildir; sequence değerleri geri alınmaz.
    ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
