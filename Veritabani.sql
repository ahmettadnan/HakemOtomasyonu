-- =====================================================================
-- HAKEM KURULU OTOMASYONU - VERİTABANI BETİĞİ
-- BTS304 Veritabanı Yönetim Sistemleri | Final Ödevi
-- ---------------------------------------------------------------------
-- Bu tek dosya, projenin TÜM veritabanı bileşenlerini kurar:
--   1) Veritabanı oluşturma
--   2) Tablolar (6 tablo)
--   3) Fonksiyonlar (fn_MaasHesapla, fn_TakimOyuncuSayisi)
--   4) Trigger'lar (trg_KirmiziKartCeza, trg_LisansKontrol)
--   5) Stored Procedure'ler (CRUD + detay listeleme)
--   6) Süper Lig 2025-26 örnek verileri (8 takım, 8 hakem,
--      31 oyuncu, 8 maç, hakem atamaları, kart olayları)
--
-- Çalıştırma: MySQL Workbench'te bu dosyayı açıp tamamını seçin
-- ve "Execute" (yıldırım simgesi) ile bir kez çalıştırın.
--
-- Yeniden çalıştırılabilir: DROP DATABASE IF EXISTS ile başlar,
-- her seferinde temiz bir kurulum yapar.
-- =====================================================================


-- =====================================================================
-- 1) VERİTABANI
-- =====================================================================
DROP DATABASE IF EXISTS hakem_otomasyonu;
CREATE DATABASE hakem_otomasyonu CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci;
USE hakem_otomasyonu;


-- =====================================================================
-- 2) TABLOLAR
-- =====================================================================

CREATE TABLE Takimlar (
    TakimID         INT AUTO_INCREMENT PRIMARY KEY,
    TakimAdi        VARCHAR(100) NOT NULL UNIQUE,
    KurulusYili     INT,
    Sehir           VARCHAR(64)  NOT NULL,
    LigKategorisi   VARCHAR(64)  NOT NULL
);

CREATE TABLE Hakemler (
    HakemID         INT AUTO_INCREMENT PRIMARY KEY,
    Ad              VARCHAR(64)  NOT NULL,
    Soyad           VARCHAR(64)  NOT NULL,
    Klasman         VARCHAR(32)  NOT NULL,
    LisansDurumu    VARCHAR(16)  DEFAULT 'Aktif',
    Telefon         VARCHAR(15)  NOT NULL UNIQUE,
    TabanUcret      DECIMAL(10,2) NOT NULL
);

CREATE TABLE Futbolcular (
    FutbolcuID      INT AUTO_INCREMENT PRIMARY KEY,
    TakimID         INT NOT NULL,
    Ad              VARCHAR(64) NOT NULL,
    Soyad           VARCHAR(64) NOT NULL,
    Mevki           VARCHAR(32),
    FormaNo         INT NOT NULL,
    CezaDurumu      VARCHAR(16) DEFAULT 'Yok',
    FOREIGN KEY (TakimID) REFERENCES Takimlar(TakimID)
        ON DELETE CASCADE ON UPDATE CASCADE
);

CREATE TABLE Maclar (
    MacID              INT AUTO_INCREMENT PRIMARY KEY,
    EvSahibiTakimID    INT NOT NULL,
    DeplasmanTakimID   INT NOT NULL,
    Stadyum            VARCHAR(100) NOT NULL,
    MacTarihi          DATETIME NOT NULL,
    MacSkoru           VARCHAR(10),
    FOREIGN KEY (EvSahibiTakimID)  REFERENCES Takimlar(TakimID),
    FOREIGN KEY (DeplasmanTakimID) REFERENCES Takimlar(TakimID)
);

CREATE TABLE HakemAtamalari (
    AtamaID            INT AUTO_INCREMENT PRIMARY KEY,
    MacID              INT NOT NULL,
    HakemID            INT NOT NULL,
    HakemGorevi        VARCHAR(32) NOT NULL,
    PerformansPuani    INT DEFAULT 0,
    FOREIGN KEY (MacID)   REFERENCES Maclar(MacID)     ON DELETE CASCADE,
    FOREIGN KEY (HakemID) REFERENCES Hakemler(HakemID) ON DELETE CASCADE
);

