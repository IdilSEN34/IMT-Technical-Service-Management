-- İMT Teknik Servis - tam kurulum V3 (final teslim)
-- IDENTITY_INSERT ve ilgili INSERT komutları aynı dinamik SQL çağrısında çalışır.
-- Aynı isimli veritabanı varsa durur; mevcut veritabanının üzerine yazmaz.
-- Tek seferde, hiçbir satırı seçmeden F5. Yeni veritabanı oluşturur.
USE master;
SET NOCOUNT ON;
SET IMPLICIT_TRANSACTIONS OFF;
IF @@TRANCOUNT <> 0
    THROW 50000, N'Açık transaction var. Yeni sorgu sekmesinde çalıştırın.', 1;
IF DB_ID(N'TeknikServisDB_Revize1') IS NOT NULL
    THROW 50000, N'Veritabanı zaten mevcut. Üzerine yazılmadı.', 1;

DECLARE @Adim NVARCHAR(250) = N'Veritabanı oluşturma';
DECLARE @Komut NVARCHAR(MAX) = N'CREATE DATABASE [TeknikServisDB_Revize1]';
DECLARE @Calistir NVARCHAR(MAX) = N'USE [TeknikServisDB_Revize1]; EXEC sys.sp_executesql @Sorgu;';
BEGIN TRY
    EXEC sys.sp_executesql @Komut;
    SET XACT_ABORT ON;
    SET ANSI_NULLS ON;
    SET QUOTED_IDENTIFIER ON;
    SET ANSI_PADDING ON;
    SET ANSI_WARNINGS ON;
    SET ARITHABORT ON;
    SET CONCAT_NULL_YIELDS_NULL ON;
    SET NUMERIC_ROUNDABORT OFF;
    BEGIN TRANSACTION;
    PRINT N'Aşama 1: 1/244 - CREATE TABLE [dbo].[Servis_Kayitlari](';
    SET @Adim = N'1/244 - CREATE TABLE [dbo].[Servis_Kayitlari](';
    SET @Komut = N'CREATE TABLE [dbo].[Servis_Kayitlari](
	[ServisID] [int] NOT NULL,
	[CihazID] [int] NOT NULL,
	[TeknisyenID] [int] NOT NULL,
	[ArizaAciklamasi] [nvarchar](255) NOT NULL,
	[KabulTarihi] [date] NOT NULL,
	[TeslimTarihi] [date] NULL,
	[Durum] [nvarchar](30) NOT NULL,
	[IscilikUcreti] [decimal](10, 2) NOT NULL,
	[GarantiKapsaminda] [bit] NULL,
	[OnarimAciklamasi] [nvarchar](500) NULL,
	[FizikselDurum] [nvarchar](500) NULL,
	[TeslimAlinanAksesuarlar] [nvarchar](500) NULL,
	[TahminiTeslimTarihi] [date] NULL,
	[MusteriNotu] [nvarchar](500) NULL,
	[Oncelik] [nvarchar](15) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ServisID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'2/244 - CREATE TABLE [dbo].[Servis_Parcalari](';
    SET @Komut = N'CREATE TABLE [dbo].[Servis_Parcalari](
	[ServisID] [int] NOT NULL,
	[ParcaID] [int] NOT NULL,
	[Adet] [int] NOT NULL,
	[BirimFiyat] [decimal](10, 2) NOT NULL,
	[Tutar]  AS (CONVERT([decimal](21,2),[Adet]*[BirimFiyat])),
