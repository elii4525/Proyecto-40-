-- ============================================================
-- SISTEMA DE GESTIÓN DE BIBLIOTECA MUNICIPAL (SGBM2AS)
-- ============================================================
USE master;
GO

IF DB_ID('SGBM2AS') IS NOT NULL
BEGIN
    ALTER DATABASE SGBM2AS SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE SGBM2AS;
END;
GO

CREATE DATABASE SGBM2AS;
GO
USE SGBM2AS;
GO


-- ============================================================
-- TABLAS PRINCIPALES
-- ============================================================

CREATE TABLE Rol (
    idRol INT IDENTITY(1, 1) PRIMARY KEY,
    nombreRol VARCHAR(20),
    descripcionRol VARCHAR(100)
);
GO

CREATE TABLE Usuario (
    idUsuario INT IDENTITY(1, 1) PRIMARY KEY,
    nombre VARCHAR(30) NOT NULL,
    apellido VARCHAR(30) NOT NULL,
    dui VARCHAR(10) UNIQUE NOT NULL,
    fechaDeNacimiento DATE NOT NULL,
    direccion VARCHAR(150),
    correo VARCHAR(80) UNIQUE NOT NULL,
    contraseña VARCHAR(250),
    cantidadPrestamos INT NOT NULL DEFAULT 0,
    id_rol INT,
    FOREIGN KEY (id_rol) REFERENCES Rol(idRol)
);
GO

CREATE TABLE Categoria (
    idCategoria INT IDENTITY(1,1) PRIMARY KEY,
    nombreCategoria VARCHAR(30) NOT NULL
);
GO

CREATE TABLE Editorial (
    idEditorial INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(30) NOT NULL
);
GO

CREATE TABLE Autor (
    idAutor INT IDENTITY(1,1) PRIMARY KEY,
    nombre VARCHAR(30) NOT NULL,
    apellido VARCHAR(30) NOT NULL,
    fechaNacimiento DATE NOT NULL,
    nacionalidad VARCHAR(40) NOT NULL
);
GO

CREATE TABLE Libro (
    idLibro INT IDENTITY(1,1) PRIMARY KEY,
    isbn VARCHAR(20) NOT NULL UNIQUE,
    titulo VARCHAR(30) NOT NULL,
    paginas INT NOT NULL,
    stock INT NOT NULL DEFAULT 1,
    fechaPublicacion DATE,
    id_editorial INT,
    id_autor INT,
    id_categoria INT,
    FOREIGN KEY (id_categoria) REFERENCES Categoria(idCategoria) ON DELETE CASCADE,
    FOREIGN KEY (id_autor) REFERENCES Autor(idAutor),
    FOREIGN KEY (id_editorial) REFERENCES Editorial(idEditorial) ON DELETE CASCADE
);
GO



CREATE TABLE Prestamo (
    idPrestamo INT IDENTITY(1,1) PRIMARY KEY,
    duracion VARCHAR(100) NOT NULL,
    fechaInicio DATE NOT NULL,
    fechaEntrega DATE NOT NULL,
    id_usuario INT,
    FOREIGN KEY (id_usuario) REFERENCES Usuario(idUsuario)
);
GO

CREATE TABLE DetallePrestamo (
    id_libro INT,
    id_Prestamo INT,
    cantidadLibro INT NOT NULL DEFAULT 1,
    estadoLibro VARCHAR(20),
    FOREIGN KEY (id_libro) REFERENCES Libro(idLibro),
    FOREIGN KEY (id_Prestamo) REFERENCES Prestamo(idPrestamo) ON DELETE CASCADE
);
GO

CREATE TABLE Multa (
    idMulta INT IDENTITY(1,1) PRIMARY KEY,
    fecha DATE NOT NULL,
    monto DECIMAL(8,2) NOT NULL,
    causa VARCHAR(100),
    id_prestamo INT,
    FOREIGN KEY (id_prestamo) REFERENCES Prestamo(idPrestamo) ON DELETE CASCADE
);
GO

