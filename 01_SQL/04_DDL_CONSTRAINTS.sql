-- İMT Teknik Servis | Güncel 14.12.2026 betiğinden ayrıldı.
-- Önce tablolar ve sequence nesneleri oluşturulmalıdır.
USE [TeknikServisDB_Revize1];
GO
SET ANSI_NULLS ON; SET QUOTED_IDENTIFIER ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF;
GO
ALTER TABLE [dbo].[Cihazlar] ADD UNIQUE NONCLUSTERED 
(
	[SeriNo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Kullanicilar] ADD  CONSTRAINT [UQ_Kullanici_KullaniciAdi] UNIQUE NONCLUSTERED 
(
	[KullaniciAdi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Musteri_Iletisim] ADD UNIQUE NONCLUSTERED 
(
	[MusteriID] ASC,
	[Tur] ASC,
	[Deger] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Roller] ADD UNIQUE NONCLUSTERED 
(
	[RolAdi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

ALTER TABLE [dbo].[Cihazlar] ADD  CONSTRAINT [DF_CihazID]  DEFAULT (NEXT VALUE FOR [seq_CihazID]) FOR [CihazID]
GO

ALTER TABLE [dbo].[Giris_Gecmisi] ADD  DEFAULT (sysdatetime()) FOR [GirisTarihi]
GO

ALTER TABLE [dbo].[Kullanicilar] ADD  DEFAULT ((600000)) FOR [SifreIterasyon]
GO

ALTER TABLE [dbo].[Kullanicilar] ADD  DEFAULT ((1)) FOR [AktifMi]
GO

ALTER TABLE [dbo].[Kullanicilar] ADD  DEFAULT (sysdatetime()) FOR [OlusturmaTarihi]
GO

ALTER TABLE [dbo].[Musteriler] ADD  CONSTRAINT [DF_MusteriID]  DEFAULT (NEXT VALUE FOR [seq_MusteriID]) FOR [MusteriID]
GO

ALTER TABLE [dbo].[Odemeler] ADD  CONSTRAINT [DF_OdemeID]  DEFAULT (NEXT VALUE FOR [seq_OdemeID]) FOR [OdemeID]
GO

ALTER TABLE [dbo].[Servis_Durum_Gecmisi] ADD  DEFAULT (sysdatetime()) FOR [DegisimTarihi]
GO

ALTER TABLE [dbo].[Servis_Kayitlari] ADD  CONSTRAINT [DF_ServisID]  DEFAULT (NEXT VALUE FOR [seq_ServisID]) FOR [ServisID]
GO

ALTER TABLE [dbo].[Servis_Kayitlari] ADD  CONSTRAINT [DF_Servis_Oncelik]  DEFAULT (N'Normal') FOR [Oncelik]
GO

ALTER TABLE [dbo].[Teknisyenler] ADD  CONSTRAINT [DF_TeknisyenID]  DEFAULT (NEXT VALUE FOR [seq_TeknisyenID]) FOR [TeknisyenID]
GO

ALTER TABLE [dbo].[Yedek_Parcalar] ADD  CONSTRAINT [DF_ParcaID]  DEFAULT (NEXT VALUE FOR [seq_ParcaID]) FOR [ParcaID]
GO

ALTER TABLE [dbo].[Cihazlar]  WITH CHECK ADD FOREIGN KEY([MusteriID])
REFERENCES [dbo].[Musteriler] ([MusteriID])
GO

ALTER TABLE [dbo].[Garantiler]  WITH CHECK ADD FOREIGN KEY([CihazID])
REFERENCES [dbo].[Cihazlar] ([CihazID])
GO

ALTER TABLE [dbo].[Giris_Gecmisi]  WITH CHECK ADD  CONSTRAINT [FK_GirisGecmisi_Kullanici] FOREIGN KEY([KullaniciID])
REFERENCES [dbo].[Kullanicilar] ([KullaniciID])
GO

ALTER TABLE [dbo].[Giris_Gecmisi] CHECK CONSTRAINT [FK_GirisGecmisi_Kullanici]
GO

ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [FK_Kullanici_Rol] FOREIGN KEY([RolID])
REFERENCES [dbo].[Roller] ([RolID])
GO

ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [FK_Kullanici_Rol]
GO

ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [FK_Kullanici_Teknisyen] FOREIGN KEY([TeknisyenID])
REFERENCES [dbo].[Teknisyenler] ([TeknisyenID])
GO

ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [FK_Kullanici_Teknisyen]
GO

ALTER TABLE [dbo].[Musteri_Adresleri]  WITH CHECK ADD FOREIGN KEY([MusteriID])
REFERENCES [dbo].[Musteriler] ([MusteriID])
GO

ALTER TABLE [dbo].[Musteri_Iletisim]  WITH CHECK ADD FOREIGN KEY([MusteriID])
REFERENCES [dbo].[Musteriler] ([MusteriID])
GO

ALTER TABLE [dbo].[Odemeler]  WITH CHECK ADD FOREIGN KEY([ServisID])
REFERENCES [dbo].[Servis_Kayitlari] ([ServisID])
GO

ALTER TABLE [dbo].[Servis_Durum_Gecmisi]  WITH CHECK ADD FOREIGN KEY([ServisID])
REFERENCES [dbo].[Servis_Kayitlari] ([ServisID])
GO

ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD FOREIGN KEY([CihazID])
REFERENCES [dbo].[Cihazlar] ([CihazID])
GO

ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD FOREIGN KEY([TeknisyenID])
REFERENCES [dbo].[Teknisyenler] ([TeknisyenID])
GO

ALTER TABLE [dbo].[Servis_Parcalari]  WITH CHECK ADD FOREIGN KEY([ParcaID])
REFERENCES [dbo].[Yedek_Parcalar] ([ParcaID])
GO

ALTER TABLE [dbo].[Servis_Parcalari]  WITH CHECK ADD FOREIGN KEY([ServisID])
REFERENCES [dbo].[Servis_Kayitlari] ([ServisID])
GO

ALTER TABLE [dbo].[Cihazlar]  WITH CHECK ADD  CONSTRAINT [CK_Cihaz_Marka] CHECK  ((([Marka]) collate Turkish_100_BIN2 like N'%[A-Za-zÇĞİÖŞÜçğıöşü]%'))
GO

ALTER TABLE [dbo].[Cihazlar] CHECK CONSTRAINT [CK_Cihaz_Marka]
GO

ALTER TABLE [dbo].[Cihazlar]  WITH CHECK ADD  CONSTRAINT [CK_Cihaz_Model] CHECK  ((([Model]) collate Turkish_100_BIN2 like N'%[A-Za-z0-9ÇĞİÖŞÜçğıöşü]%'))
GO

ALTER TABLE [dbo].[Cihazlar] CHECK CONSTRAINT [CK_Cihaz_Model]
GO

ALTER TABLE [dbo].[Cihazlar]  WITH CHECK ADD  CONSTRAINT [CK_Cihaz_SeriNo] CHECK  ((([SeriNo]) collate Turkish_100_BIN2 like N'%[A-Za-z0-9ÇĞİÖŞÜçğıöşü]%'))
GO

ALTER TABLE [dbo].[Cihazlar] CHECK CONSTRAINT [CK_Cihaz_SeriNo]
GO

ALTER TABLE [dbo].[Cihazlar]  WITH CHECK ADD  CONSTRAINT [CK_Cihaz_Tur] CHECK  ((([CihazTuru]) collate Turkish_100_BIN2 like N'%[A-Za-zÇĞİÖŞÜçğıöşü]%'))
GO

ALTER TABLE [dbo].[Cihazlar] CHECK CONSTRAINT [CK_Cihaz_Tur]
GO

ALTER TABLE [dbo].[Garantiler]  WITH CHECK ADD CHECK  (([GarantiBitisTarihi]>=[SatinAlmaTarihi]))
GO

ALTER TABLE [dbo].[Giris_Gecmisi]  WITH CHECK ADD  CONSTRAINT [CK_GirisGecmisi_Basarili] CHECK  (([BasariliMi]=(0) OR [KullaniciID] IS NOT NULL))
GO

ALTER TABLE [dbo].[Giris_Gecmisi] CHECK CONSTRAINT [CK_GirisGecmisi_Basarili]
GO

ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [CK_Kullanici_Ad] CHECK  ((len(Trim([Ad]))>(0)))
GO

ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_Ad]
GO

ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [CK_Kullanici_KullaniciAdi] CHECK  ((len([KullaniciAdi])>=(4) AND NOT [KullaniciAdi] like N'% %'))
GO

ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_KullaniciAdi]
GO

ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [CK_Kullanici_RolTeknisyen] CHECK  (([RolID]=(3) AND [TeknisyenID] IS NOT NULL OR ([RolID]=(2) OR [RolID]=(1)) AND [TeknisyenID] IS NULL))
GO

ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_RolTeknisyen]
GO

ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [CK_Kullanici_SifreIterasyon] CHECK  (([SifreIterasyon]>=(600000)))
GO

ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_SifreIterasyon]
GO

ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [CK_Kullanici_SifreUzunluk] CHECK  ((datalength([SifreHash])=(32) AND datalength([SifreSalt])=(32)))
GO

ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_SifreUzunluk]
GO