PRIMARY KEY CLUSTERED 
(
	[ServisID] ASC,
	[ParcaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'3/244 - CREATE TABLE [dbo].[Odemeler](';
    SET @Komut = N'CREATE TABLE [dbo].[Odemeler](
	[OdemeID] [int] NOT NULL,
	[ServisID] [int] NOT NULL,
	[OdemeTarihi] [date] NOT NULL,
	[OdemeTutari] [decimal](10, 2) NOT NULL,
	[OdemeTuru] [nvarchar](30) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[OdemeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'4/244 - CREATE TABLE [dbo].[Musteriler](';
    SET @Komut = N'CREATE TABLE [dbo].[Musteriler](
	[MusteriID] [int] NOT NULL,
	[Ad] [nvarchar](50) NOT NULL,
	[Soyad] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MusteriID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'5/244 - CREATE TABLE [dbo].[Cihazlar](';
    SET @Komut = N'CREATE TABLE [dbo].[Cihazlar](
	[CihazID] [int] NOT NULL,
	[MusteriID] [int] NOT NULL,
	[CihazTuru] [nvarchar](50) NOT NULL,
	[Marka] [nvarchar](50) NOT NULL,
	[Model] [nvarchar](50) NOT NULL,
	[SeriNo] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[CihazID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'6/244 - CREATE TABLE [dbo].[Teknisyenler](';
    SET @Komut = N'CREATE TABLE [dbo].[Teknisyenler](
	[TeknisyenID] [int] NOT NULL,
	[Ad] [nvarchar](50) NOT NULL,
	[Soyad] [nvarchar](50) NOT NULL,
	[Telefon] [nvarchar](20) NOT NULL,
	[UzmanlikAlani] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[TeknisyenID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'7/244 - CREATE TABLE [dbo].[Garantiler](';
    SET @Komut = N'CREATE TABLE [dbo].[Garantiler](
	[CihazID] [int] NOT NULL,
	[SatinAlmaTarihi] [date] NOT NULL,
	[GarantiBitisTarihi] [date] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[CihazID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'8/244 - CREATE TABLE [dbo].[Yedek_Parcalar](';
    SET @Komut = N'CREATE TABLE [dbo].[Yedek_Parcalar](
	[ParcaID] [int] NOT NULL,
	[ParcaAdi] [nvarchar](100) NOT NULL,
	[BirimFiyat] [decimal](10, 2) NOT NULL,
	[StokMiktari] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ParcaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'9/244 - CREATE TABLE [dbo].[Roller](';
    SET @Komut = N'CREATE TABLE [dbo].[Roller](
	[RolID] [int] IDENTITY(1,1) NOT NULL,
	[RolAdi] [nvarchar](30) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[RolID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'10/244 - CREATE TABLE [dbo].[Kullanicilar](';
    SET @Komut = N'CREATE TABLE [dbo].[Kullanicilar](
	[KullaniciID] [int] IDENTITY(1,1) NOT NULL,
	[RolID] [int] NOT NULL,
	[TeknisyenID] [int] NULL,
	[Ad] [nvarchar](50) NOT NULL,
	[Soyad] [nvarchar](50) NOT NULL,
	[KullaniciAdi] [nvarchar](50) NOT NULL,
	[SifreHash] [varbinary](32) NOT NULL,
	[SifreSalt] [varbinary](32) NOT NULL,
	[SifreIterasyon] [int] NOT NULL,
	[AktifMi] [bit] NOT NULL,
	[OlusturmaTarihi] [datetime2](0) NOT NULL,
	[SonGirisTarihi] [datetime2](0) NULL,
PRIMARY KEY CLUSTERED 
(
	[KullaniciID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'11/244 - CREATE TABLE [dbo].[Giris_Gecmisi](';
    SET @Komut = N'CREATE TABLE [dbo].[Giris_Gecmisi](
	[GirisID] [int] IDENTITY(1,1) NOT NULL,
	[KullaniciID] [int] NULL,
	[DenenenKullaniciAdi] [nvarchar](50) NOT NULL,
	[GirisTarihi] [datetime2](0) NOT NULL,
	[BasariliMi] [bit] NOT NULL,
	[Aciklama] [nvarchar](150) NULL,
PRIMARY KEY CLUSTERED 
(
	[GirisID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'12/244 - CREATE TABLE [dbo].[Musteri_Adresleri](';
    SET @Komut = N'CREATE TABLE [dbo].[Musteri_Adresleri](
	[AdresID] [int] IDENTITY(1,1) NOT NULL,
	[MusteriID] [int] NOT NULL,
	[AdresTuru] [nvarchar](20) NOT NULL,
	[Il] [nvarchar](50) NOT NULL,
	[Ilce] [nvarchar](50) NOT NULL,
	[Mahalle] [nvarchar](100) NULL,
	[CaddeSokak] [nvarchar](100) NULL,
	[BinaNo] [nvarchar](10) NULL,
	[DaireNo] [nvarchar](10) NULL,
	[PostaKodu] [nvarchar](5) NULL,
PRIMARY KEY CLUSTERED 
(
	[AdresID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'13/244 - CREATE TABLE [dbo].[Musteri_Iletisim](';
    SET @Komut = N'CREATE TABLE [dbo].[Musteri_Iletisim](
	[IletisimID] [int] IDENTITY(1,1) NOT NULL,
	[MusteriID] [int] NOT NULL,
	[Tur] [nvarchar](20) NOT NULL,
	[Deger] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IletisimID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'14/244 - CREATE TABLE [dbo].[Servis_Durum_Gecmisi](';
    SET @Komut = N'CREATE TABLE [dbo].[Servis_Durum_Gecmisi](
	[GecmisID] [int] IDENTITY(1,1) NOT NULL,
	[ServisID] [int] NOT NULL,
	[EskiDurum] [nvarchar](30) NULL,
	[YeniDurum] [nvarchar](30) NOT NULL,
	[DegisimTarihi] [datetime2](0) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[GecmisID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    PRINT N'Aşama 15: 15/244 - CREATE SEQUENCE [dbo].[seq_CihazID]';
    SET @Adim = N'15/244 - CREATE SEQUENCE [dbo].[seq_CihazID]';
    SET @Komut = N'CREATE SEQUENCE [dbo].[seq_CihazID] 
 AS [int]
 START WITH 17
 INCREMENT BY 1
 MINVALUE -2147483648
 MAXVALUE 2147483647
 CACHE';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'16/244 - CREATE SEQUENCE [dbo].[seq_MusteriID]';
    SET @Komut = N'CREATE SEQUENCE [dbo].[seq_MusteriID] 
 AS [int]
 START WITH 8
 INCREMENT BY 1
 MINVALUE -2147483648
 MAXVALUE 2147483647
 CACHE';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'17/244 - CREATE SEQUENCE [dbo].[seq_OdemeID]';
    SET @Komut = N'CREATE SEQUENCE [dbo].[seq_OdemeID] 
 AS [int]
 START WITH 12
 INCREMENT BY 1
 MINVALUE -2147483648
 MAXVALUE 2147483647
 CACHE';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'18/244 - CREATE SEQUENCE [dbo].[seq_ParcaID]';
    SET @Komut = N'CREATE SEQUENCE [dbo].[seq_ParcaID] 
 AS [int]
 START WITH 8
 INCREMENT BY 1
 MINVALUE -2147483648
 MAXVALUE 2147483647
 CACHE';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'19/244 - CREATE SEQUENCE [dbo].[seq_ServisID]';
    SET @Komut = N'CREATE SEQUENCE [dbo].[seq_ServisID] 
 AS [int]
 START WITH 115
 INCREMENT BY 1
 MINVALUE -2147483648
 MAXVALUE 2147483647
 CACHE';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'20/244 - CREATE SEQUENCE [dbo].[seq_TeknisyenID]';
    SET @Komut = N'CREATE SEQUENCE [dbo].[seq_TeknisyenID] 
 AS [int]
 START WITH 6
 INCREMENT BY 1
 MINVALUE -2147483648
 MAXVALUE 2147483647
 CACHE';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    PRINT N'Aşama 21: 21/244 - ALTER TABLE [dbo].[Cihazlar]';
    SET @Adim = N'21/244 - ALTER TABLE [dbo].[Cihazlar]';
    SET @Komut = N'ALTER TABLE [dbo].[Cihazlar] ADD UNIQUE NONCLUSTERED 
(
	[SeriNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'22/244 - ALTER TABLE [dbo].[Kullanicilar]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar] ADD  CONSTRAINT [UQ_Kullanici_KullaniciAdi] UNIQUE NONCLUSTERED 
(
	[KullaniciAdi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'23/244 - ALTER TABLE [dbo].[Musteri_Iletisim]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteri_Iletisim] ADD UNIQUE NONCLUSTERED 
(
	[MusteriID] ASC,
	[Tur] ASC,
	[Deger] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'24/244 - ALTER TABLE [dbo].[Roller]';
    SET @Komut = N'ALTER TABLE [dbo].[Roller] ADD UNIQUE NONCLUSTERED 
(
	[RolAdi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'25/244 - ALTER TABLE [dbo].[Cihazlar]';
    SET @Komut = N'ALTER TABLE [dbo].[Cihazlar] ADD  CONSTRAINT [DF_CihazID]  DEFAULT (NEXT VALUE FOR [seq_CihazID]) FOR [CihazID]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'26/244 - ALTER TABLE [dbo].[Giris_Gecmisi]';
    SET @Komut = N'ALTER TABLE [dbo].[Giris_Gecmisi] ADD  DEFAULT (sysdatetime()) FOR [GirisTarihi]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'27/244 - ALTER TABLE [dbo].[Kullanicilar]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar] ADD  DEFAULT ((600000)) FOR [SifreIterasyon]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'28/244 - ALTER TABLE [dbo].[Kullanicilar]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar] ADD  DEFAULT ((1)) FOR [AktifMi]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'29/244 - ALTER TABLE [dbo].[Kullanicilar]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar] ADD  DEFAULT (sysdatetime()) FOR [OlusturmaTarihi]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'30/244 - ALTER TABLE [dbo].[Musteriler]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteriler] ADD  CONSTRAINT [DF_MusteriID]  DEFAULT (NEXT VALUE FOR [seq_MusteriID]) FOR [MusteriID]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'31/244 - ALTER TABLE [dbo].[Odemeler]';
    SET @Komut = N'ALTER TABLE [dbo].[Odemeler] ADD  CONSTRAINT [DF_OdemeID]  DEFAULT (NEXT VALUE FOR [seq_OdemeID]) FOR [OdemeID]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'32/244 - ALTER TABLE [dbo].[Servis_Durum_Gecmisi]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Durum_Gecmisi] ADD  DEFAULT (sysdatetime()) FOR [DegisimTarihi]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'33/244 - ALTER TABLE [dbo].[Servis_Kayitlari]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Kayitlari] ADD  CONSTRAINT [DF_ServisID]  DEFAULT (NEXT VALUE FOR [seq_ServisID]) FOR [ServisID]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'34/244 - ALTER TABLE [dbo].[Servis_Kayitlari]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Kayitlari] ADD  CONSTRAINT [DF_Servis_Oncelik]  DEFAULT (N''Normal'') FOR [Oncelik]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'35/244 - ALTER TABLE [dbo].[Teknisyenler]';
    SET @Komut = N'ALTER TABLE [dbo].[Teknisyenler] ADD  CONSTRAINT [DF_TeknisyenID]  DEFAULT (NEXT VALUE FOR [seq_TeknisyenID]) FOR [TeknisyenID]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'36/244 - ALTER TABLE [dbo].[Yedek_Parcalar]';
    SET @Komut = N'ALTER TABLE [dbo].[Yedek_Parcalar] ADD  CONSTRAINT [DF_ParcaID]  DEFAULT (NEXT VALUE FOR [seq_ParcaID]) FOR [ParcaID]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'37/244 - ALTER TABLE [dbo].[Cihazlar]';
    SET @Komut = N'ALTER TABLE [dbo].[Cihazlar]  WITH CHECK ADD FOREIGN KEY([MusteriID])
REFERENCES [dbo].[Musteriler] ([MusteriID])';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'38/244 - ALTER TABLE [dbo].[Garantiler]';
    SET @Komut = N'ALTER TABLE [dbo].[Garantiler]  WITH CHECK ADD FOREIGN KEY([CihazID])
REFERENCES [dbo].[Cihazlar] ([CihazID])';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'39/244 - ALTER TABLE [dbo].[Giris_Gecmisi]';
    SET @Komut = N'ALTER TABLE [dbo].[Giris_Gecmisi]  WITH CHECK ADD  CONSTRAINT [FK_GirisGecmisi_Kullanici] FOREIGN KEY([KullaniciID])
REFERENCES [dbo].[Kullanicilar] ([KullaniciID])';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'40/244 - ALTER TABLE [dbo].[Giris_Gecmisi] CHECK CONSTRAINT [FK_GirisGecmisi_Kullanici]';
    SET @Komut = N'ALTER TABLE [dbo].[Giris_Gecmisi] CHECK CONSTRAINT [FK_GirisGecmisi_Kullanici]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'41/244 - ALTER TABLE [dbo].[Kullanicilar]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [FK_Kullanici_Rol] FOREIGN KEY([RolID])
REFERENCES [dbo].[Roller] ([RolID])';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'42/244 - ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [FK_Kullanici_Rol]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [FK_Kullanici_Rol]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'43/244 - ALTER TABLE [dbo].[Kullanicilar]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [FK_Kullanici_Teknisyen] FOREIGN KEY([TeknisyenID])
REFERENCES [dbo].[Teknisyenler] ([TeknisyenID])';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'44/244 - ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [FK_Kullanici_Teknisyen]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [FK_Kullanici_Teknisyen]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'45/244 - ALTER TABLE [dbo].[Musteri_Adresleri]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteri_Adresleri]  WITH CHECK ADD FOREIGN KEY([MusteriID])
REFERENCES [dbo].[Musteriler] ([MusteriID])';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'46/244 - ALTER TABLE [dbo].[Musteri_Iletisim]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteri_Iletisim]  WITH CHECK ADD FOREIGN KEY([MusteriID])
REFERENCES [dbo].[Musteriler] ([MusteriID])';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'47/244 - ALTER TABLE [dbo].[Odemeler]';
    SET @Komut = N'ALTER TABLE [dbo].[Odemeler]  WITH CHECK ADD FOREIGN KEY([ServisID])
REFERENCES [dbo].[Servis_Kayitlari] ([ServisID])';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'48/244 - ALTER TABLE [dbo].[Servis_Durum_Gecmisi]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Durum_Gecmisi]  WITH CHECK ADD FOREIGN KEY([ServisID])
REFERENCES [dbo].[Servis_Kayitlari] ([ServisID])';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'49/244 - ALTER TABLE [dbo].[Servis_Kayitlari]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD FOREIGN KEY([CihazID])
REFERENCES [dbo].[Cihazlar] ([CihazID])';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'50/244 - ALTER TABLE [dbo].[Servis_Kayitlari]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD FOREIGN KEY([TeknisyenID])
REFERENCES [dbo].[Teknisyenler] ([TeknisyenID])';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'51/244 - ALTER TABLE [dbo].[Servis_Parcalari]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Parcalari]  WITH CHECK ADD FOREIGN KEY([ParcaID])
REFERENCES [dbo].[Yedek_Parcalar] ([ParcaID])';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'52/244 - ALTER TABLE [dbo].[Servis_Parcalari]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Parcalari]  WITH CHECK ADD FOREIGN KEY([ServisID])
REFERENCES [dbo].[Servis_Kayitlari] ([ServisID])';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'53/244 - ALTER TABLE [dbo].[Cihazlar]';
    SET @Komut = N'ALTER TABLE [dbo].[Cihazlar]  WITH CHECK ADD  CONSTRAINT [CK_Cihaz_Marka] CHECK  ((([Marka]) collate Turkish_100_BIN2 like N''%[A-Za-zÇĞİÖŞÜçğıöşü]%''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'54/244 - ALTER TABLE [dbo].[Cihazlar] CHECK CONSTRAINT [CK_Cihaz_Marka]';
    SET @Komut = N'ALTER TABLE [dbo].[Cihazlar] CHECK CONSTRAINT [CK_Cihaz_Marka]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'55/244 - ALTER TABLE [dbo].[Cihazlar]';
    SET @Komut = N'ALTER TABLE [dbo].[Cihazlar]  WITH CHECK ADD  CONSTRAINT [CK_Cihaz_Model] CHECK  ((([Model]) collate Turkish_100_BIN2 like N''%[A-Za-z0-9ÇĞİÖŞÜçğıöşü]%''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'56/244 - ALTER TABLE [dbo].[Cihazlar] CHECK CONSTRAINT [CK_Cihaz_Model]';
    SET @Komut = N'ALTER TABLE [dbo].[Cihazlar] CHECK CONSTRAINT [CK_Cihaz_Model]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'57/244 - ALTER TABLE [dbo].[Cihazlar]';
    SET @Komut = N'ALTER TABLE [dbo].[Cihazlar]  WITH CHECK ADD  CONSTRAINT [CK_Cihaz_SeriNo] CHECK  ((([SeriNo]) collate Turkish_100_BIN2 like N''%[A-Za-z0-9ÇĞİÖŞÜçğıöşü]%''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'58/244 - ALTER TABLE [dbo].[Cihazlar] CHECK CONSTRAINT [CK_Cihaz_SeriNo]';
    SET @Komut = N'ALTER TABLE [dbo].[Cihazlar] CHECK CONSTRAINT [CK_Cihaz_SeriNo]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'59/244 - ALTER TABLE [dbo].[Cihazlar]';
    SET @Komut = N'ALTER TABLE [dbo].[Cihazlar]  WITH CHECK ADD  CONSTRAINT [CK_Cihaz_Tur] CHECK  ((([CihazTuru]) collate Turkish_100_BIN2 like N''%[A-Za-zÇĞİÖŞÜçğıöşü]%''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'60/244 - ALTER TABLE [dbo].[Cihazlar] CHECK CONSTRAINT [CK_Cihaz_Tur]';
    SET @Komut = N'ALTER TABLE [dbo].[Cihazlar] CHECK CONSTRAINT [CK_Cihaz_Tur]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'61/244 - ALTER TABLE [dbo].[Garantiler]';
    SET @Komut = N'ALTER TABLE [dbo].[Garantiler]  WITH CHECK ADD CHECK  (([GarantiBitisTarihi]>=[SatinAlmaTarihi]))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'62/244 - ALTER TABLE [dbo].[Giris_Gecmisi]';
    SET @Komut = N'ALTER TABLE [dbo].[Giris_Gecmisi]  WITH CHECK ADD  CONSTRAINT [CK_GirisGecmisi_Basarili] CHECK  (([BasariliMi]=(0) OR [KullaniciID] IS NOT NULL))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'63/244 - ALTER TABLE [dbo].[Giris_Gecmisi] CHECK CONSTRAINT [CK_GirisGecmisi_Basarili]';
    SET @Komut = N'ALTER TABLE [dbo].[Giris_Gecmisi] CHECK CONSTRAINT [CK_GirisGecmisi_Basarili]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'64/244 - ALTER TABLE [dbo].[Kullanicilar]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [CK_Kullanici_Ad] CHECK  ((len(Trim([Ad]))>(0)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'65/244 - ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_Ad]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_Ad]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'66/244 - ALTER TABLE [dbo].[Kullanicilar]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [CK_Kullanici_KullaniciAdi] CHECK  ((len([KullaniciAdi])>=(4) AND NOT [KullaniciAdi] like N''% %''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'67/244 - ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_KullaniciAdi]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_KullaniciAdi]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'68/244 - ALTER TABLE [dbo].[Kullanicilar]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [CK_Kullanici_RolTeknisyen] CHECK  (([RolID]=(3) AND [TeknisyenID] IS NOT NULL OR ([RolID]=(2) OR [RolID]=(1)) AND [TeknisyenID] IS NULL))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'69/244 - ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_RolTeknisyen]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_RolTeknisyen]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'70/244 - ALTER TABLE [dbo].[Kullanicilar]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [CK_Kullanici_SifreIterasyon] CHECK  (([SifreIterasyon]>=(600000)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'71/244 - ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_SifreIterasyon]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_SifreIterasyon]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'72/244 - ALTER TABLE [dbo].[Kullanicilar]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [CK_Kullanici_SifreUzunluk] CHECK  ((datalength([SifreHash])=(32) AND datalength([SifreSalt])=(32)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'73/244 - ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_SifreUzunluk]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_SifreUzunluk]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'74/244 - ALTER TABLE [dbo].[Kullanicilar]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [CK_Kullanici_Soyad] CHECK  ((len(Trim([Soyad]))>(0)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'75/244 - ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_Soyad]';
    SET @Komut = N'ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_Soyad]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'76/244 - ALTER TABLE [dbo].[Musteri_Adresleri]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteri_Adresleri]  WITH CHECK ADD CHECK  (([AdresTuru]=N''Diğer'' OR [AdresTuru]=N''İş'' OR [AdresTuru]=N''Ev''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'77/244 - ALTER TABLE [dbo].[Musteri_Adresleri]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteri_Adresleri]  WITH CHECK ADD  CONSTRAINT [CK_Adres_Il] CHECK  ((len(Trim([Il]))>(0)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'78/244 - ALTER TABLE [dbo].[Musteri_Adresleri] CHECK CONSTRAINT [CK_Adres_Il]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteri_Adresleri] CHECK CONSTRAINT [CK_Adres_Il]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'79/244 - ALTER TABLE [dbo].[Musteri_Adresleri]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteri_Adresleri]  WITH CHECK ADD  CONSTRAINT [CK_Adres_Ilce] CHECK  ((len(Trim([Ilce]))>(0)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'80/244 - ALTER TABLE [dbo].[Musteri_Adresleri] CHECK CONSTRAINT [CK_Adres_Ilce]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteri_Adresleri] CHECK CONSTRAINT [CK_Adres_Ilce]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'81/244 - ALTER TABLE [dbo].[Musteri_Adresleri]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteri_Adresleri]  WITH CHECK ADD  CONSTRAINT [CK_Adres_PostaKodu] CHECK  (([PostaKodu] IS NULL OR datalength([PostaKodu])=(10) AND NOT ([PostaKodu]) collate Turkish_100_BIN2 like N''%[^0-9]%''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'82/244 - ALTER TABLE [dbo].[Musteri_Adresleri] CHECK CONSTRAINT [CK_Adres_PostaKodu]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteri_Adresleri] CHECK CONSTRAINT [CK_Adres_PostaKodu]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'83/244 - ALTER TABLE [dbo].[Musteri_Iletisim]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteri_Iletisim]  WITH CHECK ADD CHECK  ((len(ltrim(rtrim([Deger])))>(0)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'84/244 - ALTER TABLE [dbo].[Musteri_Iletisim]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteri_Iletisim]  WITH CHECK ADD CHECK  (([Tur]=N''E-posta'' OR [Tur]=N''Telefon''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'85/244 - ALTER TABLE [dbo].[Musteriler]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteriler]  WITH CHECK ADD  CONSTRAINT [CK_Musteri_Ad] CHECK  ((len(Trim([Ad]))>(0) AND NOT ([Ad]) collate Turkish_100_BIN2 like N''%[0-9]%'' AND NOT ([Ad]) collate Turkish_100_BIN2 like N''%[^A-Za-zÇĞİÖŞÜçğıöşü ''''\-]%'' escape N''\''  AND ([Ad]) collate Turkish_100_BIN2 like N''%[A-Za-zÇĞİÖŞÜçğıöşü]%''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'86/244 - ALTER TABLE [dbo].[Musteriler] CHECK CONSTRAINT [CK_Musteri_Ad]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteriler] CHECK CONSTRAINT [CK_Musteri_Ad]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'87/244 - ALTER TABLE [dbo].[Musteriler]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteriler]  WITH CHECK ADD  CONSTRAINT [CK_Musteri_Soyad] CHECK  ((len(Trim([Soyad]))>(0) AND NOT ([Soyad]) collate Turkish_100_BIN2 like N''%[0-9]%'' AND NOT ([Soyad]) collate Turkish_100_BIN2 like N''%[^A-Za-zÇĞİÖŞÜçğıöşü ''''\-]%'' escape N''\''  AND ([Soyad]) collate Turkish_100_BIN2 like N''%[A-Za-zÇĞİÖŞÜçğıöşü]%''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'88/244 - ALTER TABLE [dbo].[Musteriler] CHECK CONSTRAINT [CK_Musteri_Soyad]';
    SET @Komut = N'ALTER TABLE [dbo].[Musteriler] CHECK CONSTRAINT [CK_Musteri_Soyad]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'89/244 - ALTER TABLE [dbo].[Odemeler]';
    SET @Komut = N'ALTER TABLE [dbo].[Odemeler]  WITH CHECK ADD CHECK  (([OdemeTutari]>(0)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'90/244 - ALTER TABLE [dbo].[Roller]';
    SET @Komut = N'ALTER TABLE [dbo].[Roller]  WITH CHECK ADD  CONSTRAINT [CK_Roller_RolAdi] CHECK  (([RolAdi]=N''Teknisyen'' OR [RolAdi]=N''Personel'' OR [RolAdi]=N''Yönetici''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'91/244 - ALTER TABLE [dbo].[Roller] CHECK CONSTRAINT [CK_Roller_RolAdi]';
    SET @Komut = N'ALTER TABLE [dbo].[Roller] CHECK CONSTRAINT [CK_Roller_RolAdi]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'92/244 - ALTER TABLE [dbo].[Servis_Durum_Gecmisi]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Durum_Gecmisi]  WITH CHECK ADD CHECK  (([EskiDurum]=N''Tamamlandı'' OR [EskiDurum]=N''Onarımda'' OR [EskiDurum]=N''Bekliyor''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'93/244 - ALTER TABLE [dbo].[Servis_Durum_Gecmisi]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Durum_Gecmisi]  WITH CHECK ADD CHECK  (([YeniDurum]=N''Tamamlandı'' OR [YeniDurum]=N''Onarımda'' OR [YeniDurum]=N''Bekliyor''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'94/244 - ALTER TABLE [dbo].[Servis_Durum_Gecmisi]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Durum_Gecmisi]  WITH CHECK ADD CHECK  (([EskiDurum] IS NULL OR [EskiDurum]<>[YeniDurum]))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'95/244 - ALTER TABLE [dbo].[Servis_Kayitlari]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD CHECK  (([Durum]=N''Tamamlandı'' OR [Durum]=N''Onarımda'' OR [Durum]=N''Bekliyor''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'96/244 - ALTER TABLE [dbo].[Servis_Kayitlari]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD CHECK  (([IscilikUcreti]>=(0)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'97/244 - ALTER TABLE [dbo].[Servis_Kayitlari]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD CHECK  (([TeslimTarihi] IS NULL OR [TeslimTarihi]>=[KabulTarihi]))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'98/244 - ALTER TABLE [dbo].[Servis_Kayitlari]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD CHECK  (([Durum]=N''Tamamlandı'' AND [TeslimTarihi] IS NOT NULL OR [Durum]<>N''Tamamlandı'' AND [TeslimTarihi] IS NULL))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'99/244 - ALTER TABLE [dbo].[Servis_Kayitlari]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD  CONSTRAINT [CK_Servis_Oncelik] CHECK  (([Oncelik]=N''Acil'' OR [Oncelik]=N''Yüksek'' OR [Oncelik]=N''Normal'' OR [Oncelik]=N''Düşük''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'100/244 - ALTER TABLE [dbo].[Servis_Kayitlari] CHECK CONSTRAINT [CK_Servis_Oncelik]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Kayitlari] CHECK CONSTRAINT [CK_Servis_Oncelik]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'101/244 - ALTER TABLE [dbo].[Servis_Kayitlari]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD  CONSTRAINT [CK_Servis_TahminiTeslim] CHECK  (([TahminiTeslimTarihi] IS NULL OR [TahminiTeslimTarihi]>=[KabulTarihi]))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'102/244 - ALTER TABLE [dbo].[Servis_Kayitlari] CHECK CONSTRAINT [CK_Servis_TahminiTeslim]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Kayitlari] CHECK CONSTRAINT [CK_Servis_TahminiTeslim]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'103/244 - ALTER TABLE [dbo].[Servis_Parcalari]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Parcalari]  WITH CHECK ADD CHECK  (([BirimFiyat]>=(0)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'104/244 - ALTER TABLE [dbo].[Servis_Parcalari]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Parcalari]  WITH CHECK ADD CHECK  (([Adet]>(0)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'105/244 - ALTER TABLE [dbo].[Teknisyenler]';
    SET @Komut = N'ALTER TABLE [dbo].[Teknisyenler]  WITH CHECK ADD  CONSTRAINT [CK_Teknisyen_Ad] CHECK  ((len(Trim([Ad]))>(0) AND NOT ([Ad]) collate Turkish_100_BIN2 like N''%[0-9]%'' AND NOT ([Ad]) collate Turkish_100_BIN2 like N''%[^A-Za-zÇĞİÖŞÜçğıöşü ''''\-]%'' escape N''\''  AND ([Ad]) collate Turkish_100_BIN2 like N''%[A-Za-zÇĞİÖŞÜçğıöşü]%''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'106/244 - ALTER TABLE [dbo].[Teknisyenler] CHECK CONSTRAINT [CK_Teknisyen_Ad]';
    SET @Komut = N'ALTER TABLE [dbo].[Teknisyenler] CHECK CONSTRAINT [CK_Teknisyen_Ad]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'107/244 - ALTER TABLE [dbo].[Teknisyenler]';
    SET @Komut = N'ALTER TABLE [dbo].[Teknisyenler]  WITH CHECK ADD  CONSTRAINT [CK_Teknisyen_Soyad] CHECK  ((len(Trim([Soyad]))>(0) AND NOT ([Soyad]) collate Turkish_100_BIN2 like N''%[0-9]%'' AND NOT ([Soyad]) collate Turkish_100_BIN2 like N''%[^A-Za-zÇĞİÖŞÜçğıöşü ''''\-]%'' escape N''\''  AND ([Soyad]) collate Turkish_100_BIN2 like N''%[A-Za-zÇĞİÖŞÜçğıöşü]%''))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'108/244 - ALTER TABLE [dbo].[Teknisyenler] CHECK CONSTRAINT [CK_Teknisyen_Soyad]';
    SET @Komut = N'ALTER TABLE [dbo].[Teknisyenler] CHECK CONSTRAINT [CK_Teknisyen_Soyad]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'109/244 - ALTER TABLE [dbo].[Yedek_Parcalar]';
    SET @Komut = N'ALTER TABLE [dbo].[Yedek_Parcalar]  WITH CHECK ADD CHECK  (([BirimFiyat]>=(0)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'110/244 - ALTER TABLE [dbo].[Yedek_Parcalar]';
    SET @Komut = N'ALTER TABLE [dbo].[Yedek_Parcalar]  WITH CHECK ADD CHECK  (([StokMiktari]>=(0)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'111/244 - ALTER TABLE [dbo].[Yedek_Parcalar]';
    SET @Komut = N'ALTER TABLE [dbo].[Yedek_Parcalar]  WITH CHECK ADD  CONSTRAINT [CK_Parca_Adi] CHECK  ((len(Trim([ParcaAdi]))>(0)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'112/244 - ALTER TABLE [dbo].[Yedek_Parcalar] CHECK CONSTRAINT [CK_Parca_Adi]';
    SET @Komut = N'ALTER TABLE [dbo].[Yedek_Parcalar] CHECK CONSTRAINT [CK_Parca_Adi]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    PRINT N'Aşama 113: 113/244 - CREATE UNIQUE NONCLUSTERED INDEX [UX_Kullanici_Teknisyen]';
    SET @Adim = N'113/244 - CREATE UNIQUE NONCLUSTERED INDEX [UX_Kullanici_Teknisyen]';
    SET @Komut = N'CREATE UNIQUE NONCLUSTERED INDEX [UX_Kullanici_Teknisyen] ON [dbo].[Kullanicilar]
(
	[TeknisyenID] ASC
)
WHERE ([TeknisyenID] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    PRINT N'Aşama 114: 114/244 - SET IDENTITY_INSERT dbo.[Roller]';
    SET @Adim = N'114-118/244 - Roller: IDENTITY_INSERT ve veriler';
    SET @Komut = N'SET IDENTITY_INSERT dbo.[Roller] ON;
INSERT [dbo].[Roller] ([RolID], [RolAdi]) VALUES (2, N''Personel'');
INSERT [dbo].[Roller] ([RolID], [RolAdi]) VALUES (3, N''Teknisyen'');
INSERT [dbo].[Roller] ([RolID], [RolAdi]) VALUES (1, N''Yönetici'');
SET IDENTITY_INSERT dbo.[Roller] OFF;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'119/244 - INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad])';
    SET @Komut = N'INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad]) VALUES (1, N''Ali'', N''Yılmaz'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'120/244 - INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad])';
    SET @Komut = N'INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad]) VALUES (2, N''Ayşe'', N''Demir'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'121/244 - INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad])';
    SET @Komut = N'INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad]) VALUES (3, N''Mehmet'', N''Kaya'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'122/244 - INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad])';
    SET @Komut = N'INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad]) VALUES (4, N''Elif'', N''Çelik'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'123/244 - INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad])';
    SET @Komut = N'INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad]) VALUES (5, N''Burak'', N''Akın'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'124/244 - INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad])';
    SET @Komut = N'INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad]) VALUES (6, N''Ahmet'', N''Öztürk'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'125/244 - INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad])';
    SET @Komut = N'INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad]) VALUES (7, N''Deniz'', N''Kaya'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'126/244 - INSERT [dbo].[Teknisyenler] ([TeknisyenID], [Ad], [Soyad], [Telefon], [UzmanlikAlani])';
    SET @Komut = N'INSERT [dbo].[Teknisyenler] ([TeknisyenID], [Ad], [Soyad], [Telefon], [UzmanlikAlani]) VALUES (1, N''Emre'', N''Şahin'', N''05000000001'', N''Bilgisayar'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'127/244 - INSERT [dbo].[Teknisyenler] ([TeknisyenID], [Ad], [Soyad], [Telefon], [UzmanlikAlani])';
    SET @Komut = N'INSERT [dbo].[Teknisyenler] ([TeknisyenID], [Ad], [Soyad], [Telefon], [UzmanlikAlani]) VALUES (2, N''Zeynep'', N''Arslan'', N''05000000002'', N''Telefon'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'128/244 - INSERT [dbo].[Teknisyenler] ([TeknisyenID], [Ad], [Soyad], [Telefon], [UzmanlikAlani])';
    SET @Komut = N'INSERT [dbo].[Teknisyenler] ([TeknisyenID], [Ad], [Soyad], [Telefon], [UzmanlikAlani]) VALUES (3, N''Can'', N''Koç'', N''05000000003'', N''Tablet'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'129/244 - INSERT [dbo].[Teknisyenler] ([TeknisyenID], [Ad], [Soyad], [Telefon], [UzmanlikAlani])';
    SET @Komut = N'INSERT [dbo].[Teknisyenler] ([TeknisyenID], [Ad], [Soyad], [Telefon], [UzmanlikAlani]) VALUES (5, N''Kerem'', N''Akın'', N''05000000005'', N''Anakart Mimarisi'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'130/244 - INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari])';
    SET @Komut = N'INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari]) VALUES (1, N''Fan'', CAST(600.00 AS Decimal(10, 2)), 12)';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'131/244 - INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari])';
    SET @Komut = N'INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari]) VALUES (2, N''Termal macun'', CAST(150.00 AS Decimal(10, 2)), 20)';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'132/244 - INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari])';
    SET @Komut = N'INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari]) VALUES (3, N''Ekran'', CAST(2000.00 AS Decimal(10, 2)), 5)';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'133/244 - INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari])';
    SET @Komut = N'INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari]) VALUES (4, N''SSD'', CAST(1200.00 AS Decimal(10, 2)), 7)';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'134/244 - INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari])';
    SET @Komut = N'INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari]) VALUES (5, N''Batarya'', CAST(900.00 AS Decimal(10, 2)), 9)';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'135/244 - INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari])';
    SET @Komut = N'INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari]) VALUES (6, N''Ekran Kartı'', CAST(80.00 AS Decimal(10, 2)), 1)';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'136/244 - INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari])';
    SET @Komut = N'INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari]) VALUES (7, N''RAM 16Gb'', CAST(850.00 AS Decimal(10, 2)), 10)';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'137/244 - INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo])';
    SET @Komut = N'INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (1, 1, N''Bilgisayar'', N''Acer'', N''Nitro 5'', N''AC001'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'138/244 - INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo])';
    SET @Komut = N'INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (2, 1, N''Telefon'', N''Samsung'', N''A54'', N''SA002'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'139/244 - INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo])';
    SET @Komut = N'INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (3, 2, N''Bilgisayar'', N''Lenovo'', N''IdeaPad'', N''LE003'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'140/244 - INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo])';
    SET @Komut = N'INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (4, 3, N''Bilgisayar'', N''HP'', N''Pavilion'', N''HP004'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'141/244 - INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo])';
    SET @Komut = N'INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (5, 4, N''Telefon'', N''Apple'', N''iPhone 15'', N''AP005'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'142/244 - INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo])';
    SET @Komut = N'INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (6, 5, N''Tablet'', N''Samsung'', N''Tab S9'', N''SA006'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'143/244 - INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo])';
    SET @Komut = N'INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (7, 2, N''Telefon'', N''Xiaomi'', N''Note 13'', N''XI007'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'144/244 - INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo])';
    SET @Komut = N'INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (8, 6, N''Bilgisayar'', N''Asus'', N''Vivobook'', N''AS008'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'145/244 - INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo])';
    SET @Komut = N'INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (14, 6, N''Bilgisayar'', N''errere'', N''rerre'', N''reee'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'146/244 - INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo])';
    SET @Komut = N'INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (16, 7, N''Bilgisayar'', N''Lenovo'', N''IdeaPad5'', N''TESTLEN001'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'147/244 - INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi])';
    SET @Komut = N'INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi]) VALUES (1, CAST(N''2025-01-10'' AS Date), CAST(N''2027-01-10'' AS Date))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'148/244 - INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi])';
    SET @Komut = N'INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi]) VALUES (2, CAST(N''2023-05-15'' AS Date), CAST(N''2025-05-15'' AS Date))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'149/244 - INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi])';
    SET @Komut = N'INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi]) VALUES (3, CAST(N''2026-03-20'' AS Date), CAST(N''2028-03-20'' AS Date))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'150/244 - INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi])';
    SET @Komut = N'INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi]) VALUES (5, CAST(N''2026-01-15'' AS Date), CAST(N''2028-01-15'' AS Date))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'151/244 - INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi])';
    SET @Komut = N'INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi]) VALUES (6, CAST(N''2024-01-10'' AS Date), CAST(N''2026-01-10'' AS Date))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'152/244 - INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi])';
    SET @Komut = N'INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi]) VALUES (7, CAST(N''2024-11-25'' AS Date), CAST(N''2026-11-25'' AS Date))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'153/244 - INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi])';
    SET @Komut = N'INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi]) VALUES (16, CAST(N''2026-12-13'' AS Date), CAST(N''2028-12-13'' AS Date))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'154-161/244 - Musteri_Adresleri: IDENTITY_INSERT ve veriler';
    SET @Komut = N'SET IDENTITY_INSERT dbo.[Musteri_Adresleri] ON;
INSERT [dbo].[Musteri_Adresleri] ([AdresID], [MusteriID], [AdresTuru], [Il], [Ilce], [Mahalle], [CaddeSokak], [BinaNo], [DaireNo], [PostaKodu]) VALUES (1, 1, N''Ev'', N''İstanbul'', N''Kadıköy'', N''Örnek Mahalle'', N''Örnek Sokak'', N''1'', N''1'', N''34700'');
INSERT [dbo].[Musteri_Adresleri] ([AdresID], [MusteriID], [AdresTuru], [Il], [Ilce], [Mahalle], [CaddeSokak], [BinaNo], [DaireNo], [PostaKodu]) VALUES (2, 2, N''Ev'', N''İstanbul'', N''Kadıköy'', N''Örnek Mahalle'', N''Örnek Sokak'', N''2'', N''1'', N''34700'');
INSERT [dbo].[Musteri_Adresleri] ([AdresID], [MusteriID], [AdresTuru], [Il], [Ilce], [Mahalle], [CaddeSokak], [BinaNo], [DaireNo], [PostaKodu]) VALUES (3, 3, N''Diğer'', N''İstanbul'', N''Kadıköy'', N''Örnek Mahalle'', N''Örnek Sokak'', N''3'', N''1'', N''34700'');
INSERT [dbo].[Musteri_Adresleri] ([AdresID], [MusteriID], [AdresTuru], [Il], [Ilce], [Mahalle], [CaddeSokak], [BinaNo], [DaireNo], [PostaKodu]) VALUES (4, 4, N''Diğer'', N''İstanbul'', N''Kadıköy'', N''Örnek Mahalle'', N''Örnek Sokak'', N''4'', N''1'', N''34700'');
INSERT [dbo].[Musteri_Adresleri] ([AdresID], [MusteriID], [AdresTuru], [Il], [Ilce], [Mahalle], [CaddeSokak], [BinaNo], [DaireNo], [PostaKodu]) VALUES (5, 1, N''İş'', N''İstanbul'', N''Kadıköy'', N''Örnek Mahalle'', N''Örnek Sokak'', N''5'', N''1'', N''34700'');
INSERT [dbo].[Musteri_Adresleri] ([AdresID], [MusteriID], [AdresTuru], [Il], [Ilce], [Mahalle], [CaddeSokak], [BinaNo], [DaireNo], [PostaKodu]) VALUES (6, 7, N''Ev'', N''İstanbul'', N''Kadıköy'', N''Örnek Mahalle'', N''Örnek Sokak'', N''6'', N''1'', N''34700'');
SET IDENTITY_INSERT dbo.[Musteri_Adresleri] OFF;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'162-177/244 - Musteri_Iletisim: IDENTITY_INSERT ve veriler';
    SET @Komut = N'SET IDENTITY_INSERT dbo.[Musteri_Iletisim] ON;
INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (4, 1, N''E-posta'', N''demo4@example.invalid'');
INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (5, 1, N''E-posta'', N''demo5@example.invalid'');
INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (1, 1, N''Telefon'', N''05000010001'');
INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (2, 1, N''Telefon'', N''05000010002'');
INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (3, 1, N''Telefon'', N''05000010003'');
INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (7, 2, N''E-posta'', N''demo7@example.invalid'');
INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (6, 2, N''Telefon'', N''05000010006'');
INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (8, 3, N''Telefon'', N''05000010008'');
INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (10, 4, N''E-posta'', N''demo10@example.invalid'');
INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (9, 4, N''Telefon'', N''05000010009'');
INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (11, 5, N''Telefon'', N''05000010011'');
INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (14, 7, N''E-posta'', N''demo14@example.invalid'');
INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (12, 7, N''Telefon'', N''05000010012'');
INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (13, 7, N''Telefon'', N''05000010013'');
SET IDENTITY_INSERT dbo.[Musteri_Iletisim] OFF;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'178/244 - INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsa';
    SET @Komut = N'INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (101, 1, 1, N''Fan arızası'', CAST(N''2026-11-01'' AS Date), CAST(N''2026-11-03'' AS Date), N''Tamamlandı'', CAST(400.00 AS Decimal(10, 2)), 1, N''Fan değiştirildi ve termal bakım yapıldı.'', NULL, NULL, NULL, NULL, N''Normal'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'179/244 - INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsa';
    SET @Komut = N'INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (102, 2, 2, N''Ekran kırılması'', CAST(N''2026-11-05'' AS Date), NULL, N''Onarımda'', CAST(500.00 AS Decimal(10, 2)), 0, NULL, NULL, NULL, NULL, NULL, N''Normal'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'180/244 - INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsa';
    SET @Komut = N'INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (103, 3, 1, N''Sıvı teması'', CAST(N''2026-11-06'' AS Date), CAST(N''2026-11-08'' AS Date), N''Tamamlandı'', CAST(300.00 AS Decimal(10, 2)), 0, N''Sıvı teması sonrası anakart temizliği ve fan bakımı yapıldı.'', NULL, NULL, NULL, NULL, N''Normal'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'181/244 - INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsa';
    SET @Komut = N'INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (104, 1, 1, N''Disk arızası'', CAST(N''2026-11-20'' AS Date), NULL, N''Onarımda'', CAST(0.00 AS Decimal(10, 2)), NULL, NULL, NULL, NULL, NULL, NULL, N''Normal'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'182/244 - INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsa';
    SET @Komut = N'INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (106, 5, 2, N''Batarya arızası'', CAST(N''2026-11-25'' AS Date), NULL, N''Onarımda'', CAST(250.00 AS Decimal(10, 2)), 1, NULL, NULL, NULL, NULL, NULL, N''Normal'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'183/244 - INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsa';
    SET @Komut = N'INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (107, 6, 3, N''Ekran arızası'', CAST(N''2026-11-25'' AS Date), NULL, N''Onarımda'', CAST(350.00 AS Decimal(10, 2)), 0, NULL, NULL, NULL, NULL, NULL, N''Normal'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'184/244 - INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsa';
    SET @Komut = N'INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (108, 7, 2, N''Şarj arızası'', CAST(N''2026-11-25'' AS Date), NULL, N''Onarımda'', CAST(0.00 AS Decimal(10, 2)), 1, NULL, NULL, NULL, NULL, NULL, N''Normal'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'185/244 - INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsa';
    SET @Komut = N'INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (109, 8, 1, N''Bilgisayar açılmıyor'', CAST(N''2026-11-27'' AS Date), NULL, N''Bekliyor'', CAST(0.00 AS Decimal(10, 2)), NULL, NULL, NULL, NULL, NULL, NULL, N''Normal'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'186/244 - INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsa';
    SET @Komut = N'INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (110, 1, 1, N''Disk arızası'', CAST(N''2026-11-27'' AS Date), NULL, N''Onarımda'', CAST(500.00 AS Decimal(10, 2)), 0, NULL, NULL, NULL, NULL, NULL, N''Normal'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'187/244 - INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsa';
    SET @Komut = N'INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (111, 1, 1, N''Disk arızası'', CAST(N''2026-11-27'' AS Date), NULL, N''Onarımda'', CAST(500.00 AS Decimal(10, 2)), 0, NULL, NULL, NULL, NULL, NULL, N''Normal'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'188/244 - INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsa';
    SET @Komut = N'INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (112, 16, 1, N''Bilgisayar Açılmıyor'', CAST(N''2026-12-13'' AS Date), NULL, N''Onarımda'', CAST(500.00 AS Decimal(10, 2)), 1, N''Arızalı SSD tespit edildi. SSD değişimi yapılacak.'', N''Kasada hafif çizikler var. kullanıcı kaynaklı'', N''Şarj adaptörü'', CAST(N''2026-12-16'' AS Date), N''Dosyalar silinmemeli.'', N''Normal'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'189/244 - INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsa';
    SET @Komut = N'INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (113, 1, 3, N''ssss'', CAST(N''2026-12-13'' AS Date), NULL, N''Bekliyor'', CAST(0.00 AS Decimal(10, 2)), NULL, NULL, N''esfs'', NULL, CAST(N''2026-12-19'' AS Date), N''aeadf'', N''Normal'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'190/244 - INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsa';
    SET @Komut = N'INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (114, 16, 1, N''Klavye Çalışmıyor.'', CAST(N''2026-12-13'' AS Date), NULL, N''Onarımda'', CAST(0.00 AS Decimal(10, 2)), NULL, NULL, NULL, NULL, NULL, NULL, N''Normal'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'191/244 - INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat])';
    SET @Komut = N'INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (101, 1, 1, CAST(550.00 AS Decimal(10, 2)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'192/244 - INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat])';
    SET @Komut = N'INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (101, 2, 1, CAST(150.00 AS Decimal(10, 2)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'193/244 - INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat])';
    SET @Komut = N'INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (102, 3, 1, CAST(2000.00 AS Decimal(10, 2)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'194/244 - INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat])';
    SET @Komut = N'INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (103, 1, 1, CAST(600.00 AS Decimal(10, 2)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'195/244 - INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat])';
    SET @Komut = N'INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (103, 2, 2, CAST(150.00 AS Decimal(10, 2)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'196/244 - INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat])';
    SET @Komut = N'INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (106, 5, 1, CAST(900.00 AS Decimal(10, 2)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'197/244 - INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat])';
    SET @Komut = N'INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (107, 3, 1, CAST(1800.00 AS Decimal(10, 2)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'198/244 - INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat])';
    SET @Komut = N'INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (108, 5, 1, CAST(0.00 AS Decimal(10, 2)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'199/244 - INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat])';
    SET @Komut = N'INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (112, 4, 1, CAST(1200.00 AS Decimal(10, 2)))';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'200/244 - INSERT [dbo].[Odemeler] ([OdemeID], [ServisID], [OdemeTarihi], [OdemeTutari], [OdemeTuru])';
    SET @Komut = N'INSERT [dbo].[Odemeler] ([OdemeID], [ServisID], [OdemeTarihi], [OdemeTutari], [OdemeTuru]) VALUES (1, 102, CAST(N''2026-11-05'' AS Date), CAST(600.00 AS Decimal(10, 2)), N''Kart'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'201/244 - INSERT [dbo].[Odemeler] ([OdemeID], [ServisID], [OdemeTarihi], [OdemeTutari], [OdemeTuru])';
    SET @Komut = N'INSERT [dbo].[Odemeler] ([OdemeID], [ServisID], [OdemeTarihi], [OdemeTutari], [OdemeTuru]) VALUES (2, 102, CAST(N''2026-11-10'' AS Date), CAST(400.00 AS Decimal(10, 2)), N''Nakit'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'202/244 - INSERT [dbo].[Odemeler] ([OdemeID], [ServisID], [OdemeTarihi], [OdemeTutari], [OdemeTuru])';
    SET @Komut = N'INSERT [dbo].[Odemeler] ([OdemeID], [ServisID], [OdemeTarihi], [OdemeTutari], [OdemeTuru]) VALUES (4, 107, CAST(N''2026-11-25'' AS Date), CAST(500.00 AS Decimal(10, 2)), N''Kart'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'203/244 - INSERT [dbo].[Odemeler] ([OdemeID], [ServisID], [OdemeTarihi], [OdemeTutari], [OdemeTuru])';
    SET @Komut = N'INSERT [dbo].[Odemeler] ([OdemeID], [ServisID], [OdemeTarihi], [OdemeTutari], [OdemeTuru]) VALUES (11, 107, CAST(N''2026-12-03'' AS Date), CAST(33.00 AS Decimal(10, 2)), N''Nakit'')';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'204-221/244 - Servis_Durum_Gecmisi: IDENTITY_INSERT ve veriler';
    SET @Komut = N'SET IDENTITY_INSERT dbo.[Servis_Durum_Gecmisi] ON;
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (1, 101, NULL, N''Tamamlandı'', CAST(N''2026-11-27T14:24:44.0000000'' AS DateTime2));
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (2, 102, NULL, N''Onarımda'', CAST(N''2026-11-27T14:24:44.0000000'' AS DateTime2));
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (3, 103, NULL, N''Tamamlandı'', CAST(N''2026-11-27T14:24:44.0000000'' AS DateTime2));
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (4, 104, NULL, N''Bekliyor'', CAST(N''2026-11-27T14:24:44.0000000'' AS DateTime2));
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (6, 106, NULL, N''Onarımda'', CAST(N''2026-11-27T14:24:44.0000000'' AS DateTime2));
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (7, 107, NULL, N''Onarımda'', CAST(N''2026-11-27T14:24:44.0000000'' AS DateTime2));
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (8, 108, NULL, N''Onarımda'', CAST(N''2026-11-27T14:24:44.0000000'' AS DateTime2));
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (9, 109, NULL, N''Bekliyor'', CAST(N''2026-11-27T14:24:44.0000000'' AS DateTime2));
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (10, 110, NULL, N''Onarımda'', CAST(N''2026-11-27T14:24:44.0000000'' AS DateTime2));
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (11, 111, NULL, N''Onarımda'', CAST(N''2026-11-27T14:24:44.0000000'' AS DateTime2));
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (12, 104, N''Bekliyor'', N''Onarımda'', CAST(N''2026-11-27T14:25:25.0000000'' AS DateTime2));
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (14, 112, NULL, N''Bekliyor'', CAST(N''2026-12-13T19:16:58.0000000'' AS DateTime2));
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (15, 113, NULL, N''Bekliyor'', CAST(N''2026-12-13T19:20:17.0000000'' AS DateTime2));
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (16, 112, N''Bekliyor'', N''Onarımda'', CAST(N''2026-12-13T22:02:49.0000000'' AS DateTime2));
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (17, 114, NULL, N''Bekliyor'', CAST(N''2026-12-13T22:35:16.0000000'' AS DateTime2));
INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (18, 114, N''Bekliyor'', N''Onarımda'', CAST(N''2026-12-13T22:36:03.0000000'' AS DateTime2));
SET IDENTITY_INSERT dbo.[Servis_Durum_Gecmisi] OFF;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    PRINT N'Aşama 222: 222/244 - CREATE   VIEW [dbo].[vw_ServisBorcDurumu]';
    SET @Adim = N'222/244 - CREATE   VIEW [dbo].[vw_ServisBorcDurumu]';
    SET @Komut = N'CREATE   VIEW [dbo].[vw_ServisBorcDurumu]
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
) o ON s.ServisID = o.ServisID;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'223/244 - CREATE   VIEW [dbo].[vw_ServisDetaylari]';
    SET @Komut = N'CREATE   VIEW [dbo].[vw_ServisDetaylari]
