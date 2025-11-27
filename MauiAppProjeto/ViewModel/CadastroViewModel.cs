using MauiAppProjeto.Models;
using MauiAppProjeto.Services;
using System;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace MauiAppProjeto.ViewModels
{
    public class CadastroViewModel : BaseViewModel
    {
        private string nome;
        private string email;
        private string senha;
        private DateTime dataNascimento = DateTime.Now;

        public string Nome { get => nome; set { nome = value; OnPropertyChanged(); } }
        public string Email { get => email; set { email = value; OnPropertyChanged(); } }
        public string Senha { get => senha; set { senha = value; OnPropertyChanged(); } }
        public DateTime DataNascimento { get => dataNascimento; set { dataNascimento = value; OnPropertyChanged(); } }

        public ICommand CadastrarCommand { get; }

        public CadastroViewModel()
        {
            CadastrarCommand = new Command(SalvarCadastro);
        }

        private async void SalvarCadastro()
        {
            var novoUsuario = new Usuario
            {
                Nome = Nome,
                Email = Email,
                Senha = Senha,
                DataNascimento = DataNascimento
            };

            if (!novoUsuario.Validar())
            {
                await App.Current.MainPage.DisplayAlert("Erro", "Dados inválidos. Verifique: Nome > 3 chars, Senha > 6 chars, Email válido.", "OK");
                return;
            }

            var db = new DatabaseService();
            var existe = await db.GetUsuarioPorEmailAsync(Email);
            if (existe != null)
            {
                await App.Current.MainPage.DisplayAlert("Erro", "Email já cadastrado.", "OK");
                return;
            }

            await db.SalvarUsuarioAsync(novoUsuario);
            await App.Current.MainPage.DisplayAlert("Sucesso", "Usuário cadastrado!", "OK");
            await App.Current.MainPage.Navigation.PopAsync();
        }

    }
}