CREATE TABLE Devolucion (
    idDevolucion INT IDENTITY(1,1) PRIMARY KEY,
    fecha DATE NOT NULL,
    causa VARCHAR(100),
    estadoEntrega VARCHAR(30) NOT NULL,
    id_prestamo INT,
    FOREIGN KEY (id_prestamo) REFERENCES Prestamo(idPrestamo) ON DELETE CASCADE
);
GO

-- ============================================================
-- VISTAS
-- ============================================================

-- Vista: CargaDevoluciones
CREATE VIEW CargaDevoluciones AS
SELECT 
    idDevolucion AS Código, 
    fecha AS Fecha, 
    causa AS Causa, 
    estadoEntrega AS [Estado del libro],
    nombre AS [Usuario] 
FROM Devolucion
INNER JOIN Prestamo AS p ON p.idPrestamo = Devolucion.id_prestamo
INNER JOIN Usuario AS u ON u.idUsuario = p.id_usuario;
GO

-- Vista: CargaLibros
CREATE VIEW CargaLibros AS
SELECT 
    idLibro AS Código, 
    isbn AS ISBN, 
    titulo AS Título, 
    stock AS Stock, 
    paginas AS [Número de Páginas], 
    fechaPublicacion AS [Fecha de Publicación], 
    nombre 
FROM Libro
INNER JOIN Editorial AS e ON e.idEditorial = Libro.id_editorial;
GO

-- Vista: Usuario con préstamos pendientes
CREATE VIEW vw_UsuariosPrestamosPendientes AS
SELECT 
    u.idUsuario,
    u.nombre,
    u.apellido,
    u.dui,
    u.fechaDeNacimiento,
    u.direccion,
    u.correo,
    u.contraseña,
    COUNT(CASE WHEN d.idDevolucion IS NULL THEN 1 END) AS prestamosPendientes,
    nombreRol AS Rol
FROM Usuario u
INNER JOIN Rol AS r ON r.idRol = u.id_rol
LEFT JOIN Prestamo p ON p.id_usuario = u.idUsuario
LEFT JOIN Devolucion d ON d.id_prestamo = p.idPrestamo
GROUP BY 
    u.idUsuario,
    u.nombre,
    u.apellido,
    u.dui,
    u.fechaDeNacimiento,
    u.direccion,
    u.correo,
    u.contraseña,
    r.nombreRol;
GO

-- Vista: LibroDisponibilidad
CREATE VIEW LibroDisponibilidad AS
SELECT 
    l.idLibro AS Código,
    l.isbn AS ISBN,
    l.titulo AS Título,
    l.paginas AS [Cantidad de Páginas],
    l.stock AS Stock,
    l.fechaPublicacion AS [Fecha de Publicacion],
    l.stock - ISNULL(SUM(CASE WHEN d.idDevolucion IS NULL THEN dp.cantidadLibro END), 0) AS cantidadDisponible
FROM Libro l
LEFT JOIN DetallePrestamo dp ON dp.id_libro = l.idLibro
LEFT JOIN Prestamo p ON p.idPrestamo = dp.id_Prestamo
LEFT JOIN Devolucion d ON d.id_prestamo = p.idPrestamo
GROUP BY l.idLibro, l.titulo, l.stock, l.isbn, l.paginas, l.fechaPublicacion
HAVING (l.stock - ISNULL(SUM(CASE WHEN d.idDevolucion IS NULL THEN dp.cantidadLibro END), 0)) > 0;
GO

-- Vista: vw_LibrosDisponibles
CREATE VIEW vw_LibrosDisponibles AS
SELECT 
    l.idLibro AS IdLibro,
    l.titulo AS Título,
    l.stock AS StockTotal,
    (l.stock - ISNULL(SUM(CASE 
                            WHEN d.idDevolucion IS NULL 
                            THEN dp.cantidadLibro 
                            ELSE 0 
                          END), 0)
    ) AS Disponibles
