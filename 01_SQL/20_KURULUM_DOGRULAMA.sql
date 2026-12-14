-- Kurulumdan sonra salt okunur kontrol. Yeni ve boş kullanıcı tablosu olan kurulum için.
USE [TeknikServisDB_Revize1];
GO
SELECT DB_NAME() AS Veritabani,
    (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped = 0) AS TabloSayisi,
    (SELECT COUNT(*) FROM sys.views WHERE is_ms_shipped = 0) AS ViewSayisi,
    (SELECT COUNT(*) FROM sys.triggers WHERE parent_class = 1 AND is_disabled = 0 AND is_ms_shipped = 0) AS AktifTriggerSayisi,
    (SELECT COUNT(*) FROM sys.sequences) AS SequenceSayisi,
    (SELECT COUNT(*) FROM sys.procedures WHERE is_ms_shipped = 0) AS ProcedureSayisi;
GO
SELECT * FROM dbo.vw_AnaSayfa;
SELECT COUNT(*) AS BorcGorunumuSatirSayisi FROM dbo.vw_ServisBorcDurumu;
EXEC dbo.sp_MusteriServisGecmisi @MusteriID = 1;
GO
DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS;
GO