CREATE TABLE KartOlaylari (
    OlayID          INT AUTO_INCREMENT PRIMARY KEY,
    MacID           INT NOT NULL,
    FutbolcuID      INT NOT NULL,
    KartTuru        VARCHAR(16) NOT NULL,
    Dakika          INT NOT NULL,
    Aciklama        VARCHAR(250),
    FOREIGN KEY (MacID)      REFERENCES Maclar(MacID)           ON DELETE CASCADE,
    FOREIGN KEY (FutbolcuID) REFERENCES Futbolcular(FutbolcuID) ON DELETE CASCADE
);


-- =====================================================================
-- 3) FONKSİYONLAR
-- =====================================================================

-- Hakemin taban ücreti ile gözlemciden aldığı performans puanına göre
-- maç başı net hak edişini hesaplar.
DELIMITER $$
CREATE FUNCTION fn_MaasHesapla(p_TabanUcret DECIMAL(10,2), p_PerformansPuani INT)
RETURNS DECIMAL(10,2)
DETERMINISTIC
BEGIN
    DECLARE v_NetUcret DECIMAL(10,2);

    -- Performans 85 ve üzeriyse %20 prim alır
    IF p_PerformansPuani >= 85 THEN
        SET v_NetUcret = p_TabanUcret * 1.20;
    -- Performans 60'ın altındaysa %20 kesinti yer
    ELSEIF p_PerformansPuani < 60 THEN
        SET v_NetUcret = p_TabanUcret * 0.80;
    -- Diğer durumlarda standart taban ücretini alır
    ELSE
        SET v_NetUcret = p_TabanUcret;
    END IF;

    RETURN v_NetUcret;
END $$
DELIMITER ;

-- Verilen Takım ID'sine göre o takımdaki toplam futbolcu sayısını döndürür.
DELIMITER $$
CREATE FUNCTION fn_TakimOyuncuSayisi(p_TakimID INT)
RETURNS INT
DETERMINISTIC
BEGIN
    DECLARE v_ToplamOyuncu INT;

    SELECT COUNT(*) INTO v_ToplamOyuncu
    FROM Futbolcular
    WHERE TakimID = p_TakimID;

    RETURN v_ToplamOyuncu;
END $$
DELIMITER ;


-- =====================================================================
-- 4) TRIGGER'LAR
-- =====================================================================

-- Bir maça 'Kırmızı' kart olayı eklendiğinde, ilgili futbolcunun
-- CezaDurumu sütununu otomatik 'Cezalı' yapar.
DELIMITER //
CREATE TRIGGER trg_KirmiziKartCeza
AFTER INSERT ON KartOlaylari
FOR EACH ROW
BEGIN
    IF NEW.KartTuru = 'Kırmızı' THEN
        UPDATE Futbolcular
        SET CezaDurumu = 'Cezalı'
        WHERE FutbolcuID = NEW.FutbolcuID;
    END IF;
END; //
DELIMITER ;

-- Yeni bir hakem ataması yapılmadan önce hakemin lisans durumunu
-- kontrol eder. Lisans aktif değilse atamayı engeller, hata fırlatır.
DELIMITER //
CREATE TRIGGER trg_LisansKontrol
BEFORE INSERT ON HakemAtamalari
FOR EACH ROW
BEGIN
    DECLARE v_LisansDurumu VARCHAR(16);

    SELECT LisansDurumu INTO v_LisansDurumu
    FROM Hakemler
    WHERE HakemID = NEW.HakemID;

    IF v_LisansDurumu != 'Aktif' THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT = 'Hata: Lisansı aktif olmayan hakem maça atanamaz!';
    END IF;
END; //
DELIMITER ;


-- =====================================================================
-- 5) STORED PROCEDURE'LER
-- =====================================================================

-- ---------------------------------------------------------------------
-- 5.1 HAKEMLER
-- ---------------------------------------------------------------------