ALTER TABLE [dbo].[Kullanicilar]  WITH CHECK ADD  CONSTRAINT [CK_Kullanici_Soyad] CHECK  ((len(Trim([Soyad]))>(0)))
GO

ALTER TABLE [dbo].[Kullanicilar] CHECK CONSTRAINT [CK_Kullanici_Soyad]
GO

ALTER TABLE [dbo].[Musteri_Adresleri]  WITH CHECK ADD CHECK  (([AdresTuru]=N'Diğer' OR [AdresTuru]=N'İş' OR [AdresTuru]=N'Ev'))
GO

ALTER TABLE [dbo].[Musteri_Adresleri]  WITH CHECK ADD  CONSTRAINT [CK_Adres_Il] CHECK  ((len(Trim([Il]))>(0)))
GO

ALTER TABLE [dbo].[Musteri_Adresleri] CHECK CONSTRAINT [CK_Adres_Il]
GO

ALTER TABLE [dbo].[Musteri_Adresleri]  WITH CHECK ADD  CONSTRAINT [CK_Adres_Ilce] CHECK  ((len(Trim([Ilce]))>(0)))
GO

ALTER TABLE [dbo].[Musteri_Adresleri] CHECK CONSTRAINT [CK_Adres_Ilce]
GO

ALTER TABLE [dbo].[Musteri_Adresleri]  WITH CHECK ADD  CONSTRAINT [CK_Adres_PostaKodu] CHECK  (([PostaKodu] IS NULL OR datalength([PostaKodu])=(10) AND NOT ([PostaKodu]) collate Turkish_100_BIN2 like N'%[^0-9]%'))
GO

