-- Yalnızca bilgi okur, hiçbir şeyi değiştirmez. Kuruluma başlamadan önce çalıştırın.
SELECT VERSION();                 -- veritabanı sürümü
SHOW GRANTS;                      -- hesabınızın yetkileri
SHOW TABLES;                      -- daha önce oluşturulmuş tablolar
SELECT TABLE_NAME, COLUMN_NAME, COLUMN_TYPE   -- tabloların sütunları
FROM information_schema.COLUMNS
WHERE TABLE_SCHEMA = DATABASE()
ORDER BY TABLE_NAME, ORDINAL_POSITION;
SHOW STATUS LIKE 'Ssl_cipher';    -- boş değilse bağlantı şifreli
