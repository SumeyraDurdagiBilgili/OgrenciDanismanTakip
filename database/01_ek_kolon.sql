-- ODTS-5 (Görüşme tutanağı ve not girişi) için randevu tablosuna not kolonu ekler.
-- SSMS'te OgrenciDanismanDB seçiliyken bir kez çalıştırın.
USE OgrenciDanismanDB;
GO
IF COL_LENGTH('dbo.Randevu', 'GorusmeNotu') IS NULL
    ALTER TABLE dbo.Randevu ADD GorusmeNotu NVARCHAR(1000) NULL;
GO
