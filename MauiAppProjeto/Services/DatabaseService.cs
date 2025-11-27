using SQLite;
using MauiAppProjeto.Models;

namespace MauiAppProjeto.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection _database;

        public DatabaseService(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Usuario>().Wait();
            _database.CreateTableAsync<HistoricoClima>().Wait();
        }

        public Task<Usuario> GetUsuarioLoginAsync(string email, string senha)
        {
            return _database.Table<Usuario>()
                            .Where(u => u.Email == email && u.Senha == senha)
                            .FirstOrDefaultAsync();
        }

        public Task<int> SaveUsuarioAsync(Usuario usuario)
        {
            return _database.InsertAsync(usuario);
        }

        public Task<Usuario> GetUsuarioPorEmailAsync(string email)
        {
            return _database.Table<Usuario>().Where(u => u.Email == email).FirstOrDefaultAsync();
        }

        public Task<int> AddHistoricoAsync(HistoricoClima historico)
        {
            return _database.InsertAsync(historico);
        }

        public Task<List<HistoricoClima>> GetConsultasPorUsuarioAsync(int usuarioId)
        {
            return _database.Table<HistoricoClima>()
                            .Where(h => h.UsuarioId == usuarioId)
                            .OrderByDescending(h => h.DataConsulta)
                            .ToListAsync();
        }

        public Task<List<HistoricoClima>> FiltrarHistoricoAsync(int usuarioId, DateTime inicio, DateTime fim)
        {

            return _database.Table<HistoricoClima>()
                            .Where(h => h.UsuarioId == usuarioId)
                            .ToListAsync()
                            .ContinueWith(t => t.Result.Where(h => h.DataConsulta.Date >= inicio.Date && h.DataConsulta.Date <= fim.Date).ToList());
        }
    }
}