DELIMITER $$
CREATE PROCEDURE sp_HakemListele ()
BEGIN
    SELECT
        HakemID         AS 'ID',
        Ad              AS 'Adı',
        Soyad           AS 'Soyadı',
        Klasman         AS 'Klasman',
        LisansDurumu    AS 'Lisans Durumu',
        Telefon         AS 'Telefon',
        TabanUcret      AS 'Taban Ücret'
    FROM Hakemler;
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_HakemEkle (
    IN p_Ad VARCHAR(64),
    IN p_Soyad VARCHAR(64),
    IN p_Klasman VARCHAR(32),
    IN p_Telefon VARCHAR(15),
    IN p_TabanUcret DECIMAL(10,2)
)
BEGIN
    INSERT INTO Hakemler (Ad, Soyad, Klasman, Telefon, TabanUcret)
    VALUES (p_Ad, p_Soyad, p_Klasman, p_Telefon, p_TabanUcret);
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_HakemGuncelle (
    IN p_HakemID INT,
    IN p_Ad VARCHAR(64),
    IN p_Soyad VARCHAR(64),
    IN p_Klasman VARCHAR(32),
    IN p_Telefon VARCHAR(15),
    IN p_TabanUcret DECIMAL(10,2),
    IN p_LisansDurumu VARCHAR(16)
)
BEGIN
    UPDATE Hakemler
    SET Ad           = p_Ad,
        Soyad        = p_Soyad,
        Klasman      = p_Klasman,
        Telefon      = p_Telefon,
        TabanUcret   = p_TabanUcret,
        LisansDurumu = p_LisansDurumu
    WHERE HakemID = p_HakemID;
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_HakemSil (IN p_HakemID INT)
BEGIN
    DELETE FROM Hakemler WHERE HakemID = p_HakemID;
END $$
DELIMITER ;


-- ---------------------------------------------------------------------
-- 5.2 TAKIMLAR
-- ---------------------------------------------------------------------

DELIMITER $$
CREATE PROCEDURE sp_TakimListele ()
BEGIN
    SELECT * FROM Takimlar;
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_TakimEkle (
    IN p_TakimAdi VARCHAR(100),
    IN p_KurulusYili INT,
    IN p_Sehir VARCHAR(64),
    IN p_LigKategorisi VARCHAR(64)
)
BEGIN
    INSERT INTO Takimlar (TakimAdi, KurulusYili, Sehir, LigKategorisi)
    VALUES (p_TakimAdi, p_KurulusYili, p_Sehir, p_LigKategorisi);
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_TakimGuncelle (
    IN p_TakimID INT,
    IN p_TakimAdi VARCHAR(100),
    IN p_KurulusYili INT,
    IN p_Sehir VARCHAR(64),
    IN p_LigKategorisi VARCHAR(64)
)
BEGIN
    UPDATE Takimlar
    SET TakimAdi      = p_TakimAdi,
        KurulusYili   = p_KurulusYili,
        Sehir         = p_Sehir,
        LigKategorisi = p_LigKategorisi
    WHERE TakimID = p_TakimID;
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_TakimSil (IN p_TakimID INT)
BEGIN
    DELETE FROM Takimlar WHERE TakimID = p_TakimID;
END $$
DELIMITER ;


-- ---------------------------------------------------------------------
-- 5.3 FUTBOLCULAR
-- ---------------------------------------------------------------------

DELIMITER $$
CREATE PROCEDURE sp_FutbolcuListele ()
BEGIN
    SELECT * FROM Futbolcular;
END $$
DELIMITER ;

