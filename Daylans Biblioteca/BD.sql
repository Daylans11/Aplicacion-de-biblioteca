Create Database Biblioteca
GO

Use Biblioteca;
GO

CREATE TABLE Roles (
    id_rol INT IDENTITY(1,1) PRIMARY KEY,
    nombre_rol VARCHAR(50) NOT NULL
);

INSERT INTO Roles (nombre_rol)
VALUES ('Administrador'),
       ('Bibliotecario');
select * from Roles



CREATE TABLE autores (
    id_autor INT IDENTITY(1,1) PRIMARY KEY,
    nombre_autor VARCHAR(100) NOT NULL,
    pais VARCHAR(50),
    email VARCHAR(100),
    estado BIT NOT NULL
);

CREATE TABLE ubicacion (
    id_ubicacion INT IDENTITY(1,1) PRIMARY KEY,
    pasillo VARCHAR(20),
    estanteria VARCHAR(20)
);

CREATE TABLE lectores (
    id_lector INT IDENTITY(1,1) PRIMARY KEY,
    nombre_lector VARCHAR(100) NOT NULL,
    direccion_lector VARCHAR(200),
    telefono_lector VARCHAR(20),
    email_lector VARCHAR(100),
    estado BIT NOT NULL
);

insert into lectores (nombre_lector, direccion_lector,telefono_lector,email_lector, estado)
values 
('Sebastian', 'villa marina', '111-111-111', 'pokesebas2025@gmail.com', 1)

CREATE TABLE generos (
    id_genero INT IDENTITY(1,1) PRIMARY KEY,
    nombre_genero VARCHAR(100)
);

CREATE TABLE Usuarios (
    id_usuario INT IDENTITY(1,1) PRIMARY KEY,
    Nombre_Usuario VARCHAR(100),
    email VARCHAR(150),
    telefono VARCHAR(15),
    usuario VARCHAR(50) NOT NULL,
    clave VARCHAR(255) NOT NULL,
    id_rol INT NOT NULL,
    estado BIT NOT NULL,
    FOREIGN KEY (id_rol) REFERENCES Roles(id_rol)
);

INSERT INTO Usuarios
(Nombre_Usuario, email, telefono, usuario, clave, id_rol, estado)
VALUES
('Daylans', 'daylans@email.com', '0000000000', 'Dayns', '12345', 1, 1),

('Joel', 'joel@email.com', '0000000000', 'Joel', '678910', 2, 1);
select * from Usuarios


CREATE TABLE libros (
    id_libro INT IDENTITY(1,1) PRIMARY KEY,
    titulo_libro VARCHAR(200) NOT NULL,
    id_genero INT NOT NULL,
    id_autor INT NOT NULL,
    isbn VARCHAR(20),
    cant_paginas INT,
    id_ubicacion INT NOT NULL,
    stock INT,
    id_usuario INT NOT NULL,
    fecha_creacion DATETIME DEFAULT GETDATE(),
    estado BIT NOT NULL,
    FOREIGN KEY (id_genero) REFERENCES generos(id_genero),
    FOREIGN KEY (id_autor) REFERENCES autores(id_autor),
    FOREIGN KEY (id_ubicacion) REFERENCES ubicacion(id_ubicacion),
    FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario)
);

CREATE TABLE prestamos (
    id_prestamo INT IDENTITY(1,1) PRIMARY KEY,
    fecha_prestamo DATE NOT NULL, 
    id_lector INT NOT NULL,
    fecha_entrega DATE,
    fecha_devolucion DATE,
    id_usuario INT NOT NULL,
    estado VARCHAR(50),
    FOREIGN KEY (id_lector) REFERENCES lectores(id_lector),
    FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario)
);

create PROCEDURE sp_listar_ubicaciones
AS
BEGIN
    SELECT 
        id_ubicacion,
        pasillo,
        estanteria
    FROM ubicacion
END
GO

CREATE TABLE detalle_prestamos (
    id_detalle INT IDENTITY(1,1) PRIMARY KEY,
    id_prestamo INT NOT NULL,
    id_libro INT NOT NULL,
    FOREIGN KEY (id_prestamo) REFERENCES prestamos(id_prestamo),
    FOREIGN KEY (id_libro) REFERENCES libros(id_libro)
);




-----Procedimientos almacenados CRUD

--Login
CREATE PROCEDURE sp_login
@usuario VARCHAR(50),
@clave VARCHAR(255)
AS
BEGIN
    SELECT 
        u.id_usuario,
        u.Nombre_Usuario,
        u.usuario,
        u.id_rol,
        r.nombre_rol
    FROM Usuarios u
    INNER JOIN Roles r ON u.id_rol = r.id_rol
    WHERE u.usuario = @usuario 
    AND u.clave = @clave
    AND u.estado = 1
