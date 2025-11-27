using SQLite;

namespace MauiAppProjeto.Models
{
    public class HistoricoClima
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int UsuarioId { get; set; } 
        public string Cidade { get; set; }
        public string DescricaoClima { get; set; }
        public double Temperatura { get; set; }
        public DateTime DataConsulta { get; set; }
    }
}