-- Takım adıyla birlikte detaylı listeleme (INNER JOIN)
DELIMITER $$
CREATE PROCEDURE sp_FutbolcuDetay ()
BEGIN
    SELECT
        f.FutbolcuID    AS 'ID',
        f.TakimID       AS 'TakimID',
        t.TakimAdi      AS 'Takım',
        f.Ad            AS 'Adı',
        f.Soyad         AS 'Soyadı',
        f.Mevki         AS 'Mevki',
        f.FormaNo       AS 'Forma No',
        f.CezaDurumu    AS 'Ceza Durumu'
    FROM Futbolcular f
    INNER JOIN Takimlar t ON f.TakimID = t.TakimID;
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_FutbolcuEkle (
    IN p_TakimID INT,
    IN p_Ad VARCHAR(64),
    IN p_Soyad VARCHAR(64),
    IN p_Mevki VARCHAR(32),
    IN p_FormaNo INT
)
BEGIN
    INSERT INTO Futbolcular (TakimID, Ad, Soyad, Mevki, FormaNo)
    VALUES (p_TakimID, p_Ad, p_Soyad, p_Mevki, p_FormaNo);
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_FutbolcuGuncelle (
    IN p_FutbolcuID INT,
    IN p_TakimID INT,
    IN p_Ad VARCHAR(64),
    IN p_Soyad VARCHAR(64),
    IN p_Mevki VARCHAR(32),
    IN p_FormaNo INT,
    IN p_CezaDurumu VARCHAR(16)
)
BEGIN
    UPDATE Futbolcular
    SET TakimID    = p_TakimID,
        Ad         = p_Ad,
        Soyad      = p_Soyad,
        Mevki      = p_Mevki,
        FormaNo    = p_FormaNo,
        CezaDurumu = p_CezaDurumu
    WHERE FutbolcuID = p_FutbolcuID;
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_FutbolcuSil (IN p_FutbolcuID INT)
BEGIN
    DELETE FROM Futbolcular WHERE FutbolcuID = p_FutbolcuID;
END $$
DELIMITER ;


-- ---------------------------------------------------------------------
-- 5.4 MAÇLAR
-- ---------------------------------------------------------------------

DELIMITER $$
CREATE PROCEDURE sp_MacListele ()
BEGIN
    SELECT * FROM Maclar;
END $$
DELIMITER ;

-- Takım adlarıyla detaylı listeleme (INNER JOIN)
DELIMITER $$
CREATE PROCEDURE sp_MacDetay ()
BEGIN
    SELECT
        m.MacID            AS 'ID',
        m.EvSahibiTakimID  AS 'Ev ID',
        t1.TakimAdi        AS 'Ev Sahibi',
        m.DeplasmanTakimID AS 'Dep. ID',
        t2.TakimAdi        AS 'Deplasman',
        m.Stadyum          AS 'Stadyum',
        m.MacTarihi        AS 'Tarih',
        m.MacSkoru         AS 'Skor'
    FROM Maclar m
    INNER JOIN Takimlar t1 ON m.EvSahibiTakimID  = t1.TakimID
    INNER JOIN Takimlar t2 ON m.DeplasmanTakimID = t2.TakimID;
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_MacEkle (
    IN p_EvSahibiTakimID INT,
    IN p_DeplasmanTakimID INT,
    IN p_Stadyum VARCHAR(100),
    IN p_MacTarihi DATETIME
)
BEGIN
    INSERT INTO Maclar (EvSahibiTakimID, DeplasmanTakimID, Stadyum, MacTarihi)
    VALUES (p_EvSahibiTakimID, p_DeplasmanTakimID, p_Stadyum, p_MacTarihi);
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_MacGuncelle (
    IN p_MacID INT,
    IN p_EvSahibiTakimID INT,
    IN p_DeplasmanTakimID INT,
    IN p_Stadyum VARCHAR(100),
    IN p_MacTarihi DATETIME,
    IN p_MacSkoru VARCHAR(10)
)
BEGIN
    UPDATE Maclar
    SET EvSahibiTakimID  = p_EvSahibiTakimID,
        DeplasmanTakimID = p_DeplasmanTakimID,
        Stadyum          = p_Stadyum,
        MacTarihi        = p_MacTarihi,
        MacSkoru         = p_MacSkoru
    WHERE MacID = p_MacID;
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_MacSil (IN p_MacID INT)
BEGIN
    DELETE FROM Maclar WHERE MacID = p_MacID;
END $$
DELIMITER ;


-- ---------------------------------------------------------------------
-- 5.5 HAKEM ATAMALARI
-- ---------------------------------------------------------------------

DELIMITER $$
CREATE PROCEDURE sp_AtamaEkle (
    IN p_MacID INT,
    IN p_HakemID INT,
    IN p_HakemGorevi VARCHAR(32)
)
BEGIN
    INSERT INTO HakemAtamalari (MacID, HakemID, HakemGorevi)
    VALUES (p_MacID, p_HakemID, p_HakemGorevi);
