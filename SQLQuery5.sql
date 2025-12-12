INSERT INTO [dbo].[Costumers] (FirstName, LastName, Address, Phone, Email)
VALUES
('Gábor', 'Kovács', 'Budapest, Fõ utca 12', '+36 30 111 1111', 'gabor.kovacs@example.com'),
('Anna', 'Szabó', 'Budapest, Dózsa Gy. út 45', '+36 30 222 2222', 'anna.szabo@example.com'),
('Péter', 'Nagy', 'Debrecen, Kossuth tér 8', '+36 30 333 3333', 'peter.nagy@example.com'),
('Eszter', 'Tóth', 'Szeged, Rózsa utca 27', '+36 30 444 4444', 'eszter.toth@example.com'),
('Zoltán', 'Varga', 'Pécs, Arany János utca 4', '+36 30 555 5555', 'zoltan.varga@example.com'),
('Kata', 'Horváth', 'Gyõr, Baross út 15', '+36 30 666 6666', 'kata.horvath@example.com'),
('Tamás', 'Kiss', 'Miskolc, Petõfi utca 3', '+36 30 777 7777', 'tamas.kiss@example.com'),
('Judit', 'Molnár', 'Székesfehérvár, Pozsonyi út 9', '+36 30 888 8888', 'judit.molnar@example.com'),
('Balázs', 'Farkas', 'Eger, Klapka tér 6', '+36 30 999 9999', 'balazs.farkas@example.com'),
('Lilla', 'Balogh', 'Sopron, Vasvári Pál utca 2', '+36 30 101 0101', 'lilla.balogh@example.com');


INSERT INTO [dbo].[Products] (Name, Price)
VALUES
('Margherita Pizza', 1890.00),
('Pepperoni Pizza', 2290.00),
('Hawaii Pizza', 2490.00),
('BBQ Chicken Pizza', 2690.00),
('Four Cheese Pizza', 2590.00),
('Prosciutto Pizza', 2790.00),
('Vegetarian Pizza', 2390.00),
('Diavola Pizza', 2890.00),
('Tonno Pizza', 2590.00),
('Carbonara Pizza', 2990.00);

INSERT INTO [dbo].[Orders] (OrderPlaced, OrderFulFilled, CostumerId)
VALUES
('2024-02-01 11:05:00', '2024-02-01 11:40:00', 1),
('2024-02-01 11:20:00', NULL, 2),
('2024-02-01 12:10:00', '2024-02-01 12:50:00', 3),
('2024-02-01 12:25:00', NULL, 4),
('2024-02-01 13:30:00', '2024-02-01 14:05:00', 5),
('2024-02-01 13:50:00', NULL, 6),
('2024-02-01 14:15:00', '2024-02-01 14:55:00', 7),
('2024-02-01 15:00:00', NULL, 8),
('2024-02-01 15:20:00', '2024-02-01 15:55:00', 9),
('2024-02-01 16:10:00', NULL, 10);

INSERT INTO [dbo].[OrderDetails] (Quantity, ProductId, OrderId)
VALUES
(1, 1, 1),   -- Margherita
(2, 2, 1),   -- Pepperoni

(1, 3, 2),   -- Hawaii

(2, 4, 3),   -- BBQ Chicken
(1, 5, 3),   -- Four Cheese

(1, 6, 4),   -- Prosciutto

(3, 7, 5),   -- Vegetarian

(2, 8, 6),   -- Diavola

(1, 9, 7),   -- Tonno
(1, 1, 7),   -- Margherita

(2, 10, 8),  -- Carbonara

(1, 2, 9),   -- Pepperoni
(2, 3, 9),   -- Hawaii

(1, 4, 10);  -- BBQ Chicken
