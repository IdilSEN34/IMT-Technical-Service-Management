-- İMT Teknik Servis | Güncel 14.12.2026 betiğinden ayrıldı.
-- Yalnızca boş tablolar ve trigger kurulmadan önce. Hesaplar ve giriş logları hariç; iletişim/adres örnekleştirildi.
USE [TeknikServisDB_Revize1];
GO
SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;
GO
SET IDENTITY_INSERT dbo.[Roller] ON
GO

INSERT [dbo].[Roller] ([RolID], [RolAdi]) VALUES (2, N'Personel')
GO

INSERT [dbo].[Roller] ([RolID], [RolAdi]) VALUES (3, N'Teknisyen')
GO

INSERT [dbo].[Roller] ([RolID], [RolAdi]) VALUES (1, N'Yönetici')
GO

SET IDENTITY_INSERT dbo.[Roller] OFF
GO

INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad]) VALUES (1, N'Ali', N'Yılmaz')
GO

INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad]) VALUES (2, N'Ayşe', N'Demir')
GO

INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad]) VALUES (3, N'Mehmet', N'Kaya')
GO

INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad]) VALUES (4, N'Elif', N'Çelik')
GO

INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad]) VALUES (5, N'Burak', N'Akın')
GO

INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad]) VALUES (6, N'Ahmet', N'Öztürk')
GO

INSERT [dbo].[Musteriler] ([MusteriID], [Ad], [Soyad]) VALUES (7, N'Deniz', N'Kaya')
GO

INSERT [dbo].[Teknisyenler] ([TeknisyenID], [Ad], [Soyad], [Telefon], [UzmanlikAlani]) VALUES (1, N'Emre', N'Şahin', N'05000000001', N'Bilgisayar')
GO

INSERT [dbo].[Teknisyenler] ([TeknisyenID], [Ad], [Soyad], [Telefon], [UzmanlikAlani]) VALUES (2, N'Zeynep', N'Arslan', N'05000000002', N'Telefon')
GO

INSERT [dbo].[Teknisyenler] ([TeknisyenID], [Ad], [Soyad], [Telefon], [UzmanlikAlani]) VALUES (3, N'Can', N'Koç', N'05000000003', N'Tablet')
GO

INSERT [dbo].[Teknisyenler] ([TeknisyenID], [Ad], [Soyad], [Telefon], [UzmanlikAlani]) VALUES (5, N'Kerem', N'Akın', N'05000000005', N'Anakart Mimarisi')
GO

INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari]) VALUES (1, N'Fan', CAST(600.00 AS Decimal(10, 2)), 12)
GO

INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari]) VALUES (2, N'Termal macun', CAST(150.00 AS Decimal(10, 2)), 20)
GO

INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari]) VALUES (3, N'Ekran', CAST(2000.00 AS Decimal(10, 2)), 5)
GO

INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari]) VALUES (4, N'SSD', CAST(1200.00 AS Decimal(10, 2)), 7)
GO

INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari]) VALUES (5, N'Batarya', CAST(900.00 AS Decimal(10, 2)), 9)
GO

INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari]) VALUES (6, N'Ekran Kartı', CAST(80.00 AS Decimal(10, 2)), 1)
GO

INSERT [dbo].[Yedek_Parcalar] ([ParcaID], [ParcaAdi], [BirimFiyat], [StokMiktari]) VALUES (7, N'RAM 16Gb', CAST(850.00 AS Decimal(10, 2)), 10)
GO

INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (1, 1, N'Bilgisayar', N'Acer', N'Nitro 5', N'AC001')
GO

INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (2, 1, N'Telefon', N'Samsung', N'A54', N'SA002')
GO

INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (3, 2, N'Bilgisayar', N'Lenovo', N'IdeaPad', N'LE003')
GO

INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (4, 3, N'Bilgisayar', N'HP', N'Pavilion', N'HP004')
GO

INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (5, 4, N'Telefon', N'Apple', N'iPhone 15', N'AP005')
GO

INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (6, 5, N'Tablet', N'Samsung', N'Tab S9', N'SA006')
GO

INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (7, 2, N'Telefon', N'Xiaomi', N'Note 13', N'XI007')
GO

INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (8, 6, N'Bilgisayar', N'Asus', N'Vivobook', N'AS008')
GO

INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (14, 6, N'Bilgisayar', N'errere', N'rerre', N'reee')
GO

INSERT [dbo].[Cihazlar] ([CihazID], [MusteriID], [CihazTuru], [Marka], [Model], [SeriNo]) VALUES (16, 7, N'Bilgisayar', N'Lenovo', N'IdeaPad5', N'TESTLEN001')
GO

INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi]) VALUES (1, CAST(N'2025-01-10' AS Date), CAST(N'2027-01-10' AS Date))
GO

INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi]) VALUES (2, CAST(N'2023-05-15' AS Date), CAST(N'2025-05-15' AS Date))
GO

INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi]) VALUES (3, CAST(N'2026-03-20' AS Date), CAST(N'2028-03-20' AS Date))
GO

INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi]) VALUES (5, CAST(N'2026-01-15' AS Date), CAST(N'2028-01-15' AS Date))
GO

INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi]) VALUES (6, CAST(N'2024-01-10' AS Date), CAST(N'2026-01-10' AS Date))
GO

INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi]) VALUES (7, CAST(N'2024-11-25' AS Date), CAST(N'2026-11-25' AS Date))
GO

INSERT [dbo].[Garantiler] ([CihazID], [SatinAlmaTarihi], [GarantiBitisTarihi]) VALUES (16, CAST(N'2026-12-13' AS Date), CAST(N'2028-12-13' AS Date))
GO

SET IDENTITY_INSERT dbo.[Musteri_Adresleri] ON
GO

INSERT [dbo].[Musteri_Adresleri] ([AdresID], [MusteriID], [AdresTuru], [Il], [Ilce], [Mahalle], [CaddeSokak], [BinaNo], [DaireNo], [PostaKodu]) VALUES (1, 1, N'Ev', N'İstanbul', N'Kadıköy', N'Örnek Mahalle', N'Örnek Sokak', N'1', N'1', N'34700')
GO

INSERT [dbo].[Musteri_Adresleri] ([AdresID], [MusteriID], [AdresTuru], [Il], [Ilce], [Mahalle], [CaddeSokak], [BinaNo], [DaireNo], [PostaKodu]) VALUES (2, 2, N'Ev', N'İstanbul', N'Kadıköy', N'Örnek Mahalle', N'Örnek Sokak', N'2', N'1', N'34700')
GO

INSERT [dbo].[Musteri_Adresleri] ([AdresID], [MusteriID], [AdresTuru], [Il], [Ilce], [Mahalle], [CaddeSokak], [BinaNo], [DaireNo], [PostaKodu]) VALUES (3, 3, N'Diğer', N'İstanbul', N'Kadıköy', N'Örnek Mahalle', N'Örnek Sokak', N'3', N'1', N'34700')
GO

INSERT [dbo].[Musteri_Adresleri] ([AdresID], [MusteriID], [AdresTuru], [Il], [Ilce], [Mahalle], [CaddeSokak], [BinaNo], [DaireNo], [PostaKodu]) VALUES (4, 4, N'Diğer', N'İstanbul', N'Kadıköy', N'Örnek Mahalle', N'Örnek Sokak', N'4', N'1', N'34700')
GO

INSERT [dbo].[Musteri_Adresleri] ([AdresID], [MusteriID], [AdresTuru], [Il], [Ilce], [Mahalle], [CaddeSokak], [BinaNo], [DaireNo], [PostaKodu]) VALUES (5, 1, N'İş', N'İstanbul', N'Kadıköy', N'Örnek Mahalle', N'Örnek Sokak', N'5', N'1', N'34700')
GO

INSERT [dbo].[Musteri_Adresleri] ([AdresID], [MusteriID], [AdresTuru], [Il], [Ilce], [Mahalle], [CaddeSokak], [BinaNo], [DaireNo], [PostaKodu]) VALUES (6, 7, N'Ev', N'İstanbul', N'Kadıköy', N'Örnek Mahalle', N'Örnek Sokak', N'6', N'1', N'34700')
GO

SET IDENTITY_INSERT dbo.[Musteri_Adresleri] OFF
GO

SET IDENTITY_INSERT dbo.[Musteri_Iletisim] ON
GO

INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (4, 1, N'E-posta', N'demo4@example.invalid')
GO

INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (5, 1, N'E-posta', N'demo5@example.invalid')
GO

INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (1, 1, N'Telefon', N'05000010001')
GO

INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (2, 1, N'Telefon', N'05000010002')
GO

INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (3, 1, N'Telefon', N'05000010003')
GO

INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (7, 2, N'E-posta', N'demo7@example.invalid')
GO

INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (6, 2, N'Telefon', N'05000010006')
GO

INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (8, 3, N'Telefon', N'05000010008')
GO

INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (10, 4, N'E-posta', N'demo10@example.invalid')
GO

INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (9, 4, N'Telefon', N'05000010009')
GO

INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (11, 5, N'Telefon', N'05000010011')
GO

INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (14, 7, N'E-posta', N'demo14@example.invalid')
GO

INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (12, 7, N'Telefon', N'05000010012')
GO

INSERT [dbo].[Musteri_Iletisim] ([IletisimID], [MusteriID], [Tur], [Deger]) VALUES (13, 7, N'Telefon', N'05000010013')
GO

SET IDENTITY_INSERT dbo.[Musteri_Iletisim] OFF
GO

INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (101, 1, 1, N'Fan arızası', CAST(N'2026-11-01' AS Date), CAST(N'2026-11-03' AS Date), N'Tamamlandı', CAST(400.00 AS Decimal(10, 2)), 1, N'Fan değiştirildi ve termal bakım yapıldı.', NULL, NULL, NULL, NULL, N'Normal')
GO

INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (102, 2, 2, N'Ekran kırılması', CAST(N'2026-11-05' AS Date), NULL, N'Onarımda', CAST(500.00 AS Decimal(10, 2)), 0, NULL, NULL, NULL, NULL, NULL, N'Normal')
GO

INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (103, 3, 1, N'Sıvı teması', CAST(N'2026-11-06' AS Date), CAST(N'2026-11-08' AS Date), N'Tamamlandı', CAST(300.00 AS Decimal(10, 2)), 0, N'Sıvı teması sonrası anakart temizliği ve fan bakımı yapıldı.', NULL, NULL, NULL, NULL, N'Normal')
GO

INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (104, 1, 1, N'Disk arızası', CAST(N'2026-11-20' AS Date), NULL, N'Onarımda', CAST(0.00 AS Decimal(10, 2)), NULL, NULL, NULL, NULL, NULL, NULL, N'Normal')
GO

INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (106, 5, 2, N'Batarya arızası', CAST(N'2026-11-25' AS Date), NULL, N'Onarımda', CAST(250.00 AS Decimal(10, 2)), 1, NULL, NULL, NULL, NULL, NULL, N'Normal')
GO

INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (107, 6, 3, N'Ekran arızası', CAST(N'2026-11-25' AS Date), NULL, N'Onarımda', CAST(350.00 AS Decimal(10, 2)), 0, NULL, NULL, NULL, NULL, NULL, N'Normal')
GO

INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (108, 7, 2, N'Şarj arızası', CAST(N'2026-11-25' AS Date), NULL, N'Onarımda', CAST(0.00 AS Decimal(10, 2)), 1, NULL, NULL, NULL, NULL, NULL, N'Normal')
GO

INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (109, 8, 1, N'Bilgisayar açılmıyor', CAST(N'2026-11-27' AS Date), NULL, N'Bekliyor', CAST(0.00 AS Decimal(10, 2)), NULL, NULL, NULL, NULL, NULL, NULL, N'Normal')
GO

INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (110, 1, 1, N'Disk arızası', CAST(N'2026-11-27' AS Date), NULL, N'Onarımda', CAST(500.00 AS Decimal(10, 2)), 0, NULL, NULL, NULL, NULL, NULL, N'Normal')
GO

INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (111, 1, 1, N'Disk arızası', CAST(N'2026-11-27' AS Date), NULL, N'Onarımda', CAST(500.00 AS Decimal(10, 2)), 0, NULL, NULL, NULL, NULL, NULL, N'Normal')
GO

INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (112, 16, 1, N'Bilgisayar Açılmıyor', CAST(N'2026-12-13' AS Date), NULL, N'Onarımda', CAST(500.00 AS Decimal(10, 2)), 1, N'Arızalı SSD tespit edildi. SSD değişimi yapılacak.', N'Kasada hafif çizikler var. kullanıcı kaynaklı', N'Şarj adaptörü', CAST(N'2026-12-16' AS Date), N'Dosyalar silinmemeli.', N'Normal')
GO

INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (113, 1, 3, N'ssss', CAST(N'2026-12-13' AS Date), NULL, N'Bekliyor', CAST(0.00 AS Decimal(10, 2)), NULL, NULL, N'esfs', NULL, CAST(N'2026-12-19' AS Date), N'aeadf', N'Normal')
GO

INSERT [dbo].[Servis_Kayitlari] ([ServisID], [CihazID], [TeknisyenID], [ArizaAciklamasi], [KabulTarihi], [TeslimTarihi], [Durum], [IscilikUcreti], [GarantiKapsaminda], [OnarimAciklamasi], [FizikselDurum], [TeslimAlinanAksesuarlar], [TahminiTeslimTarihi], [MusteriNotu], [Oncelik]) VALUES (114, 16, 1, N'Klavye Çalışmıyor.', CAST(N'2026-12-13' AS Date), NULL, N'Onarımda', CAST(0.00 AS Decimal(10, 2)), NULL, NULL, NULL, NULL, NULL, NULL, N'Normal')
GO

INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (101, 1, 1, CAST(550.00 AS Decimal(10, 2)))
GO

INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (101, 2, 1, CAST(150.00 AS Decimal(10, 2)))
GO

INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (102, 3, 1, CAST(2000.00 AS Decimal(10, 2)))
GO

INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (103, 1, 1, CAST(600.00 AS Decimal(10, 2)))
GO

INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (103, 2, 2, CAST(150.00 AS Decimal(10, 2)))
GO

INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (106, 5, 1, CAST(900.00 AS Decimal(10, 2)))
GO

INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (107, 3, 1, CAST(1800.00 AS Decimal(10, 2)))
GO

INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (108, 5, 1, CAST(0.00 AS Decimal(10, 2)))
GO

INSERT [dbo].[Servis_Parcalari] ([ServisID], [ParcaID], [Adet], [BirimFiyat]) VALUES (112, 4, 1, CAST(1200.00 AS Decimal(10, 2)))
GO

INSERT [dbo].[Odemeler] ([OdemeID], [ServisID], [OdemeTarihi], [OdemeTutari], [OdemeTuru]) VALUES (1, 102, CAST(N'2026-11-05' AS Date), CAST(600.00 AS Decimal(10, 2)), N'Kart')
GO

INSERT [dbo].[Odemeler] ([OdemeID], [ServisID], [OdemeTarihi], [OdemeTutari], [OdemeTuru]) VALUES (2, 102, CAST(N'2026-11-10' AS Date), CAST(400.00 AS Decimal(10, 2)), N'Nakit')
GO

INSERT [dbo].[Odemeler] ([OdemeID], [ServisID], [OdemeTarihi], [OdemeTutari], [OdemeTuru]) VALUES (4, 107, CAST(N'2026-11-25' AS Date), CAST(500.00 AS Decimal(10, 2)), N'Kart')
GO

INSERT [dbo].[Odemeler] ([OdemeID], [ServisID], [OdemeTarihi], [OdemeTutari], [OdemeTuru]) VALUES (11, 107, CAST(N'2026-12-03' AS Date), CAST(33.00 AS Decimal(10, 2)), N'Nakit')
GO

SET IDENTITY_INSERT dbo.[Servis_Durum_Gecmisi] ON
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (1, 101, NULL, N'Tamamlandı', CAST(N'2026-11-27T14:24:44.0000000' AS DateTime2))
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (2, 102, NULL, N'Onarımda', CAST(N'2026-11-27T14:24:44.0000000' AS DateTime2))
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (3, 103, NULL, N'Tamamlandı', CAST(N'2026-11-27T14:24:44.0000000' AS DateTime2))
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (4, 104, NULL, N'Bekliyor', CAST(N'2026-11-27T14:24:44.0000000' AS DateTime2))
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (6, 106, NULL, N'Onarımda', CAST(N'2026-11-27T14:24:44.0000000' AS DateTime2))
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (7, 107, NULL, N'Onarımda', CAST(N'2026-11-27T14:24:44.0000000' AS DateTime2))
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (8, 108, NULL, N'Onarımda', CAST(N'2026-11-27T14:24:44.0000000' AS DateTime2))
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (9, 109, NULL, N'Bekliyor', CAST(N'2026-11-27T14:24:44.0000000' AS DateTime2))
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (10, 110, NULL, N'Onarımda', CAST(N'2026-11-27T14:24:44.0000000' AS DateTime2))
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (11, 111, NULL, N'Onarımda', CAST(N'2026-11-27T14:24:44.0000000' AS DateTime2))
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (12, 104, N'Bekliyor', N'Onarımda', CAST(N'2026-11-27T14:25:25.0000000' AS DateTime2))
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (14, 112, NULL, N'Bekliyor', CAST(N'2026-12-13T19:16:58.0000000' AS DateTime2))
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (15, 113, NULL, N'Bekliyor', CAST(N'2026-12-13T19:20:17.0000000' AS DateTime2))
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (16, 112, N'Bekliyor', N'Onarımda', CAST(N'2026-12-13T22:02:49.0000000' AS DateTime2))
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (17, 114, NULL, N'Bekliyor', CAST(N'2026-12-13T22:35:16.0000000' AS DateTime2))
GO

INSERT [dbo].[Servis_Durum_Gecmisi] ([GecmisID], [ServisID], [EskiDurum], [YeniDurum], [DegisimTarihi]) VALUES (18, 114, N'Bekliyor', N'Onarımda', CAST(N'2026-12-13T22:36:03.0000000' AS DateTime2))
GO

SET IDENTITY_INSERT dbo.[Servis_Durum_Gecmisi] OFF
GO
