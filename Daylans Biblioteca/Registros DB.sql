USE Biblioteca
go

---Registros

INSERT INTO autores (nombre_autor, pais, email, estado) VALUES
('Gabriel García Márquez','Colombia','gabo@email.com',1),
('J.K. Rowling','Reino Unido','jk@email.com',1),
('George Orwell','Reino Unido','orwell@email.com',1),
('J.R.R. Tolkien','Reino Unido','tolkien@email.com',1),
('Paulo Coelho','Brasil','paulo@email.com',1),
('Stephen King','Estados Unidos','king@email.com',1),
('Dan Brown','Estados Unidos','brown@email.com',1),
('Isabel Allende','Chile','allende@email.com',1),
('Mario Vargas Llosa','Perú','vargas@email.com',1),
('Julio Cortázar','Argentina','cortazar@email.com',1),
('Miguel de Cervantes','España','cervantes@email.com',1),
('Fiódor Dostoyevski','Rusia','dosto@email.com',1),
('León Tolstói','Rusia','tolstoi@email.com',1),
('Jane Austen','Reino Unido','austen@email.com',1),
('Mark Twain','Estados Unidos','twain@email.com',1),
('Ernest Hemingway','Estados Unidos','hemingway@email.com',1),
('Oscar Wilde','Irlanda','wilde@email.com',1),
('Franz Kafka','República Checa','kafka@email.com',1),
('Albert Camus','Francia','camus@email.com',1),
('Victor Hugo','Francia','hugo@email.com',1),
('Herman Melville','Estados Unidos','melville@email.com',1),
('Bram Stoker','Irlanda','stoker@email.com',1),
('Mary Shelley','Reino Unido','shelley@email.com',1),
('H.G. Wells','Reino Unido','wells@email.com',1),
('Arthur Conan Doyle','Reino Unido','doyle@email.com',1),
('Agatha Christie','Reino Unido','christie@email.com',1),
('Danielle Steel','Estados Unidos','steel@email.com',1),
('Nicholas Sparks','Estados Unidos','sparks@email.com',1),
('Rick Riordan','Estados Unidos','riordan@email.com',1),
('Suzanne Collins','Estados Unidos','collins@email.com',1);



INSERT INTO generos (nombre_genero) VALUES
('Realismo mágico'),                -- 1
('Fantasía'),                       -- 2
('Distopía'),                       -- 3
('Fantasía épica'),                 -- 4
('Ficción espiritual'),             -- 5
('Terror'),                         -- 6
('Suspenso'),                       -- 7
('Drama familiar'),                 -- 8
('Narrativa urbana'),               -- 9
('Experimental'),                   -- 10
('Clásico'),                        -- 11
('Filosófico'),                     -- 12
('Histórico'),                      -- 13
('Romance clásico'),                -- 14
('Aventura'),                       -- 15
('Novela corta'),                   -- 16
('Gótico'),                         -- 17
('Existencialismo'),                -- 18
('Filosofía'),                      -- 19
('Drama histórico'),                -- 20
('Aventura marítima'),              -- 21
('Terror gótico'),                  -- 22
('Ciencia ficción'),                -- 23
('Ciencia ficción clásica'),        -- 24
('Detectivesco'),                   -- 25
('Misterio'),                       -- 26
('Romance'),                        -- 27
('Romance contemporáneo'),          -- 28
('Fantasía juvenil'),               -- 29
('Distopía juvenil');               -- 30
select * from generos

INSERT INTO ubicacion (pasillo, estanteria) VALUES
('A1','E1'),
('A2','E2'),
('B1','E1'),
('B2','E2'),
('C1','E1');
SELECT * FROM ubicacion;

INSERT INTO libros (titulo_libro,id_genero,id_autor,isbn,cant_paginas,id_ubicacion,stock,id_usuario,estado)
VALUES
('Cien años de soledad',1,1,'9780307474728',471,1,10,1,1),
('Harry Potter y la piedra filosofal',2,2,'9788478884452',320,1,15,1,1),
('1984',3,3,'9780451524935',328,1,12,1,1),
('El Señor de los Anillos',4,4,'9780618640157',1178,1,8,1,1),
('El Alquimista',5,5,'9780061122415',208,1,20,1,1),
('It',6,6,'9780450411434',1138,1,5,1,1),
('El Código Da Vinci',7,7,'9780307474278',689,1,9,1,1),
('La casa de los espíritus',8,8,'9780553383805',433,1,7,1,1),
('La ciudad y los perros',9,9,'9788437604947',448,1,6,1,1),
('Rayuela',10,10,'9788437604572',600,1,4,1,1),
('Don Quijote de la Mancha',11,11,'9788491050292',863,1,3,1,1),
('Crimen y castigo',12,12,'9780140449136',671,1,6,1,1),
('Guerra y paz',13,13,'9780199232765',1225,1,2,1,1),
('Orgullo y prejuicio',14,14,'9780141439518',432,1,10,1,1),
('Las aventuras de Tom Sawyer',15,15,'9780486400778',274,1,8,1,1),
('El viejo y el mar',16,16,'9780684801223',127,1,9,1,1),
('El retrato de Dorian Gray',17,17,'9780141439570',254,1,7,1,1),
('La metamorfosis',18,18,'9788491050285',201,1,11,1,1),
('El extranjero',19,19,'9780679720201',123,1,10,1,1),
('Los miserables',20,20,'9780451419439',1463,1,2,1,1),
('Moby Dick',21,21,'9781503280786',635,1,3,1,1),
('Drácula',22,22,'9780486411095',418,1,5,1,1),
('Frankenstein',23,23,'9780486282114',280,1,6,1,1),
('La guerra de los mundos',24,24,'9780486295060',192,1,7,1,1),
('Sherlock Holmes',25,25,'9780451528018',307,1,9,1,1),
('Asesinato en el Orient Express',26,26,'9780062693662',256,1,8,1,1),
('El anillo',27,27,'9780440245149',400,1,4,1,1),
('Diario de una pasión',28,28,'9780446605237',214,1,12,1,1),
('Percy Jackson y el ladrón del rayo',29,29,'9788498386260',377,1,13,1,1),
('Los juegos del hambre',30,30,'9780439023528',374,1,14,1,1);