END
GO


CREATE PROCEDURE sp_listar_prestamos_detallado
AS
BEGIN
    SELECT 
        p.id_prestamo,
        p.fecha_prestamo,
        l.nombre_lector,
        u.Nombre_Usuario AS usuario_registro,
        p.fecha_entrega,
        p.fecha_devolucion,
        p.estado
    FROM prestamos p
    INNER JOIN lectores l ON p.id_lector = l.id_lector
    INNER JOIN usuarios u ON p.id_usuario = u.id_usuario
END
GO


CREATE PROCEDURE sp_insertar_rol
@nombre_rol VARCHAR(50)
AS
INSERT INTO Roles(nombre_rol) VALUES(@nombre_rol)
GO

CREATE PROCEDURE sp_listar_roles
AS
SELECT * FROM Roles
GO

CREATE PROCEDURE sp_actualizar_rol
@id_rol INT,
@nombre_rol VARCHAR(50)
AS
UPDATE Roles SET nombre_rol=@nombre_rol WHERE id_rol=@id_rol
GO

CREATE PROCEDURE sp_eliminar_rol
@id_rol INT
AS
DELETE FROM Roles WHERE id_rol=@id_rol
GO






ALTER PROCEDURE listar_ubicaciones
AS
BEGIN
    SELECT 
        id_ubicacion,
        pasillo,
        estanteria
    FROM ubicacion
END
GO




CREATE PROCEDURE sp_insertar_usuario
@Nombre_Usuario VARCHAR(100),
@email VARCHAR(150),
@telefono VARCHAR(15),
@usuario VARCHAR(50),
@clave VARCHAR(255),
@id_rol INT,
@estado BIT
AS
INSERT INTO Usuarios VALUES(@Nombre_Usuario,@email,@telefono,@usuario,@clave,@id_rol,@estado)
GO

CREATE PROCEDURE sp_listar_usuarios
AS
SELECT * FROM Usuarios
GO

CREATE PROCEDURE sp_actualizar_usuario
@id_usuario INT,
@Nombre_Usuario VARCHAR(100),
@email VARCHAR(150),
@telefono VARCHAR(15),
@usuario VARCHAR(50),
@clave VARCHAR(255),
@id_rol INT,
@estado BIT
AS
UPDATE Usuarios SET 
Nombre_Usuario=@Nombre_Usuario,
email=@email,
telefono=@telefono,
usuario=@usuario,
clave=@clave,
id_rol=@id_rol,
estado=@estado
WHERE id_usuario=@id_usuario
GO

CREATE PROCEDURE sp_eliminar_usuario
@id_usuario INT
AS
DELETE FROM Usuarios WHERE id_usuario=@id_usuario
GO





CREATE PROCEDURE sp_insertar_autor
@nombre_autor VARCHAR(100),
@pais VARCHAR(50),
@email VARCHAR(100),
@estado BIT
AS
INSERT INTO autores VALUES(@nombre_autor,@pais,@email,@estado)
GO

CREATE PROCEDURE sp_listar_autores
AS
SELECT * FROM autores
GO

CREATE PROCEDURE sp_actualizar_autor
@id_autor INT,
@nombre_autor VARCHAR(100),
@pais VARCHAR(50),
@email VARCHAR(100),
@estado BIT
AS
UPDATE autores SET
nombre_autor=@nombre_autor,
pais=@pais,
email=@email,
estado=@estado
WHERE id_autor=@id_autor
GO

CREATE PROCEDURE sp_eliminar_autor
@id_autor INT
AS
DELETE FROM autores WHERE id_autor=@id_autor
GO



CREATE PROCEDURE sp_insertar_ubicacion
@pasillo VARCHAR(20),
@estanteria VARCHAR(20)
AS
INSERT INTO ubicacion VALUES(@pasillo,@estanteria)
GO

CREATE PROCEDURE sp_listar_ubicacion
AS
SELECT * FROM ubicacion
GO

CREATE PROCEDURE sp_actualizar_ubicacion
@id_ubicacion INT,
@pasillo VARCHAR(20),
@estanteria VARCHAR(20)
AS
UPDATE ubicacion SET
pasillo=@pasillo,
estanteria=@estanteria
WHERE id_ubicacion=@id_ubicacion
GO

CREATE PROCEDURE sp_eliminar_ubicacion
@id_ubicacion INT
AS
DELETE FROM ubicacion WHERE id_ubicacion=@id_ubicacion
GO