END $$
DELIMITER ;

-- Atamaları detaylı listeleme + fonksiyonla net ücret hesaplama
DELIMITER $$
CREATE PROCEDURE sp_AtamaDetay ()
BEGIN
    SELECT
        ha.AtamaID                                AS 'ID',
        ha.MacID                                  AS 'Maç ID',
        CONCAT(t1.TakimAdi, ' vs ', t2.TakimAdi)  AS 'Maç',
        ha.HakemID                                AS 'Hakem ID',
        CONCAT(h.Ad, ' ', h.Soyad)                AS 'Hakem',
        ha.HakemGorevi                            AS 'Görev',
        ha.PerformansPuani                        AS 'Performans',
        fn_MaasHesapla(h.TabanUcret, ha.PerformansPuani) AS 'Net Ücret'
    FROM HakemAtamalari ha
    INNER JOIN Hakemler h  ON ha.HakemID = h.HakemID
    INNER JOIN Maclar m    ON ha.MacID = m.MacID
    INNER JOIN Takimlar t1 ON m.EvSahibiTakimID  = t1.TakimID
    INNER JOIN Takimlar t2 ON m.DeplasmanTakimID = t2.TakimID;
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_AtamaGuncelle (
    IN p_AtamaID INT,
    IN p_MacID INT,
    IN p_HakemID INT,
    IN p_HakemGorevi VARCHAR(32),
    IN p_PerformansPuani INT
)
BEGIN
    UPDATE HakemAtamalari
    SET MacID           = p_MacID,
        HakemID         = p_HakemID,
        HakemGorevi     = p_HakemGorevi,
        PerformansPuani = p_PerformansPuani
    WHERE AtamaID = p_AtamaID;
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_AtamaSil (IN p_AtamaID INT)
BEGIN
    DELETE FROM HakemAtamalari WHERE AtamaID = p_AtamaID;
END $$
DELIMITER ;


-- ---------------------------------------------------------------------
-- 5.6 KART OLAYLARI
-- ---------------------------------------------------------------------

DELIMITER $$
CREATE PROCEDURE sp_KartOlayiEkle (
    IN p_MacID INT,
    IN p_FutbolcuID INT,
    IN p_KartTuru VARCHAR(16),
    IN p_Dakika INT,
    IN p_Aciklama VARCHAR(250)
)
BEGIN
    INSERT INTO KartOlaylari (MacID, FutbolcuID, KartTuru, Dakika, Aciklama)
    VALUES (p_MacID, p_FutbolcuID, p_KartTuru, p_Dakika, p_Aciklama);
END $$
DELIMITER ;

-- Kart olaylarını detaylı listeleme (INNER JOIN)
DELIMITER $$
CREATE PROCEDURE sp_KartOlayDetay ()
BEGIN
    SELECT
        k.OlayID                                 AS 'ID',
        k.MacID                                  AS 'Maç ID',
        CONCAT(t1.TakimAdi, ' - ', t2.TakimAdi)  AS 'Maç',
        k.FutbolcuID                             AS 'Futbolcu ID',
        CONCAT(f.Ad, ' ', f.Soyad)               AS 'Futbolcu',
        k.KartTuru                               AS 'Kart Türü',
        k.Dakika                                 AS 'Dakika',
        k.Aciklama                               AS 'Açıklama'
    FROM KartOlaylari k
    INNER JOIN Futbolcular f ON k.FutbolcuID = f.FutbolcuID
    INNER JOIN Maclar m      ON k.MacID = m.MacID
    INNER JOIN Takimlar t1   ON m.EvSahibiTakimID  = t1.TakimID
    INNER JOIN Takimlar t2   ON m.DeplasmanTakimID = t2.TakimID;
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_KartOlayiGuncelle (
    IN p_OlayID INT,
    IN p_MacID INT,
    IN p_FutbolcuID INT,
    IN p_KartTuru VARCHAR(16),
    IN p_Dakika INT,
    IN p_Aciklama VARCHAR(250)
)
BEGIN
    UPDATE KartOlaylari
    SET MacID      = p_MacID,
        FutbolcuID = p_FutbolcuID,
        KartTuru   = p_KartTuru,
        Dakika     = p_Dakika,
        Aciklama   = p_Aciklama
    WHERE OlayID = p_OlayID;