AS
SELECT
    s.ServisID,
    m.Ad + N'' '' + m.Soyad AS Musteri,
    c.Marka,
    c.Model,
    c.SeriNo,
    t.Ad + N'' '' + t.Soyad AS Teknisyen,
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
ON s.TeknisyenID = t.TeknisyenID;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'224/244 - CREATE   VIEW [dbo].[vw_CihazGarantiDurumu]';
    SET @Komut = N'CREATE   VIEW [dbo].[vw_CihazGarantiDurumu]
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
            THEN N''Bilinmiyor''

        WHEN CAST(GETDATE() AS DATE)
             < g.SatinAlmaTarihi
            THEN N''Garanti başlamamış''

        WHEN CAST(GETDATE() AS DATE)
             <= g.GarantiBitisTarihi
            THEN N''Garanti devam ediyor''

        ELSE N''Garanti bitmiş''
    END AS GarantiDurumu

FROM Cihazlar c
LEFT JOIN Garantiler g
ON c.CihazID = g.CihazID;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'225/244 - CREATE   VIEW [dbo].[vw_TeknisyenIsYuku]';
    SET @Komut = N'CREATE   VIEW [dbo].[vw_TeknisyenIsYuku]
AS
SELECT
    t.TeknisyenID,
    t.Ad,
    t.Soyad,
    t.UzmanlikAlani,

    COUNT(s.ServisID) AS ToplamServis,

    SUM(CASE WHEN s.Durum = N''Bekliyor''
        THEN 1 ELSE 0 END) AS Bekleyen,

    SUM(CASE WHEN s.Durum = N''Onarımda''
        THEN 1 ELSE 0 END) AS Onarimda,

    SUM(CASE WHEN s.Durum = N''Tamamlandı''
        THEN 1 ELSE 0 END) AS Tamamlanan

