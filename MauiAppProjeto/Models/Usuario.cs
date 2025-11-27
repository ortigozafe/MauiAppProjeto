using SQLite;
using System.ComponentModel.DataAnnotations;

namespace MauiAppProjeto.Models
{
    public class Usuario
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public string Nome { get; set; }
        public DateTime DataNascimento { get; set; }

        [Unique]
        public string Email { get; set; }
        public string Senha { get; set; }

        public bool Validar()
        {
            if (string.IsNullOrWhiteSpace(Nome)) return false;
            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains("@")) return false;
            if (string.IsNullOrWhiteSpace(Senha) || Senha.Length < 4) return false;
            if (DataNascimento > DateTime.Now) return false;
            return true;
        }
    }
}