END $$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE sp_KartOlayiSil (IN p_OlayID INT)
BEGIN
    DELETE FROM KartOlaylari WHERE OlayID = p_OlayID;
END $$
DELIMITER ;


-- =====================================================================
-- 6) ÖRNEK VERİLER (SÜPER LİG 2025-26)
-- ---------------------------------------------------------------------
-- Aşağıdaki bölüm ödevin hocaya teslim aşamasında dolu bir veritabanı
-- görüntüsü verebilmek için 8 takım, 8 hakem, 31 oyuncu, 8 maç,
-- 12 hakem ataması ve 8 kart olayı ekler. Hepsi yalnızca SP'ler
-- üzerinden çağrılır; trigger'lar otomatik tetiklenir.
-- =====================================================================

-- ---------- TAKIMLAR ----------
CALL sp_TakimEkle('Galatasaray',          1905, 'Istanbul', 'Super Lig');
CALL sp_TakimEkle('Fenerbahce',           1907, 'Istanbul', 'Super Lig');
CALL sp_TakimEkle('Besiktas',             1903, 'Istanbul', 'Super Lig');
CALL sp_TakimEkle('Trabzonspor',          1967, 'Trabzon',  'Super Lig');
CALL sp_TakimEkle('Basaksehir',           1990, 'Istanbul', 'Super Lig');
CALL sp_TakimEkle('Konyaspor',            1922, 'Konya',    'Super Lig');
CALL sp_TakimEkle('Antalyaspor',          1966, 'Antalya',  'Super Lig');
CALL sp_TakimEkle('Goztepe',              1925, 'Izmir',    'Super Lig');

-- ---------- HAKEMLER (Gerçek MHK hakemleri) ----------
CALL sp_HakemEkle('Halil Umut',  'Meler',     'Super',         '05321110001', 25000.00);
CALL sp_HakemEkle('Atilla',      'Karaoglan', 'Super',         '05321110002', 24000.00);
CALL sp_HakemEkle('Ali',         'Palabiyik', 'Super',         '05321110003', 23500.00);
CALL sp_HakemEkle('Mete',        'Kalkavan',  'Super',         '05321110004', 23000.00);
CALL sp_HakemEkle('Yasar Kemal', 'Ugurlu',    '1. Klasman',    '05321110005', 18000.00);
CALL sp_HakemEkle('Volkan',      'Bayarslan', '1. Klasman',    '05321110006', 17500.00);
CALL sp_HakemEkle('Cagdas',      'Altay',     '1. Klasman',    '05321110007', 17000.00);
CALL sp_HakemEkle('Arda',        'Kardesler', '2. Klasman',    '05321110008', 12000.00);

-- ---------- FUTBOLCULAR ----------
-- Galatasaray (TakimID=1)
CALL sp_FutbolcuEkle(1, 'Fernando',  'Muslera',     'Kaleci',     1);
CALL sp_FutbolcuEkle(1, 'Wilfried',  'Singo',       'Stoper',     4);
CALL sp_FutbolcuEkle(1, 'Lucas',     'Torreira',    'Orta Saha',  5);
CALL sp_FutbolcuEkle(1, 'Mauro',     'Icardi',      'Forvet',     9);
CALL sp_FutbolcuEkle(1, 'Victor',    'Osimhen',     'Forvet',    11);

-- Fenerbahce (TakimID=2)
CALL sp_FutbolcuEkle(2, 'Dominik',   'Livakovic',   'Kaleci',     1);
CALL sp_FutbolcuEkle(2, 'Sebastian', 'Szymanski',   'Orta Saha', 10);
CALL sp_FutbolcuEkle(2, 'Cengiz',    'Under',       'Kanat',     17);
CALL sp_FutbolcuEkle(2, 'Anderson',  'Talisca',     'Forvet',     9);
CALL sp_FutbolcuEkle(2, 'Edin',      'Dzeko',       'Forvet',     7);