FROM Libro l
LEFT JOIN DetallePrestamo dp ON dp.id_libro = l.idLibro
LEFT JOIN Prestamo p ON p.idPrestamo = dp.id_Prestamo
LEFT JOIN Devolucion d ON d.id_prestamo = p.idPrestamo
GROUP BY l.idLibro, l.titulo, l.stock;
GO

-- ============================================================
-- PROCEDIMIENTOS ALMACENADOS
-- ============================================================


CREATE PROCEDURE sp_insertarPrimerUsuario
    @nombre VARCHAR(30),
    @apellido VARCHAR(30),
    @dui VARCHAR(10),
    @fechaDeNacimiento DATE,
    @correo VARCHAR(80),
    @contraseña VARCHAR(250)
AS
BEGIN
    DECLARE @idRolAdmin INT;
    SELECT @idRolAdmin = idRol FROM Rol WHERE nombreRol = 'Administrador';

    INSERT INTO Usuario (nombre, apellido, dui, fechaDeNacimiento, correo, contraseña, id_rol)
    VALUES (@nombre, @apellido, @dui, @fechaDeNacimiento, @correo, @contraseña, @idRolAdmin);
END;
GO

CREATE PROCEDURE sp_existeUsuario
AS
BEGIN
    SELECT COUNT(*) 
    FROM Usuario
    WHERE id_rol = (SELECT idRol FROM Rol WHERE nombreRol = 'Administrador');
END;
GO

CREATE PROCEDURE sp_buscarDisponibilidad
    @titulo NVARCHAR(100) = NULL
AS
BEGIN
    SELECT 
        l.idLibro,
        l.titulo,
        l.stock AS StockTotal,
        (l.stock - ISNULL(SUM(CASE 
                                WHEN d.idDevolucion IS NULL 
                                THEN dp.cantidadLibro 
                                ELSE 0 
                              END), 0)
        ) AS Disponibles
    FROM Libro l
    LEFT JOIN DetallePrestamo dp ON dp.id_libro = l.idLibro
    LEFT JOIN Prestamo p ON p.idPrestamo = dp.id_Prestamo
    LEFT JOIN Devolucion d ON d.id_prestamo = p.idPrestamo
    WHERE @titulo IS NULL OR l.titulo LIKE '%' + @titulo + '%'
    GROUP BY l.idLibro, l.titulo, l.stock;
END;
GO

INSERT INTO Rol (nombreRol, descripcionRol)
VALUES 
('Administrador', 'Acceso total al sistema'),
('Bibliotecario', 'Gestiona préstamos, multas y devoluciones'),
('Usuario', 'Solo uso para seleccionar en préstamos o devoluciones');

-- ============================================================
-- CONSULTAS DE PRUEBA
-- ============================================================

SELECT * FROM Usuario;
SELECT * FROM Rol;
SELECT * FROM Categoria;
SELECT * FROM Editorial;
SELECT * FROM Autor;
SELECT * FROM Libro;
SELECT * FROM Prestamo;
SELECT * FROM DetallePrestamo;
SELECT * FROM Devolucion;
SELECT * FROM Multa;
SELECT * FROM CargaDevoluciones;
SELECT * FROM CargaLibros;
SELECT * FROM vw_UsuariosPrestamosPendientes;
SELECT * FROM LibroDisponibilidad;
SELECT * FROM vw_LibrosDisponibles;
GO


SELECT 
                    l.idLibro AS Código,
                    l.isbn AS ISBN,
                    l.titulo AS Título,
                    l.paginas AS [Número de Páginas],
                    l.stock AS Stock,
                    l.fechaPublicacion AS [Fecha de Publicación],
                    e.nombre AS Editorial,
                    a.nombre + ' ' + a.apellido AS Autor,
                    c.nombreCategoria AS Categoría
                FROM Libro l
                INNER JOIN Editorial e ON e.idEditorial = l.id_editorial
                INNER JOIN Autor a ON a.idAutor = l.id_autor
                INNER JOIN Categoria c ON c.idCategoria = l.id_categoria