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
    }
}