-- Besiktas (TakimID=3)
CALL sp_FutbolcuEkle(3, 'Mert',      'Gunok',       'Kaleci',     1);
CALL sp_FutbolcuEkle(3, 'Gabriel',   'Paulista',    'Stoper',     4);
CALL sp_FutbolcuEkle(3, 'Gedson',    'Fernandes',   'Orta Saha', 30);
CALL sp_FutbolcuEkle(3, 'Ernest',    'Muci',        'Orta Saha', 21);
CALL sp_FutbolcuEkle(3, 'Ciro',      'Immobile',    'Forvet',    17);

-- Trabzonspor (TakimID=4)
CALL sp_FutbolcuEkle(4, 'Ugurcan',   'Cakir',       'Kaleci',     1);
CALL sp_FutbolcuEkle(4, 'Anastasios','Bakasetas',   'Orta Saha', 10);
CALL sp_FutbolcuEkle(4, 'Edin',      'Visca',       'Kanat',     17);
CALL sp_FutbolcuEkle(4, 'Paul',      'Onuachu',     'Forvet',     9);

-- Basaksehir (TakimID=5)
CALL sp_FutbolcuEkle(5, 'Volkan',    'Babacan',     'Kaleci',     1);
CALL sp_FutbolcuEkle(5, 'Ahmed',     'Touba',       'Stoper',     5);
CALL sp_FutbolcuEkle(5, 'Krzysztof', 'Piatek',      'Forvet',     9);

-- Konyaspor (TakimID=6)
CALL sp_FutbolcuEkle(6, 'Bahadir',   'Ozturk',      'Kaleci',     1);
CALL sp_FutbolcuEkle(6, 'Soner',     'Dikmen',      'Orta Saha',  8);
CALL sp_FutbolcuEkle(6, 'Enis',      'Bardhi',      'Orta Saha', 10);

-- Antalyaspor (TakimID=7)
CALL sp_FutbolcuEkle(7, 'Helton',    'Leite',       'Kaleci',     1);
CALL sp_FutbolcuEkle(7, 'Adam',      'Buksa',       'Forvet',     9);
CALL sp_FutbolcuEkle(7, 'Sander',    'van de Streek','Orta Saha', 8);

-- Goztepe (TakimID=8)
CALL sp_FutbolcuEkle(8, 'Mateusz',   'Lis',         'Kaleci',     1);
CALL sp_FutbolcuEkle(8, 'Janderson', 'da Silva',    'Forvet',     9);
CALL sp_FutbolcuEkle(8, 'Romulo',    'Cardoso',     'Kanat',     11);

-- ---------- MACLAR ----------
CALL sp_MacEkle(1, 2, 'NEF Stadyumu',          '2025-09-21 19:00:00');  -- GS - FB
CALL sp_MacEkle(2, 3, 'Sukru Saracoglu',       '2025-10-05 19:00:00');  -- FB - BJK
CALL sp_MacEkle(3, 4, 'Tupras Stadyumu',       '2025-10-19 19:00:00');  -- BJK - TS
CALL sp_MacEkle(4, 1, 'Senol Gunes Stadyumu',  '2025-11-02 19:00:00');  -- TS - GS
CALL sp_MacEkle(1, 5, 'NEF Stadyumu',          '2025-11-09 16:00:00');  -- GS - Basaksehir
CALL sp_MacEkle(2, 6, 'Sukru Saracoglu',       '2025-11-23 19:00:00');  -- FB - Konyaspor
CALL sp_MacEkle(7, 8, 'Antalya Stadyumu',      '2025-11-30 16:00:00');  -- ANT - Goztepe
CALL sp_MacEkle(3, 1, 'Tupras Stadyumu',       '2025-12-14 19:00:00');  -- BJK - GS