CREATE PROCEDURE sp_insertar_lector
@nombre VARCHAR(100),
@direccion VARCHAR(200),
@telefono VARCHAR(20),
@email VARCHAR(100),
@estado BIT = 1
AS
INSERT INTO lectores 
VALUES(@nombre, @direccion, @telefono, @email, @estado)
GO


CREATE PROCEDURE sp_actualizar_lector
@id INT,
@nombre VARCHAR(100),
@direccion VARCHAR(200),
@telefono VARCHAR(20),
@email VARCHAR(100),
@estado BIT = 1
AS
UPDATE lectores SET
nombre_lector = @nombre,
direccion_lector = @direccion,
telefono_lector = @telefono,
email_lector = @email,
estado = @estado
WHERE id_lector = @id
GO

CREATE PROCEDURE sp_eliminar_lector
@id INT
AS
BEGIN
    UPDATE lectores 
    SET estado = 0 
    WHERE id_lector = @id
END
GO

select * from Usuarios


CREATE PROCEDURE sp_listar_lectores
AS
BEGIN
    SELECT 
        id_lector AS IdLector, 
        nombre_lector AS Nombre, 
        direccion_lector AS Direccion, 
        telefono_lector AS Telefono, 
        email_lector AS Email 
    FROM lectores 
    WHERE estado = 1
END
GO





CREATE PROCEDURE sp_insertar_detalle
@id_prestamo INT,
@id_libro INT
AS
INSERT INTO detalle_prestamos VALUES(@id_prestamo,@id_libro)
GO

CREATE PROCEDURE sp_listar_detalle
AS
SELECT * FROM detalle_prestamos
GO

CREATE PROCEDURE sp_eliminar_detalle
@id INT
AS
DELETE FROM detalle_prestamos WHERE id_detalle=@id
GO




CREATE PROCEDURE sp_insertar_genero
@nombre_genero VARCHAR(100)
AS
INSERT INTO generos(nombre_genero)
VALUES(@nombre_genero)
GO

CREATE PROCEDURE sp_listar_generos
AS
SELECT * FROM generos
GO

CREATE PROCEDURE sp_actualizar_genero
@id_genero INT,
@nombre_genero VARCHAR(100)
AS
UPDATE generos
SET nombre_genero=@nombre_genero
WHERE id_genero=@id_genero
GO

CREATE PROCEDURE sp_eliminar_genero
@id_genero INT
AS
DELETE FROM generos
WHERE id_genero=@id_genero
GO


CREATE PROCEDURE sp_insertar_lector
@nombre_lector VARCHAR(100),
@direccion_lector VARCHAR(200),
@telefono_lector VARCHAR(20),
@email_lector VARCHAR(100),
@estado BIT
AS
BEGIN
    INSERT INTO lectores
    (nombre_lector, direccion_lector, telefono_lector, email_lector, estado)
    VALUES
    (@nombre_lector, @direccion_lector, @telefono_lector, @email_lector, @estado)
END
GO


-- 1.PRÉSTAMO 

CREATE PROCEDURE sp_insertar_prestamo
    @fecha            DATE,
    @id_lector        INT,
    @fecha_entrega    DATE,
    @fecha_devolucion DATE,
    @id_usuario       INT,
    @estado           VARCHAR(50)
AS
BEGIN
    INSERT INTO prestamos (fecha_prestamo, id_lector, fecha_entrega, fecha_devolucion, id_usuario, estado)
    VALUES (@fecha, @id_lector, @fecha_entrega, @fecha_devolucion, @id_usuario, @estado)

    SELECT SCOPE_IDENTITY()  -- 🔥 necesario para insertar el detalle
END
GO

CREATE PROCEDURE sp_InsertarDetallePrestamo
    @id_prestamo INT,
    @id_libro    INT
AS
BEGIN
    INSERT INTO detalle_prestamos (id_prestamo, id_libro)
    VALUES (@id_prestamo, @id_libro)
END
GO

CREATE PROCEDURE sp_MostrarPrestamos
AS
BEGIN
    SELECT 
        p.id_prestamo,
        p.fecha_prestamo,
        l.nombre_lector,
        u.Nombre_Usuario AS usuario,
        p.fecha_entrega,
        p.fecha_devolucion,
        p.estado
    FROM prestamos p
    INNER JOIN lectores  l ON p.id_lector  = l.id_lector
    INNER JOIN usuarios  u ON p.id_usuario = u.id_usuario
END
GO

CREATE PROCEDURE sp_MostrarDetallePrestamo
    @id_prestamo INT