FROM Teknisyenler t
LEFT JOIN Servis_Kayitlari s
ON t.TeknisyenID = s.TeknisyenID

GROUP BY t.TeknisyenID, t.Ad,
         t.Soyad, t.UzmanlikAlani;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'226/244 - CREATE   VIEW [dbo].[vw_KritikStok]';
    SET @Komut = N'CREATE   VIEW [dbo].[vw_KritikStok]
AS
SELECT ParcaID, ParcaAdi,
       BirimFiyat, StokMiktari
FROM Yedek_Parcalar
WHERE StokMiktari <= 5;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'227/244 - CREATE   VIEW [dbo].[vw_AylikGelir]';
    SET @Komut = N'CREATE   VIEW [dbo].[vw_AylikGelir]
AS
SELECT
    YEAR(OdemeTarihi) AS Yil,
    MONTH(OdemeTarihi) AS Ay,
    COUNT(*) AS OdemeSayisi,
    SUM(OdemeTutari) AS ToplamGelir
FROM Odemeler
GROUP BY YEAR(OdemeTarihi),
         MONTH(OdemeTarihi);';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'228/244 - CREATE   VIEW [dbo].[vw_AnaSayfa]';
    SET @Komut = N'CREATE   VIEW [dbo].[vw_AnaSayfa]
