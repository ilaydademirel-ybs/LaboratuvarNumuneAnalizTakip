-- Örnek veriler. Tekrar çalıştırıldığında kayıtlar çoğalmaz.
SET NAMES utf8mb4;

INSERT IGNORE INTO AnalizTurleri (AnalizAdi, StandartMetot, ReferansAraligi, SonucBirimi) VALUES
('İçme Suyu Mikrobiyoloji', 'TS EN ISO 9308-1', 'E. coli: 0', 'KOB/100 mL'),
('Ağır Metal Taraması (ICP-MS)', 'EPA 200.8', NULL, 'µg/L'),
('Toprak pH ve İletkenlik', 'TS ISO 10390 / 11265', 'pH 6.0 - 7.5, EC < 1000 µS/cm', NULL),
('Atıksu KOİ / BOİ Analizi', 'SM 5220 / 5210', NULL, 'mg/L'),
('Gıda Nem ve Kül Tayini', NULL, NULL, '%'),
('Süt Yağ ve Protein Oranı', NULL, NULL, '%');

INSERT IGNORE INTO Numuneler (NumuneKodu, TeslimTarihi, Aciklama) VALUES
('NUM-2026-010', '2026-12-11', 'Çiftlik Çiğ Süt Örneği'),
('NUM-2026-011', '2026-12-12', 'Buğday Unu Numunesi (Parti B)'),
('NUM-2026-012', '2026-12-12', 'Organize Sanayi Arıtma Çıkış Suyu'),
('NUM-2026-013', '2026-12-13', 'Ziraat Deneme Parseli Toprak Örneği'),
('NUM-2026-014', '2026-12-14', 'Kampüs İçme Suyu Deposu Örneği');

INSERT INTO Analizler (NumuneId, AnalizTuruId, Durum, IslemTarihi, TamamlanmaTarihi, Sonuc)
SELECT n.NumuneId, t.AnalizTuruId, o.Durum, o.Islem, o.Bitis, o.Sonuc
FROM (
    SELECT 'NUM-2026-010' AS Kod, 'Süt Yağ ve Protein Oranı' AS Tur, 'İşlemde' AS Durum,
           '2026-12-12' AS Islem, NULL AS Bitis, 'Ön ölçüm: %3.4 yağ' AS Sonuc
    UNION ALL
    SELECT 'NUM-2026-011', 'Gıda Nem ve Kül Tayini', 'Bekliyor', NULL, NULL, NULL
    UNION ALL
    SELECT 'NUM-2026-012', 'Atıksu KOİ / BOİ Analizi', 'Tamamlandı', '2026-12-12', '2026-12-13', 'KOİ: 185 mg/L, BOİ5: 62 mg/L'
    UNION ALL
    SELECT 'NUM-2026-013', 'Toprak pH ve İletkenlik', 'Tamamlandı', '2026-12-13', '2026-12-13', 'pH 6.84, EC 412 µS/cm'
    UNION ALL
    SELECT 'NUM-2026-014', 'Ağır Metal Taraması (ICP-MS)', 'Bekliyor', NULL, NULL, NULL
    UNION ALL
    SELECT 'NUM-2026-014', 'İçme Suyu Mikrobiyoloji', 'İşlemde', '2026-12-14', NULL, NULL
) AS o
JOIN Numuneler n ON n.NumuneKodu = o.Kod
JOIN AnalizTurleri t ON t.AnalizAdi = o.Tur
WHERE NOT EXISTS (SELECT 1 FROM Analizler a
                  WHERE a.NumuneId = n.NumuneId AND a.AnalizTuruId = t.AnalizTuruId);
