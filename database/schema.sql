-- Tablolar, ilişkiler ve indeksler
CREATE TABLE IF NOT EXISTS AnalizTurleri (
    AnalizTuruId    INT AUTO_INCREMENT PRIMARY KEY,
    AnalizAdi       VARCHAR(100) NOT NULL UNIQUE,
    Aciklama        VARCHAR(255) NULL,
    StandartMetot   VARCHAR(100) NULL,
    ReferansAraligi VARCHAR(150) NULL,
    SonucBirimi     VARCHAR(30)  NULL,
    AktifMi         BOOLEAN NOT NULL DEFAULT TRUE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS Numuneler (
    NumuneId        INT AUTO_INCREMENT PRIMARY KEY,
    NumuneKodu      VARCHAR(30) NOT NULL UNIQUE,
    TeslimTarihi    DATE NOT NULL,
    Aciklama        VARCHAR(500) NULL,
    OlusturmaTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE IF NOT EXISTS Analizler (
    AnalizId         INT AUTO_INCREMENT PRIMARY KEY,
    NumuneId         INT NOT NULL,
    AnalizTuruId     INT NOT NULL,
    Durum            ENUM('Bekliyor','İşlemde','Tamamlandı') NOT NULL DEFAULT 'Bekliyor',
    IslemTarihi      DATE NULL,
    TamamlanmaTarihi DATE NULL,
    Sonuc            VARCHAR(500) NULL,
    SonucBirimi      VARCHAR(30)  NULL,
    Aciklama         VARCHAR(500) NULL,
    INDEX IX_Analizler_Durum (Durum),
    CONSTRAINT FK_Analizler_Numuneler
        FOREIGN KEY (NumuneId) REFERENCES Numuneler(NumuneId),
    CONSTRAINT FK_Analizler_AnalizTurleri
        FOREIGN KEY (AnalizTuruId) REFERENCES AnalizTurleri(AnalizTuruId)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- Giriş ekranı için kullanıcı tablosu. Mevcut tablolara ve verilere dokunmaz.
CREATE TABLE IF NOT EXISTS Kullanicilar (
    KullaniciId     INT AUTO_INCREMENT PRIMARY KEY,
    KullaniciAdi    VARCHAR(50) NOT NULL UNIQUE,
    ParolaOzeti     VARCHAR(64) NOT NULL,
    ParolaTuzu      VARCHAR(32) NOT NULL,
    OlusturmaTarihi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;