AS
SELECT
    (SELECT COUNT(*) FROM Musteriler)
        AS ToplamMusteri,

    (SELECT COUNT(*) FROM Cihazlar)
        AS ToplamCihaz,

    (SELECT COUNT(*) FROM Servis_Kayitlari
     WHERE Durum = N''Bekliyor'')
        AS BekleyenServis,

    (SELECT COUNT(*) FROM Servis_Kayitlari
     WHERE Durum = N''Onarımda'')
        AS DevamEdenServis,

    (SELECT COUNT(*) FROM Servis_Kayitlari
     WHERE Durum = N''Tamamlandı'')
        AS TamamlananServis,

    (SELECT COUNT(*) FROM Yedek_Parcalar
     WHERE StokMiktari <= 5)
        AS KritikStok,

    (SELECT COALESCE(SUM(OdemeTutari), 0)
     FROM Odemeler
     WHERE YEAR(OdemeTarihi) = YEAR(GETDATE())
       AND MONTH(OdemeTarihi) = MONTH(GETDATE()))
        AS BuAyGelir;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'229/244 - CREATE   VIEW [dbo].[vw_GarantiSorgulama]';
    SET @Komut = N'CREATE   VIEW [dbo].[vw_GarantiSorgulama]
AS
SELECT
    c.CihazID,
    c.SeriNo,
    c.CihazTuru,
    c.Marka,
    c.Model,
    m.Ad + N'' '' + m.Soyad AS Musteri,
    g.SatinAlmaTarihi,
    g.GarantiBitisTarihi,

    CASE
        WHEN g.CihazID IS NULL
            THEN N''Garanti bilinmiyor''

        WHEN CAST(GETDATE() AS DATE) < g.SatinAlmaTarihi
            THEN N''Garanti başlamamış''

        WHEN CAST(GETDATE() AS DATE) <= g.GarantiBitisTarihi
            THEN N''Garanti devam ediyor''

        ELSE N''Garanti bitmiş''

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
ON c.CihazID = g.CihazID;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'230/244 - CREATE VIEW [dbo].[vw_KullaniciDetaylari]';
    SET @Komut = N'CREATE VIEW [dbo].[vw_KullaniciDetaylari]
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
        WHEN k.AktifMi = 1 THEN N''Aktif''
        ELSE N''Pasif''
    END AS HesapDurumu,

    k.OlusturmaTarihi,
    k.SonGirisTarihi

