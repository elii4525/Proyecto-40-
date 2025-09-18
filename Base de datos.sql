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

create table Usuario (
idUsuario int identity(1, 1) primary key,
nombre varchar(30),
apellido varchar(30),
fechaDeNacimiento date,
rol int,
foreign key (rol) references Rol(idRol)
);

create table 

create table Libro(
idLibro int identity(1, 1) primary key,
nombreLibro varchar(40),
autor int, 
editorial int, 
cantidad int 
);