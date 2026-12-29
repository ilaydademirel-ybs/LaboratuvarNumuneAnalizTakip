-- Giriş ekranı için kullanıcı tablosu. Mevcut tablolara ve verilere dokunmaz.
CREATE TABLE IF NOT EXISTS Kullanicilar (
    KullaniciId     INT AUTO_INCREMENT PRIMARY KEY,
    KullaniciAdi    VARCHAR(50) NOT NULL UNIQUE,
    ParolaOzeti     VARCHAR(64) NOT NULL,
    ParolaTuzu      VARCHAR(32) NOT NULL,
    OlusturmaTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
