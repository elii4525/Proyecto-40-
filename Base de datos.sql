-- Sistema de Gestion de Biblioteca Municipal
create database SGBM2A
go
use SGBM2A
go

-- Tablas
create table Rol (
idRol int identity(1, 1) primary key,
nombreRol varchar(20),
descripcionRol varchar(100)
);
GO 

create table Usuario (
idUsuario int identity(1, 1) primary key,
nombre varchar(30) not null,
apellido varchar(30) not null,
dui varchar (10) unique not null,
fechaDeNacimiento date not null,
direccion varchar (150),
correo varchar (80) unique not null,
contraseña varchar (250),
cantidadPrestamos int not null default 0,
id_rol int,
foreign key (id_rol) references Rol(idRol)
);
GO 

create table Categoria (
idCategoria int identity (1,1) primary key,
nombreCategoria varchar (30) not null);
GO

create table Editorial (
idEditorial int identity (1,1) primary key,
nombre varchar (30) not null);
GO

create table Libro (
idLibro int identity (1,1) primary key,
isbn varchar (20) not null unique,
titulo varchar (30) not null,
paginas int not null,
fechaPublicacion date, 
id_editorial int,
Foreign key (id_editorial) references Editorial(idEditorial) ON DELETE CASCADE);
GO

---TABLA INTERMEDIA
create table LibroCategoria (
id_libro int,
id_categoria int,
Primary key (id_libro, id_categoria),
foreign key (id_libro) references Libro(idLibro) ON DELETE CASCADE,
foreign key (id_categoria) references Categoria (idCategoria) ON DELETE CASCADE);
GO

create table Autor (
idAutor int identity (1,1) primary key,
nombre varchar (30) not null,
apellido varchar (30) not null,
fechaNacimiento date not null,
nacionalidad varchar (40) not null);
GO 

---TABLA INTERMEDIA
create table LibroAutor (
id_libro int,
id_autor int,
primary key (id_libro, id_autor),
foreign key (id_libro) references Libro(idLibro) ON DELETE CASCADE,
foreign key (id_autor) references Autor(idAutor) ON DELETE CASCADE);
GO

create table Prestamo (
idPrestamo int identity (1,1) primary key,
duracion varchar (100) not null,
fechaInicio date not null,
fechaEntrega date not null,
id_usuario int,
foreign key (id_usuario) references Usuario(idUsuario));
GO 

---TABLA INTERMEDIA
create table DetallePrestamo (
id_libro int,
id_Prestamo int,
cantidadLibro int not null default 1,
estadoLibro varchar (20),
foreign key (id_libro) references Libro (idLibro),
foreign key (id_Prestamo) references Prestamo(idPrestamo) on delete cascade);
GO

create table Multa (
idMulta int identity (1,1) primary key,
fecha date not null,
monto decimal (8,2) not null,
causa varchar (100),
id_prestamo int,
foreign key (id_prestamo) references Prestamo(idPrestamo) On delete cascade);
GO

create table Devolucion (
idDevolucion int identity (1,1) primary key,
fecha date not null,
causa varchar (100),
estadoEntrega varchar (30) not null,
id_prestamo int,
foreign key (id_prestamo) references Prestamo(idPrestamo) on delete cascade);
GO 

select *from Usuario
Select *from Rol
Select *from Categoria
Select *from Editorial
Select *from Devolucion
Select *from Multa
Select *from DetallePrestamo
Select *from Prestamo
Select *from Libro
Select *from LibroAutor
Select *from Autor 
Select *from LibroCategoria
GO

--CONSULTAS
Select idCategoria as Código, nombreCategoria as Nombre from Categoria
GO 

Select idEditorial as Código, nombre as Nombre from Editorial
GO

Select idAutor as Código, nombre as Nombre, apellido as Apellido, fechaNacimiento 
as [Fecha de Nacimiento], nacionalidad as Nacionalidad from Autor
GO

--ESTA VISTA ES PARA EL DGV DE DEVOLUCIONES
create view CargaDevoluciones AS
Select idDevolucion as Código, fecha as Fecha, causa as Causa, estadoEntrega as [Estado del libro],
nombre as [Usuario] from Devolucion
Inner Join 
Prestamo as p ON p.idPrestamo = Devolucion.id_prestamo
Inner Join 
Usuario as u ON u.idUsuario = p.id_usuario
GO

---VISTA DEL JOIN ANTERIOR (para la consulta en c#)
Select *from CargaDevoluciones;
GO

Create view CargaLibros AS
Select idLibro as Código, isbn as ISBN, titulo as Título, paginas as [Número de Páginas], 
fechaPublicacion as [Fecha de Publicación], nombre from Libro
Inner Join 
Editorial as e ON e.idEditorial = Libro.id_editorial
GO

Select *from CargaLibros;
GO


---Es para que salgan la cantidad de prestamos pendientes en el dgv Usuario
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
    u.id_rol
FROM Usuario u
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
    u.id_rol;