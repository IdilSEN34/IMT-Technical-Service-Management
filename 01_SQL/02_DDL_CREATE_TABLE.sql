-- İMT Teknik Servis | Güncel 14.12.2026 betiğinden ayrıldı.
-- PK tanımları CREATE TABLE içinde.
USE [TeknikServisDB_Revize1];
GO
SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;
GO
CREATE TABLE [dbo].[Servis_Kayitlari](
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
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Servis_Parcalari](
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
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Odemeler](
	[OdemeID] [int] NOT NULL,
	[ServisID] [int] NOT NULL,
	[OdemeTarihi] [date] NOT NULL,
	[OdemeTutari] [decimal](10, 2) NOT NULL,
	[OdemeTuru] [nvarchar](30) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[OdemeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Musteriler](
	[MusteriID] [int] NOT NULL,
	[Ad] [nvarchar](50) NOT NULL,
	[Soyad] [nvarchar](50) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MusteriID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Cihazlar](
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
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Teknisyenler](
	[TeknisyenID] [int] NOT NULL,
	[Ad] [nvarchar](50) NOT NULL,
	[Soyad] [nvarchar](50) NOT NULL,
	[Telefon] [nvarchar](20) NOT NULL,
	[UzmanlikAlani] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[TeknisyenID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Garantiler](
	[CihazID] [int] NOT NULL,
	[SatinAlmaTarihi] [date] NOT NULL,
	[GarantiBitisTarihi] [date] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[CihazID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Yedek_Parcalar](
	[ParcaID] [int] NOT NULL,
	[ParcaAdi] [nvarchar](100) NOT NULL,
	[BirimFiyat] [decimal](10, 2) NOT NULL,
	[StokMiktari] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ParcaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Roller](
	[RolID] [int] IDENTITY(1,1) NOT NULL,
	[RolAdi] [nvarchar](30) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[RolID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Kullanicilar](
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
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Giris_Gecmisi](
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
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Musteri_Adresleri](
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
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Musteri_Iletisim](
	[IletisimID] [int] IDENTITY(1,1) NOT NULL,
	[MusteriID] [int] NOT NULL,
	[Tur] [nvarchar](20) NOT NULL,
	[Deger] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[IletisimID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

CREATE TABLE [dbo].[Servis_Durum_Gecmisi](
	[GecmisID] [int] IDENTITY(1,1) NOT NULL,
	[ServisID] [int] NOT NULL,
	[EskiDurum] [nvarchar](30) NULL,
	[YeniDurum] [nvarchar](30) NOT NULL,
	[DegisimTarihi] [datetime2](0) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[GecmisID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
