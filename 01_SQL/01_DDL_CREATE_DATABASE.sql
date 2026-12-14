-- İMT Teknik Servis | Güncel 14.12.2026 betiğinden ayrıldı.
-- Yalnızca yeni kurulum. Var olan veritabanı silinmez.
USE master;
GO
IF DB_ID(N'TeknikServisDB_Revize1') IS NOT NULL
    THROW 50000,N'Veritabanı zaten mevcut; mevcut sistemde çalıştırmayınız.',1;
CREATE DATABASE [TeknikServisDB_Revize1];
GO