ALTER TABLE [dbo].[Musteri_Adresleri] CHECK CONSTRAINT [CK_Adres_PostaKodu]
GO

ALTER TABLE [dbo].[Musteri_Iletisim]  WITH CHECK ADD CHECK  ((len(ltrim(rtrim([Deger])))>(0)))
GO

ALTER TABLE [dbo].[Musteri_Iletisim]  WITH CHECK ADD CHECK  (([Tur]=N'E-posta' OR [Tur]=N'Telefon'))
GO

ALTER TABLE [dbo].[Musteriler]  WITH CHECK ADD  CONSTRAINT [CK_Musteri_Ad] CHECK  ((len(Trim([Ad]))>(0) AND NOT ([Ad]) collate Turkish_100_BIN2 like N'%[0-9]%' AND NOT ([Ad]) collate Turkish_100_BIN2 like N'%[^A-Za-zÇĞİÖŞÜçğıöşü ''\-]%' escape N'\'  AND ([Ad]) collate Turkish_100_BIN2 like N'%[A-Za-zÇĞİÖŞÜçğıöşü]%'))
GO

ALTER TABLE [dbo].[Musteriler] CHECK CONSTRAINT [CK_Musteri_Ad]
GO

ALTER TABLE [dbo].[Musteriler]  WITH CHECK ADD  CONSTRAINT [CK_Musteri_Soyad] CHECK  ((len(Trim([Soyad]))>(0) AND NOT ([Soyad]) collate Turkish_100_BIN2 like N'%[0-9]%' AND NOT ([Soyad]) collate Turkish_100_BIN2 like N'%[^A-Za-zÇĞİÖŞÜçğıöşü ''\-]%' escape N'\'  AND ([Soyad]) collate Turkish_100_BIN2 like N'%[A-Za-zÇĞİÖŞÜçğıöşü]%'))
GO

ALTER TABLE [dbo].[Musteriler] CHECK CONSTRAINT [CK_Musteri_Soyad]
GO

ALTER TABLE [dbo].[Odemeler]  WITH CHECK ADD CHECK  (([OdemeTutari]>(0)))
GO

ALTER TABLE [dbo].[Roller]  WITH CHECK ADD  CONSTRAINT [CK_Roller_RolAdi] CHECK  (([RolAdi]=N'Teknisyen' OR [RolAdi]=N'Personel' OR [RolAdi]=N'Yönetici'))
GO

ALTER TABLE [dbo].[Roller] CHECK CONSTRAINT [CK_Roller_RolAdi]
GO

ALTER TABLE [dbo].[Servis_Durum_Gecmisi]  WITH CHECK ADD CHECK  (([EskiDurum]=N'Tamamlandı' OR [EskiDurum]=N'Onarımda' OR [EskiDurum]=N'Bekliyor'))
GO

ALTER TABLE [dbo].[Servis_Durum_Gecmisi]  WITH CHECK ADD CHECK  (([YeniDurum]=N'Tamamlandı' OR [YeniDurum]=N'Onarımda' OR [YeniDurum]=N'Bekliyor'))
GO

ALTER TABLE [dbo].[Servis_Durum_Gecmisi]  WITH CHECK ADD CHECK  (([EskiDurum] IS NULL OR [EskiDurum]<>[YeniDurum]))
GO

ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD CHECK  (([Durum]=N'Tamamlandı' OR [Durum]=N'Onarımda' OR [Durum]=N'Bekliyor'))
GO

ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD CHECK  (([IscilikUcreti]>=(0)))
GO

ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD CHECK  (([TeslimTarihi] IS NULL OR [TeslimTarihi]>=[KabulTarihi]))
GO

ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD CHECK  (([Durum]=N'Tamamlandı' AND [TeslimTarihi] IS NOT NULL OR [Durum]<>N'Tamamlandı' AND [TeslimTarihi] IS NULL))
GO

ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD  CONSTRAINT [CK_Servis_Oncelik] CHECK  (([Oncelik]=N'Acil' OR [Oncelik]=N'Yüksek' OR [Oncelik]=N'Normal' OR [Oncelik]=N'Düşük'))
GO

ALTER TABLE [dbo].[Servis_Kayitlari] CHECK CONSTRAINT [CK_Servis_Oncelik]
GO

ALTER TABLE [dbo].[Servis_Kayitlari]  WITH CHECK ADD  CONSTRAINT [CK_Servis_TahminiTeslim] CHECK  (([TahminiTeslimTarihi] IS NULL OR [TahminiTeslimTarihi]>=[KabulTarihi]))
GO

ALTER TABLE [dbo].[Servis_Kayitlari] CHECK CONSTRAINT [CK_Servis_TahminiTeslim]
GO

ALTER TABLE [dbo].[Servis_Parcalari]  WITH CHECK ADD CHECK  (([BirimFiyat]>=(0)))
GO

ALTER TABLE [dbo].[Servis_Parcalari]  WITH CHECK ADD CHECK  (([Adet]>(0)))
GO

ALTER TABLE [dbo].[Teknisyenler]  WITH CHECK ADD  CONSTRAINT [CK_Teknisyen_Ad] CHECK  ((len(Trim([Ad]))>(0) AND NOT ([Ad]) collate Turkish_100_BIN2 like N'%[0-9]%' AND NOT ([Ad]) collate Turkish_100_BIN2 like N'%[^A-Za-zÇĞİÖŞÜçğıöşü ''\-]%' escape N'\'  AND ([Ad]) collate Turkish_100_BIN2 like N'%[A-Za-zÇĞİÖŞÜçğıöşü]%'))
GO

ALTER TABLE [dbo].[Teknisyenler] CHECK CONSTRAINT [CK_Teknisyen_Ad]
GO

ALTER TABLE [dbo].[Teknisyenler]  WITH CHECK ADD  CONSTRAINT [CK_Teknisyen_Soyad] CHECK  ((len(Trim([Soyad]))>(0) AND NOT ([Soyad]) collate Turkish_100_BIN2 like N'%[0-9]%' AND NOT ([Soyad]) collate Turkish_100_BIN2 like N'%[^A-Za-zÇĞİÖŞÜçğıöşü ''\-]%' escape N'\'  AND ([Soyad]) collate Turkish_100_BIN2 like N'%[A-Za-zÇĞİÖŞÜçğıöşü]%'))
GO

ALTER TABLE [dbo].[Teknisyenler] CHECK CONSTRAINT [CK_Teknisyen_Soyad]
GO

ALTER TABLE [dbo].[Yedek_Parcalar]  WITH CHECK ADD CHECK  (([BirimFiyat]>=(0)))
GO

ALTER TABLE [dbo].[Yedek_Parcalar]  WITH CHECK ADD CHECK  (([StokMiktari]>=(0)))
GO

ALTER TABLE [dbo].[Yedek_Parcalar]  WITH CHECK ADD  CONSTRAINT [CK_Parca_Adi] CHECK  ((len(Trim([ParcaAdi]))>(0)))
GO

ALTER TABLE [dbo].[Yedek_Parcalar] CHECK CONSTRAINT [CK_Parca_Adi]
GO
