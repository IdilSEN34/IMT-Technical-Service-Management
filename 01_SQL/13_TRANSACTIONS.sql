-- İMT Teknik Servis | Güncel 14.12.2026 betiğinden ayrıldı.
USE [TeknikServisDB_Revize1];
GO
SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;
GO
-- Birden çok işlemin atomikliği; başarılı örnek de ROLLBACK ile bitiyor.
SET XACT_ABORT ON;
BEGIN TRY
 BEGIN TRANSACTION;
 DECLARE @Yeni TABLE (CihazID int);
 INSERT dbo.Cihazlar(MusteriID,CihazTuru,Marka,Model,SeriNo)
 OUTPUT inserted.CihazID INTO @Yeni
 VALUES(1,N'Laptop',N'Demo',N'Model1',N'TEST-'+CONVERT(nvarchar(36),NEWID()));
 INSERT dbo.Garantiler(CihazID,SatinAlmaTarihi,GarantiBitisTarihi)
 SELECT CihazID,CAST(GETDATE() AS date),DATEADD(year,2,CAST(GETDATE() AS date)) FROM @Yeni;
 SELECT c.*,g.GarantiBitisTarihi FROM dbo.Cihazlar c JOIN dbo.Garantiler g ON c.CihazID=g.CihazID JOIN @Yeni n ON n.CihazID=c.CihazID;
 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
 IF @@TRANCOUNT>0 ROLLBACK TRANSACTION;
 THROW;
END CATCH;
GO
-- Sequence değerleri rollback ile geri alınmaz. Test DB üzerinde çalıştırın.
