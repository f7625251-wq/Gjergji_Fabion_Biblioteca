using Dapper;

namespace Biblioteca
{
    public class Services
    {
        private readonly DbServices _db;
        public Services(DbServices db)
        {
            _db = db;
        }

        public async Task<List<Utenti>> GetUtenti()
        {
            var conn = await _db.GetConnection();
            var results = await conn.QueryAsync<Utenti>("SELECT * FROM Utenti");
            return results.ToList();
        }

        public async Task<Utenti?> GetUtente(string Nome, string Cognome)
        {
            var conn = await _db.GetConnection();
            var result = await conn.QueryFirstOrDefaultAsync<Utenti>(
                "SELECT * FROM Utenti WHERE Nome = @Nome AND Cognome = @Cognome",
                new { Nome, Cognome });
            return result;
        }

        public async Task<Libri?> GetLibro(string Titolo, string Autore)
        {
            var conn = await _db.GetConnection();
            var result = await conn.QueryFirstOrDefaultAsync<Libri>(
                "SELECT * FROM Libri WHERE Titolo = @Titolo AND Autore = @Autore",
                new { Titolo, Autore });
            return result;
        }

        public async Task<Noleggi> CreateNoleggio(int IdUtente, int IdLibro)
        {
            var conn = await _db.GetConnection();

            var result = await conn.QuerySingleAsync<Noleggi>(
                @"INSERT INTO Noleggi (IdUtente, IdLibro, DataNoleggio)
                OUTPUT INSERTED.IdNoleggio, INSERTED.IdUtente,
                INSERTED.IdLibro, INSERTED.DataNoleggio
                VALUES (@IdUtente, @IdLibro, GETDATE());

                UPDATE Libri
                SET CopieTotali = CopieTotali - 1
                WHERE IdLibro = @IdLibro;",
                new { IdUtente, IdLibro });

            return result;
        }

        public async Task<Noleggi> GetNoleggi(int IdNoleggio)
        {
            var conn = await _db.GetConnection();
            var result = await conn.QueryFirstOrDefaultAsync<Noleggi>(
                "SELECT * FROM Noleggi WHERE IdNoleggio = @IdNoleggio",
                new { IdNoleggio });
            return result;
        }

        public class NoleggioDettaglio
        {
            public string Nome { get; set; } = string.Empty;
            public string Cognome { get; set; } = string.Empty;
            public string Titolo { get; set; } = string.Empty;
            public DateTime DataNoleggio { get; set; }
        }

        public async Task<List<NoleggioDettaglio>> GetAllNoleggi()
        {
            var conn = await _db.GetConnection();

            var results = await conn.QueryAsync<NoleggioDettaglio>(
                """
                SELECT
                    u.Nome,
                    u.Cognome,
                    l.Titolo,
                    n.DataNoleggio
                FROM Noleggi n
                INNER JOIN Utenti u ON u.IdUtente = n.IdUtente
                INNER JOIN Libri l ON l.IdLibro = n.IdLibro
                ORDER BY n.DataNoleggio DESC;
                """);

            return results.ToList();
        }

        public async Task<Noleggi> RestituisciNoleggio(int idNoleggio)
        {
            var conn = await _db.GetConnection();

            var noleggio = await conn.QuerySingleAsync<Noleggi>(
                """
                DELETE FROM Noleggi
                OUTPUT
                    DELETED.IdNoleggio,
                    DELETED.IdUtente,
                    DELETED.IdLibro,
                    DELETED.DataNoleggio
                WHERE IdNoleggio = @IdNoleggio;
                """,
                new { IdNoleggio = idNoleggio });

            await conn.ExecuteAsync(
                """
                UPDATE Libri
                SET CopieTotali = CopieTotali + 1
                WHERE IdLibro = @IdLibro;
                """,
                new { noleggio.IdLibro });

            return noleggio;
        }

        public async Task<List<Libri>> GetLibri()
        {
            var conn = await _db.GetConnection();
            var results = await conn.QueryAsync<Libri>("SELECT * FROM Libri");
            return results.ToList();
        }
    }
}
