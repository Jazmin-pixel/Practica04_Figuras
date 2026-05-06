Create database Crud_2_19858939
GO

USE Crud_2_19858939
GO

CREATE TABLE Alumno (
    CodigoAlumno char(8) NOT NULL,
    PrimerNombre varchar(20) NULL,
    SegundoNombre varchar(20) NOT NULL,
    PrimerApellido varchar(20) NULL,
    SegundoApellido varchar(20) NOT NULL,
    Edad int NULL,
    Direccion varchar(100) NULL,
    PRIMARY KEY (CodigoAlumno)
);

CREATE TABLE Materia (
    CodigoMateria char(5) NOT NULL,
    NombreMateria varchar(25) NULL,
    UV int NULL,
    Prerequisitos varchar(150) NULL,
    PRIMARY KEY (CodigoMateria)
);

select * from Alumno;
select * from Materia;