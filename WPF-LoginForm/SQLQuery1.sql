Use BD_JH;

CREATE TABLE Usuario (
    UsuarioID INT PRIMARY KEY IDENTITY(1,1),
    Nombre NVARCHAR(50) NOT NULL,
    Apellidos NVARCHAR(100) NOT NULL,
    Correo NVARCHAR(255) UNIQUE NOT NULL,
    Contrasena NVARCHAR(255) NOT NULL
);

select * from Usuario;

DROP TABLE Usuarios;

CREATE TABLE Vuelos (
    VueloID INT PRIMARY KEY IDENTITY(1,1),
    Aerolinea NVARCHAR(100) NOT NULL,
    Duracion TIME NOT NULL,
    HoraDespegue DATETIME NOT NULL,
    Precio DECIMAL(10, 2) NOT NULL,
    DiaVuelo DATE NOT NULL
);



