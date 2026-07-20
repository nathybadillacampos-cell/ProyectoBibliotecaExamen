-- Crear base de datos
CREATE DATABASE biblioteca;
GO

USE biblioteca;
GO

-- Tabla Libro
CREATE TABLE Libro
(
    id INT PRIMARY KEY IDENTITY(100,1),
    nombre VARCHAR(50) NOT NULL
);

-- Tabla Usuario
CREATE TABLE Usuario
(
    cedula VARCHAR(12) PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL,
    edad INT DEFAULT 1
);

-- Tabla Reservacion
(
    IdLibro INT,
    cedulaUsuario VARCHAR(12),
    fecha_reserva DATETIME,

    CONSTRAINT FK_LIBRO
        FOREIGN KEY (IdLibro)
        REFERENCES Libro(id),

    CONSTRAINT FK_CEDULAUSUARIO
        FOREIGN KEY (cedulaUsuario)
        REFERENCES Usuario(cedula)
);

-- Datos iniciales
INSERT INTO Libro (nombre)
VALUES
('Don Quijote de la Mancha'),
('Harry Potter');

-- Verificar datos
SELECT * FROM Libro;