-- Skor güncellemeleri (maç sonrası)
CALL sp_MacGuncelle(1, 1, 2, 'NEF Stadyumu',         '2025-09-21 19:00:00', '2-1');
CALL sp_MacGuncelle(2, 2, 3, 'Sukru Saracoglu',      '2025-10-05 19:00:00', '3-2');
CALL sp_MacGuncelle(3, 3, 4, 'Tupras Stadyumu',      '2025-10-19 19:00:00', '1-1');
CALL sp_MacGuncelle(4, 4, 1, 'Senol Gunes Stadyumu', '2025-11-02 19:00:00', '0-2');
CALL sp_MacGuncelle(5, 1, 5, 'NEF Stadyumu',         '2025-11-09 16:00:00', '4-0');
CALL sp_MacGuncelle(6, 2, 6, 'Sukru Saracoglu',      '2025-11-23 19:00:00', '2-0');
CALL sp_MacGuncelle(7, 7, 8, 'Antalya Stadyumu',     '2025-11-30 16:00:00', '1-1');
-- 8. maç henüz oynanmadı, skoru boş kalsın

-- ---------- HAKEM ATAMALARI ----------
-- HakemID: 1=Meler, 2=Karaoglan, 3=Palabiyik, 4=Kalkavan,
--         5=Ugurlu, 6=Bayarslan, 7=Altay, 8=Kardesler
CALL sp_AtamaEkle(1, 1, 'Hakem');             -- GS-FB | Meler
CALL sp_AtamaEkle(1, 5, 'Yardimci Hakem 1');
CALL sp_AtamaEkle(1, 6, 'Yardimci Hakem 2');

CALL sp_AtamaEkle(2, 2, 'Hakem');             -- FB-BJK | Karaoglan
CALL sp_AtamaEkle(2, 7, 'Yardimci Hakem 1');
CALL sp_AtamaEkle(2, 8, 'VAR');

CALL sp_AtamaEkle(3, 3, 'Hakem');             -- BJK-TS | Palabiyik
CALL sp_AtamaEkle(4, 4, 'Hakem');             -- TS-GS  | Kalkavan
CALL sp_AtamaEkle(5, 1, 'Hakem');             -- GS-BSK | Meler
CALL sp_AtamaEkle(6, 2, 'Hakem');             -- FB-KON | Karaoglan
CALL sp_AtamaEkle(7, 3, 'Hakem');             -- ANT-GOZ| Palabiyik
CALL sp_AtamaEkle(8, 4, 'Hakem');             -- BJK-GS | Kalkavan

-- Performans puanı güncelle (gözlemci raporlarına göre)
CALL sp_AtamaGuncelle(1, 1, 1, 'Hakem', 88);
CALL sp_AtamaGuncelle(4, 2, 2, 'Hakem', 92);
CALL sp_AtamaGuncelle(7, 3, 3, 'Hakem', 75);
CALL sp_AtamaGuncelle(8, 4, 4, 'Hakem', 65);

-- ---------- KART OLAYLARI ----------
-- trg_KirmiziKartCeza tetiklendiğinde futbolcunun CezaDurumu otomatik 'Cezalı' olur
-- GS-FB
CALL sp_KartOlayiEkle(1,  3, 'Sari',    34, 'Sert mudahale');             -- Torreira
CALL sp_KartOlayiEkle(1,  7, 'Sari',    52, 'Itiraz');                    -- Szymanski
CALL sp_KartOlayiEkle(1,  4, 'Sari',    78, 'Geciktirme');                -- Icardi
-- FB-BJK
CALL sp_KartOlayiEkle(2, 12, 'Kirmizi', 67, 'Iki sari karttan kirmizi');  -- Paulista -> Cezalı
CALL sp_KartOlayiEkle(2,  9, 'Sari',    23, 'Sert faul');                 -- Talisca
-- BJK-TS
CALL sp_KartOlayiEkle(3, 13, 'Sari',    44, 'Tartisma');                  -- Gedson
CALL sp_KartOlayiEkle(3, 17, 'Sari',    61, 'Sert mudahale');             -- Visca
-- TS-GS
CALL sp_KartOlayiEkle(4, 19, 'Kirmizi', 81, 'Direkt kirmizi');            -- Onuachu -> Cezalı


-- =====================================================================
-- BİTTİ. Doğrulama için aşağıdaki sorgular istenildiği zaman çalıştırılabilir:
--   SELECT * FROM Takimlar;
--   SELECT * FROM Hakemler;
--   SELECT * FROM Futbolcular WHERE CezaDurumu = 'Cezalı';
--   CALL sp_AtamaDetay();
--   CALL sp_MacDetay();
-- =====================================================================
