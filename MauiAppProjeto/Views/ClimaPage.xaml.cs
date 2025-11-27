using MauiAppProjeto.Models;
using MauiAppProjeto.Services;

namespace MauiAppProjeto.Views;

public partial class ClimaPage : ContentPage
{
    WeatherService _service = new WeatherService();

    public ClimaPage()
    {
        InitializeComponent();
    }

    private async void OnConsultarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(entCidade.Text)) return;

        var dados = await _service.GetClimaAsync(entCidade.Text);

        if (dados != null)
        {
            lblResultado.Text = $"Clima: {dados.Value.Descricao}\nTemp: {dados.Value.Temperatura}°C";

            var historico = new HistoricoClima
            {
                UsuarioId = App.UsuarioLogado.Id,
                Cidade = entCidade.Text,
                DescricaoClima = dados.Value.Descricao,
                Temperatura = dados.Value.Temperatura,
                DataConsulta = DateTime.Now
            };
            await App.Db.AddHistoricoAsync(historico);
        }
        else
        {
            lblResultado.Text = "Cidade não encontrada ou erro na API.";
        }
    }

    private async void OnHistoricoClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new HistoricoPage());
    }
}