AS
BEGIN
    SELECT 
        dp.id_detalle,
        dp.id_prestamo,
        l.titulo_libro AS libro
    FROM detalle_prestamos dp
    INNER JOIN libros l ON dp.id_libro = l.id_libro
    WHERE dp.id_prestamo = @id_prestamo
END
GO

exec sp_MostrarPrestamos

CREATE PROCEDURE sp_RegistrarDevolucion
    @id_prestamo INT
AS
BEGIN
    UPDATE prestamos
    SET estado           = 'Devuelto',
        fecha_devolucion = GETDATE()
    WHERE id_prestamo = @id_prestamo
END
GO

CREATE PROCEDURE sp_FacturaPrestamo
    @id_prestamo INT
AS
BEGIN
    SELECT 
        p.id_prestamo,
        p.fecha_prestamo,
        p.fecha_entrega,
        p.fecha_devolucion,
        p.estado,
        l.nombre_lector,
        u.Nombre_Usuario  AS usuario,
        li.titulo_libro   AS libro
    FROM prestamos p
    INNER JOIN lectores          l  ON p.id_lector  = l.id_lector
    INNER JOIN usuarios          u  ON p.id_usuario = u.id_usuario
    INNER JOIN detalle_prestamos dp ON p.id_prestamo = dp.id_prestamo
    INNER JOIN libros            li ON dp.id_libro   = li.id_libro
    WHERE p.id_prestamo = @id_prestamo
END
GO

exec sp_FacturaPrestamo 4
select * from lectores

exec sp_listar_lectores

IF OBJECT_ID('sp_listarlibros',    'P') IS NOT NULL DROP PROCEDURE sp_listarlibros
IF OBJECT_ID('sp_listar_libros',   'P') IS NOT NULL DROP PROCEDURE sp_listar_libros
IF OBJECT_ID('sp_insertar_libro',  'P') IS NOT NULL DROP PROCEDURE sp_insertar_libro
IF OBJECT_ID('sp_actualizar_libro','P') IS NOT NULL DROP PROCEDURE sp_actualizar_libro
IF OBJECT_ID('sp_eliminar_libro',  'P') IS NOT NULL DROP PROCEDURE sp_eliminar_libro
GO

CREATE PROCEDURE sp_listarlibros
AS
BEGIN
    SELECT
        l.id_libro,
        l.titulo_libro,
        g.nombre_genero,
        a.nombre_autor,
        l.isbn,
        l.cant_paginas,
        u.pasillo + ' - ' + u.estanteria AS ubicacion,
        l.stock,
        us.Nombre_Usuario AS usuario_registro,
        l.fecha_creacion,
        l.estado
    FROM libros l
    INNER JOIN generos   g  ON l.id_genero   = g.id_genero
    INNER JOIN autores   a  ON l.id_autor     = a.id_autor
    INNER JOIN ubicacion u  ON l.id_ubicacion = u.id_ubicacion
    INNER JOIN usuarios  us ON l.id_usuario   = us.id_usuario
END
GO

CREATE PROCEDURE sp_insertar_libro
    @titulo_libro  VARCHAR(200),
    @id_genero     INT,
    @id_autor      INT,
    @isbn          VARCHAR(20),
    @cant_paginas  INT,
    @id_ubicacion  INT,
    @stock         INT,
    @id_usuario    INT,
    @estado        BIT
AS
BEGIN
    INSERT INTO libros (titulo_libro, id_genero, id_autor, isbn, cant_paginas, id_ubicacion, stock, id_usuario, estado)
    VALUES (@titulo_libro, @id_genero, @id_autor, @isbn, @cant_paginas, @id_ubicacion, @stock, @id_usuario, @estado)
END
GO

CREATE PROCEDURE sp_actualizar_libro
    @id_libro      INT,
    @titulo_libro  VARCHAR(200),
    @id_genero     INT,
    @id_autor      INT,
    @isbn          VARCHAR(20),
    @cant_paginas  INT,
    @id_ubicacion  INT,
    @stock         INT,
    @estado        BIT
AS
BEGIN
    UPDATE libros SET
        titulo_libro  = @titulo_libro,
        id_genero     = @id_genero,
        id_autor      = @id_autor,
        isbn          = @isbn,
        cant_paginas  = @cant_paginas,
        id_ubicacion  = @id_ubicacion,
        stock         = @stock,
        estado        = @estado
    WHERE id_libro = @id_libro
END
GO

CREATE PROCEDURE sp_eliminar_libro
    @id_libro INT
AS
BEGIN
    DELETE FROM libros WHERE id_libro = @id_libro
END
GO