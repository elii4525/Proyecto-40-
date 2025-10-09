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
id_libro int,
id_usuario int,
foreign key (id_libro) references Libro(idLibro),
foreign key (id_autor) references Autor(idAutor));
GO 