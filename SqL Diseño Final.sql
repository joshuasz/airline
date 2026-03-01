Create Database BD_JH;

Use BD_JH;

CREATE TABLE Usuario (
    UsuarioID INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(50) NOT NULL,
    Apellidos NVARCHAR(100) NOT NULL,
    Correo NVARCHAR(255) UNIQUE NOT NULL,
    Contrasena NVARCHAR(255) NOT NULL
);


CREATE TABLE Vuelos (
    VueloID INT PRIMARY KEY,
    Aerolinea NVARCHAR(100) NOT NULL,
    Duracion TIME NOT NULL,
    HoraDespegue DATETIME NOT NULL,
    HoraLlegada DATETIME NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL,
    DiaVuelo DATE NOT NULL,
    CantidadPasajeros INT NOT NULL,
    Destino NVARCHAR(100) NOT NULL,
    NumeroEscalas INT NOT NULL,
    TipoViaje NVARCHAR(20) NOT NULL,
    TipoAvion NVARCHAR(50) NOT NULL,
    RegresoID INT,
    FechaRegreso DATE,
    CONSTRAINT UQ_Vuelos_VueloID UNIQUE (VueloID),
    CONSTRAINT CK_Vuelos_TipoViaje CHECK (TipoViaje IN ('Solo Ida', 'Ida y vuelta')),
    CONSTRAINT CK_Vuelos_FechaRegreso CHECK (
        (TipoViaje = 'Solo Ida' AND FechaRegreso IS NULL)
        OR (TipoViaje = 'Ida y vuelta' AND FechaRegreso IS NOT NULL)
    )
);


INSERT INTO Vuelos (VueloID, Aerolinea, Duracion, HoraDespegue, HoraLlegada, Precio, DiaVuelo, CantidadPasajeros, Destino, NumeroEscalas, TipoViaje, RegresoID, FechaRegreso, TipoAvion)
VALUES 
(0650, 'Avianca', '02:20:00', '2023-04-14T09:50:00', '2023-04-14T12:10:00', 180.00, '2023-04-14', 200, 'Cancún,Mexico', 0, 'Solo Ida', NULL, NULL, 'Boeing 737'),
(2970, 'British Airways', '14:33:00', '2023-04-15T13:42:00', '2023-04-16T04:15:00', 2053.00, '2023-04-25', 509, 'Londres,Reino Unido', 1, 'Ida y vuelta', 2971, '2023-05-05', 'Airbus A380'),
(8057, 'SWISS', '11:15:00', '2023-04-16T15:35:00', '2023-04-16T23:50:00', 3370.00, '2023-04-16', 310, 'Zúrich,Suiza', 0, 'Solo Ida', NULL, NULL, 'Boeing 777'),
(3507, 'Copa Airlines', '03:57:00', '2023-04-17T06:12:00', '2023-04-24T09:10:00', 360.00, '2023-04-24', 100, 'Willemstad,Curazao', 1, 'Ida y vuelta', 3508, '2023-05-12', 'Embraer E190'),
(2489, 'LATAM Airlines', '03:40:00', '2023-04-20T17:15:00', '2023-04-20T20:55:00', 175.00, '2023-04-19', 180, 'Lima,Perú', 0, 'Solo Ida', NULL, NULL, 'Airbus A320'),
(0645, 'Avianca', '01:55:00', '2023-04-23T11:10:00', '2023-04-23T13:05:00', 120.00, '2023-04-18', 100, 'Medellin,Colombia', 0, 'Solo Ida', NULL, NULL, 'Embraer E170');

Delete from Vuelos;

CREATE VIEW VuelosConEscalasFormato
AS
SELECT
    VueloID,
    Aerolinea,
    Duracion,
    HoraDespegue,
    HoraLlegada,
    Precio,
    DiaVuelo,
    CantidadPasajeros,
    Destino,
    CASE
        WHEN NumeroEscalas = 0 THEN 'Directo'
        ELSE CAST(NumeroEscalas AS NVARCHAR(20))
    END AS NumeroEscalas,
    TipoViaje,
    RegresoID,
    FechaRegreso,
    TipoAvion
FROM Vuelos;

CREATE VIEW VuelosTipoViajeFormato
AS
SELECT
    VueloID,
    Aerolinea,
    Duracion,
    HoraDespegue,
    HoraLlegada,
    Precio,
    DiaVuelo,
    CantidadPasajeros,
    Destino,
    NumeroEscalas,
    CASE
        WHEN TipoViaje = 'Solo Ida' THEN '-'
        ELSE TipoViaje
    END AS TipoViaje,
    TipoAvion,
    RegresoID,
    FechaRegreso
FROM Vuelos;


CREATE TABLE Reservas (
    ReservaID INT PRIMARY KEY IDENTITY(1, 1),
    VueloID INT NOT NULL,
    CantidadPasajeros INT NOT NULL,
    FechaReserva DATE NOT NULL,
    CONSTRAINT FK_Reservas_VueloID FOREIGN KEY (VueloID) REFERENCES dbo.Vuelos (VueloID)
);


CREATE TABLE Personas (
    Cedula CHAR(9) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    Apellido NVARCHAR(50) NOT NULL,
    CantidadMaletas INT NOT NULL,
    Pasajeros TINYINT NOT NULL CHECK (Pasajeros >= 1 AND Pasajeros <= 5),
    CodigoPasajero CHAR(6) NOT NULL,
    Paquete NVARCHAR(10) NOT NULL
);

ALTER TABLE Personas
ADD FechaIngreso DATETIME NOT NULL DEFAULT GETDATE();

CREATE TABLE Factura (
   ID_Factura INT IDENTITY(1,1),
   ID_Vuelo INT NOT NULL,
   Fecha_Vuelo DATE NOT NULL,
   HoraDespegue DATETIME NOT NULL,
   Destino_Vuelo VARCHAR(50) NOT NULL,
   Cant_Boletos INT NOT NULL,
   Tipo_Paquete VARCHAR(50) NOT NULL,
   Precio_Boletos FLOAT NOT NULL,
   Precio_Total FLOAT NOT NULL,
   PRIMARY KEY(ID_Factura)
);

Delete from Vuelos;