FROM dbo.Kullanicilar k
INNER JOIN dbo.Roller r
    ON k.RolID = r.RolID;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    PRINT N'Aşama 231: 231/244 - CREATE TRIGGER [dbo].[trg_GarantiDegisiklikKontrol]';
    SET @Adim = N'231/244 - CREATE TRIGGER [dbo].[trg_GarantiDegisiklikKontrol]';
    SET @Komut = N'CREATE TRIGGER [dbo].[trg_GarantiDegisiklikKontrol]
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
        N''Mevcut garanti onayları geçersiz hale getirilemez.'',
        1;
    END;
END;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'232/244 - ALTER TABLE [dbo].[Garantiler] ENABLE TRIGGER [trg_GarantiDegisiklikKontrol]';
    SET @Komut = N'ALTER TABLE [dbo].[Garantiler] ENABLE TRIGGER [trg_GarantiDegisiklikKontrol]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'233/244 - CREATE   TRIGGER [dbo].[trg_OdemeKontrol]';
    SET @Komut = N'CREATE   TRIGGER [dbo].[trg_OdemeKontrol]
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
        N''Bu servis için ödeme alınamaz.'',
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
        N''Ödeme tarihi servis kabul tarihinden önce olamaz.'',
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
        N''Ödeme tutarı kalan borcu aşamaz.'',
        1;
    END;