ALTER TABLE generos
ADD descripcion VARCHAR(255),
    estado BIT NOT NULL DEFAULT 1;

    INSERT INTO generos (nombre_genero, descripcion, estado) VALUES
('Realismo mágico','Narrativa con elementos mágicos en lo cotidiano',1),
('Fantasía','Mundos imaginarios y magia',1),
('Distopía','Sociedades futuristas opresivas',1),
('Fantasía épica','Historias extensas con héroes y batallas',1),
('Ficción espiritual','Búsqueda personal y espiritual',1),
('Terror','Historias que provocan miedo',1),
('Suspenso','Narrativa con tensión constante',1),
('Drama familiar','Relaciones y conflictos familiares',1),
('Narrativa urbana','Historias en entornos urbanos',1),
('Experimental','Narrativa no convencional',1),
('Clásico','Obras literarias tradicionales',1),
('Filosófico','Explora ideas profundas y existenciales',1),
('Histórico','Ambientado en épocas pasadas',1),
('Romance clásico','Historias románticas tradicionales',1),
('Aventura','Viajes y experiencias emocionantes',1),
('Novela corta','Relato breve',1),
('Gótico','Ambiente oscuro y misterioso',1),
('Existencialismo','Reflexión sobre la existencia',1),
('Filosofía','Pensamiento y reflexión',1),
('Drama histórico','Eventos históricos con drama',1),
('Aventura marítima','Historias en el mar',1),
('Terror gótico','Terror con estética clásica',1),
('Ciencia ficción','Tecnología y futuro',1),
('Ciencia ficción clásica','Sci-fi tradicional',1),
('Detectivesco','Investigación de crímenes',1),
('Misterio','Enigmas por resolver',1),
('Romance','Relaciones amorosas',1),
('Romance contemporáneo','Amor en tiempos actuales',1),
('Fantasía juvenil','Fantasía para jóvenes',1),
('Distopía juvenil','Distopía orientada a jóvenes',1);


select * from autores

INSERT INTO autores (nombre_autor, pais, email, estado) VALUES
('Gabriel García Márquez', 'Colombia', 'gmarquez@example.com', 1),
('J.K. Rowling', 'Reino Unido', 'jkrowling@example.com', 1),
('George Orwell', 'Reino Unido', 'gorwell@example.com', 1),
('J.R.R. Tolkien', 'Reino Unido', 'jrrtolkien@example.com', 1),
('Paulo Coelho', 'Brasil', 'pcoelho@example.com', 1),
('Stephen King', 'EEUU', 'sking@example.com', 1),
('Dan Brown', 'EEUU', 'dbrown@example.com', 1),
('Isabel Allende', 'Chile', 'iallende@example.com', 1),
('Mario Vargas Llosa', 'Perú', 'mvllosa@example.com', 1),
('Julio Cortázar', 'Argentina', 'jcortazar@example.com', 1),
('Miguel de Cervantes', 'España', 'mcervantes@example.com', 1),
('Fiódor Dostoyevski', 'Rusia', 'fdostoyevski@example.com', 1),
('León Tolstói', 'Rusia', 'ltolstoi@example.com', 1),
('Jane Austen', 'Reino Unido', 'jausten@example.com', 1),
('Mark Twain', 'EEUU', 'mtwain@example.com', 1),
('Ernest Hemingway', 'EEUU', 'ehemingway@example.com', 1),
('Oscar Wilde', 'Irlanda', 'owilde@example.com', 1),
('Franz Kafka', 'Austria', 'fkafka@example.com', 1),
('Albert Camus', 'Francia', 'acamus@example.com', 1),
('Victor Hugo', 'Francia', 'vhugo@example.com', 1),
('Herman Melville', 'EEUU', 'hmelville@example.com', 1),
('Bram Stoker', 'Irlanda', 'bstoker@example.com', 1),
('Mary Shelley', 'Reino Unido', 'mshelley@example.com', 1),
('H.G. Wells', 'Reino Unido', 'hgwell@example.com', 1),
('Arthur Conan Doyle', 'Reino Unido', 'adoyle@example.com', 1),
('Agatha Christie', 'Reino Unido', 'achristie@example.com', 1),
('Nicholas Sparks', 'EEUU', 'nsparks@example.com', 1),
('Rick Riordan', 'EEUU', 'rriordan@example.com', 1),
('Suzanne Collins', 'EEUU', 'scollins@example.com', 1),
('Charles Dickens', 'Reino Unido', 'cdickens@example.com', 1);

SELECT * FROM usuarios WHERE id_usuario = 1  