USE [TeknikServisDB_Revize1];
GO

CREATE OR ALTER PROCEDURE dbo.sp_MusteriServisGecmisi
    @MusteriID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT m.Ad, m.Soyad, c.Marka, c.Model, c.SeriNo,
           s.ServisID, s.ArizaAciklamasi, s.KabulTarihi,
           s.Durum, s.IscilikUcreti
    FROM dbo.Musteriler m
    INNER JOIN dbo.Cihazlar c ON m.MusteriID = c.MusteriID
    INNER JOIN dbo.Servis_Kayitlari s ON c.CihazID = s.CihazID
    WHERE m.MusteriID = @MusteriID
    ORDER BY s.KabulTarihi DESC;
END;
GO

-- Örnek çalıştırma
EXEC dbo.sp_MusteriServisGecmisi @MusteriID = 1;
GO
