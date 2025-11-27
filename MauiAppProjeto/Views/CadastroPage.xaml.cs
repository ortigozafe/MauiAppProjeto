using MauiAppProjeto.Models;

namespace MauiAppProjeto.Views;

public partial class CadastroPage : ContentPage
{
    public CadastroPage()
    {
        InitializeComponent();
    }

    private async void OnSalvarClicked(object sender, EventArgs e)
    {
        var usuario = new Usuario
        {
            Nome = entNome.Text,
            DataNascimento = dpNascimento.Date,
            Email = entEmail.Text,
            Senha = entSenha.Text
        };

        if (usuario.Validar())
        {
            var existe = await App.Db.GetUsuarioPorEmailAsync(usuario.Email);
            if (existe != null)
            {
                await DisplayAlert("Erro", "Email já cadastrado.", "OK");
                return;
            }

            await App.Db.SaveUsuarioAsync(usuario);
            await DisplayAlert("Sucesso", "Cadastro realizado!", "OK");
            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlert("Erro", "Preencha todos os campos corretamente.", "OK");
        }
    }
}