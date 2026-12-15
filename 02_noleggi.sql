USE Biblioteca;

CREATE TABLE dbo.Noleggi (
    IdNoleggio      INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    IdUtente        INT               NOT NULL,
    IdLibro         INT               NOT NULL,
    DataNoleggio    DATE              NOT NULL,
    FOREIGN KEY (IdUtente) REFERENCES Utenti(IdUtente),
    FOREIGN KEY (IdLibro) REFERENCES Libri(IdLibro)
);

SELECT * FROM Noleggi;