using MauiAppProjeto.Services;
using MauiAppProjeto.Views;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage; 

namespace MauiAppProjeto.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string email;
        private string senha;
        private DatabaseService dbService;

        public string Email { get => email; set { email = value; OnPropertyChanged(); } }
        public string Senha { get => senha; set { senha = value; OnPropertyChanged(); } }

        public ICommand LoginCommand { get; }
        public ICommand IrParaCadastroCommand { get; }

        public LoginViewModel()
        {
            dbService = new DatabaseService();
            LoginCommand = new Command(RealizarLogin);
            IrParaCadastroCommand = new Command(async () => await App.Current.MainPage.Navigation.PushAsync(new CadastroPage()));
        }

        private async void RealizarLogin()
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Senha))
            {
                await App.Current.MainPage.DisplayAlert("Aviso", "Preencha todos os campos", "OK");
                return;
            }

            var usuario = await dbService.GetUsuarioLoginAsync(Email, Senha);
            if (usuario != null)
            {
                // Guardar sessão
                Preferences.Set("UsuarioId", usuario.Id);
                Preferences.Set("UsuarioNome", usuario.Nome);

                App.Current.MainPage = new NavigationPage(new PrevisaoPage());
            }
            else
            {
                await App.Current.MainPage.DisplayAlert("Erro", "Email ou senha inválidos", "OK");
            }
        }
    }
}