END;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'234/244 - ALTER TABLE [dbo].[Odemeler] ENABLE TRIGGER [trg_OdemeKontrol]';
    SET @Komut = N'ALTER TABLE [dbo].[Odemeler] ENABLE TRIGGER [trg_OdemeKontrol]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'235/244 - CREATE   TRIGGER [dbo].[trg_ServisBorcKontrol]';
    SET @Komut = N'CREATE   TRIGGER [dbo].[trg_ServisBorcKontrol]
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
        N''Mevcut ödemeler nedeniyle servis bilgileri değiştirilemez.'',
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
        N''Servis kabul tarihi ödeme tarihinden sonra olamaz.'',
        1;
    END;

END;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'236/244 - ALTER TABLE [dbo].[Servis_Kayitlari] ENABLE TRIGGER [trg_ServisBorcKontrol]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Kayitlari] ENABLE TRIGGER [trg_ServisBorcKontrol]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'237/244 - CREATE   TRIGGER [dbo].[trg_ServisDurumGecmisi]';
    SET @Komut = N'CREATE   TRIGGER [dbo].[trg_ServisDurumGecmisi]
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
END;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'238/244 - ALTER TABLE [dbo].[Servis_Kayitlari] ENABLE TRIGGER [trg_ServisDurumGecmisi]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Kayitlari] ENABLE TRIGGER [trg_ServisDurumGecmisi]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'239/244 - CREATE TRIGGER [dbo].[trg_ServisGarantiKontrol]';
    SET @Komut = N'CREATE TRIGGER [dbo].[trg_ServisGarantiKontrol]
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
        N''Geçerli garanti olmadan garanti onayı verilemez.'',
        1;
    END;
