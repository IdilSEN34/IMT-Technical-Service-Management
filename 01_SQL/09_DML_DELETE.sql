-- İMT Teknik Servis | Güncel 14.12.2026 betiğinden ayrıldı.
USE [TeknikServisDB_Revize1];
GO
SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;
GO
-- DELETE ve otomatik stok iadesi: ödeme bulunan servise dokunmamak için
-- ödeme bulunmayan bir parça kullanım kaydı seçilir. Sonunda geri alınır.
BEGIN TRY
 BEGIN TRANSACTION;
 DECLARE @S int,@P int;
 SELECT TOP(1) @S=sp.ServisID,@P=sp.ParcaID FROM dbo.Servis_Parcalari sp
 WHERE NOT EXISTS(SELECT 1 FROM dbo.Odemeler o WHERE o.ServisID=sp.ServisID)
 ORDER BY sp.ServisID,sp.ParcaID;
 IF @S IS NULL THROW 50000,N'Uygun örnek yok.',1;
 SELECT * FROM dbo.Yedek_Parcalar WHERE ParcaID=@P;
 DELETE dbo.Servis_Parcalari WHERE ServisID=@S AND ParcaID=@P;
 SELECT * FROM dbo.Yedek_Parcalar WHERE ParcaID=@P;
 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
 IF @@TRANCOUNT>0 ROLLBACK TRANSACTION;
 THROW;
END CATCH;
GO
