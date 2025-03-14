CREATE TABLE categories(
    id serial PRIMARY KEY,
    category varchar (30) NOT NULL
);

CREATE TABLE products(
    sku serial PRIMARY KEY,
    name varchar (50) NOT NULL,
    manufacturer varchar (50) NOT NULL,
    retail_price decimal (10, 2) NOT NULL,
    sales_price_vat decimal (10, 2) NOT NULL,--10 before the comma, 2 after
    sales_price decimal (10,2) GENERATED ALWAYS AS (sales_price_vat * 0.8) STORED,
    height integer NOT NULL,
    width integer NOT NULL,
    depth integer NOT NULL,
    weight decimal NOT NULL,
    color varchar (30) NOT NULL,
    long_descr text NOT NULL,
    short_descr text GENERATED ALWAYS AS (LEFT(long_descr, 150)) STORED,--takes the first 150 chars of long_descr
    date_added timestamp DEFAULT CURRENT_TIMESTAMP NOT NULL
);

CREATE TABLE types(
    product integer NOT NULL REFERENCES products(sku),
    category integer NOT NULL REFERENCES categories(id)
);


-- Indsæt produkter i produkt-tabellen
INSERT INTO products (name, manufacturer, retail_price, sales_price_vat, height, width, depth, weight, color, long_descr) VALUES
-- Desktop PCs
('Logitech G Pro X Superlight', 'Logitech', 999, 999, 125, 63, 40, 0.063, 'Black', 'Logitech G Pro X Superlight er en ultralet gaming-mus med HERO 25K sensor, trådløs LIGHTSPEED teknologi, og op til 70 timers batterilevetid. Designet til professionelle esports-atleter, reducerer denne mus friktion og vægt for optimal præcision og ydeevne.'),
('Razer DeathAdder V3 Pro', 'Razer', 1199, 1199, 127, 68, 44, 0.063, 'White', 'Razer DeathAdder V3 Pro er en trådløs gaming-mus med Razer Focus Pro 30K optisk sensor, ultralet design på kun 63g og HyperSpeed Wireless teknologi. Med en batterilevetid på op til 90 timer er den perfekt til intense gaming-sessioner og turneringsbrug.'),
('SteelSeries Apex Pro TKL', 'SteelSeries', 1699, 1699, 355, 128, 42, 1.1, 'Black', 'SteelSeries Apex Pro TKL er et mekanisk gaming-tastatur med OmniPoint 2.0 justerbare switcher, som giver mulighed for lynhurtige tastetryk. TKL-designet gør det pladsbesparende, mens magnetiske håndledsstøtte sikrer komfort. RGB-baggrundsbelysning og aluminium chassis sikrer holdbarhed og stil.'),
('Corsair K70 RGB MK.2', 'Corsair', 1399, 1399, 438, 166, 40, 1.25, 'Black', 'Corsair K70 RGB MK.2 er et mekanisk gaming-tastatur med Cherry MX Red switches, holdbart aluminium chassis og RGB-baggrundsbelysning. Med dedikerede multimedieknapper og 8 MB indbygget hukommelse til makroer er det et perfekt valg til seriøse gamere og professionelle brugere.'),
-- Monitors
('ASUS ROG Swift PG259QN', 'ASUS', 4499, 4499, 557, 379, 236, 6.2, 'Black', 'ASUS ROG Swift PG259QN er en 24.5-tommer FHD gaming-skærm med en opdateringshastighed på 360Hz og 1ms responstid. Med NVIDIA G-Sync teknologi, HDR10-understøttelse og ergonomisk design er den ideel til esports-entusiaster, der kræver den bedste ydeevne og minimal input lag.'),
('LG UltraGear 27GN950', 'LG', 5999, 5999, 614, 364, 271, 7.3, 'Black', 'LG UltraGear 27GN950 er en 27-tommer 4K UHD gaming-skærm med Nano IPS teknologi, 1ms responstid og 144Hz opdateringshastighed. Den understøtter NVIDIA G-Sync, HDR600 og har et bredt farvespektrum, hvilket gør den perfekt til både gaming og kreativt arbejde.'),
-- Graphics Cards
('NVIDIA GeForce RTX 4090', 'NVIDIA', 15999, 15999, 310, 140, 60, 2.2, 'Black', 'NVIDIA GeForce RTX 4090 er et high-end grafikkort med Ada Lovelace arkitektur, 24GB GDDR6X VRAM og Ray Tracing-teknologi. Ideelt til 4K gaming og AI-accelererede opgaver, giver dette kort ekstrem ydeevne til entusiaster og professionelle brugere.'),
('AMD Radeon RX 7900 XTX', 'AMD', 10999, 10999, 287, 120, 50, 1.9, 'Black', 'AMD Radeon RX 7900 XTX leverer topklasse gaming-ydelse med RDNA 3 arkitektur, 24GB GDDR6 hukommelse og support for ray tracing. Ideelt til 4K gaming med avanceret billedbehandling og høj energieffektivitet.');


SELECT * FROM products;