END;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'240/244 - ALTER TABLE [dbo].[Servis_Kayitlari] ENABLE TRIGGER [trg_ServisGarantiKontrol]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Kayitlari] ENABLE TRIGGER [trg_ServisGarantiKontrol]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'241/244 - CREATE   TRIGGER [dbo].[trg_ServisParcaBorcKontrol]';
    SET @Komut = N'CREATE   TRIGGER [dbo].[trg_ServisParcaBorcKontrol]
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
        N''Parça değişikliği mevcut ödemelerle uyumsuz.'',
        1;
    END;

END;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'242/244 - ALTER TABLE [dbo].[Servis_Parcalari] ENABLE TRIGGER [trg_ServisParcaBorcKontrol]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Parcalari] ENABLE TRIGGER [trg_ServisParcaBorcKontrol]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'243/244 - CREATE TRIGGER [dbo].[trg_StokKontrol]';
    SET @Komut = N'CREATE TRIGGER [dbo].[trg_StokKontrol]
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
        N''Yetersiz stok! Parça kullanım işlemi gerçekleştirilemez.'',
        1;
    END;

    -- Stok miktarları otomatik güncellenir.
    UPDATE y
    SET y.StokMiktari = y.StokMiktari + d.Degisim
    FROM Yedek_Parcalar y
    INNER JOIN @StokDegisimi d
    ON y.ParcaID = d.ParcaID
    WHERE d.Degisim <> 0;

END;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'244/244 - ALTER TABLE [dbo].[Servis_Parcalari] ENABLE TRIGGER [trg_StokKontrol]';
    SET @Komut = N'ALTER TABLE [dbo].[Servis_Parcalari] ENABLE TRIGGER [trg_StokKontrol]';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'Stored Procedure oluşturma';
    SET @Komut = N'CREATE OR ALTER PROCEDURE dbo.sp_MusteriServisGecmisi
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
END;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    SET @Adim = N'Kurulum doğrulama';
    SET @Komut = N'IF (SELECT COUNT(*) FROM sys.tables WHERE is_ms_shipped=0) <> 14
    OR (SELECT COUNT(*) FROM sys.views WHERE is_ms_shipped=0) <> 9
    OR (SELECT COUNT(*) FROM sys.triggers WHERE parent_class=1 AND is_ms_shipped=0 AND is_disabled=0) <> 7
    OR (SELECT COUNT(*) FROM sys.sequences) <> 6
    OR (SELECT COUNT(*) FROM sys.procedures WHERE is_ms_shipped=0) <> 1
    THROW 50030, N''Beklenen nesne sayıları uyuşmuyor.'', 1;
IF (SELECT COUNT(*) FROM dbo.Servis_Kayitlari) <> 13
    OR (SELECT COUNT(*) FROM dbo.Roller) <> 3
    OR (SELECT COUNT(*) FROM dbo.Kullanicilar) <> 0
    THROW 50031, N''Beklenen örnek veri sayıları uyuşmuyor.'', 1;
SELECT TOP (1) * FROM dbo.vw_AnaSayfa;
SELECT COUNT(*) AS BorcGorunumuSatirSayisi FROM dbo.vw_ServisBorcDurumu;';
    EXEC sys.sp_executesql @Calistir, N'@Sorgu nvarchar(max)', @Sorgu = @Komut;
    COMMIT TRANSACTION;
    PRINT N'KURULUM BAŞARILI: 14 tablo, 9 view, 7 trigger, 6 sequence, 1 stored procedure.';
END TRY
BEGIN CATCH
    DECLARE @HataNo INT = ERROR_NUMBER(), @HataSatiri INT = ERROR_LINE(), @HataMesaji NVARCHAR(4000) = ERROR_MESSAGE();
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    SELECT @Adim AS HataAdimi, @HataNo AS HataNumarasi, @HataSatiri AS HataSatiri, @HataMesaji AS HataMesaji, @Komut AS HataVerenKomut;
    PRINT N'KURULUM BAŞARISIZ. Transaction geri alındı; boş veritabanı kalabilir.';
    THROW;
END CATCH;
