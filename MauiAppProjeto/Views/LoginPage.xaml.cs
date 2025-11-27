namespace MauiAppProjeto.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        var u = await App.Db.GetUsuarioLoginAsync(entEmail.Text, entSenha.Text);
        if (u != null)
        {
            App.UsuarioLogado = u;
            await Navigation.PushAsync(new ClimaPage());
        }
        else
        {
            await DisplayAlert("Erro", "Email ou senha incorretos.", "OK");
        }
    }

    private async void OnCadastroClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CadastroPage());
    }
}