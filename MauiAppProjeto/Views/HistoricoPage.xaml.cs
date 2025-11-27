namespace MauiAppProjeto.Views;

public partial class HistoricoPage : ContentPage
{
    public HistoricoPage()
    {
        InitializeComponent();
        CarregarDados();
    }

    private async void CarregarDados()
    {
        var lista = await App.Db.GetHistoricoPorUsuarioAsync(App.UsuarioLogado.Id);
        lstHistorico.ItemsSource = lista;
    }

    private async void OnFiltrarClicked(object sender, EventArgs e)
    {
        var inicio = dpInicio.Date;
        var fim = dpFim.Date.AddDays(1).AddTicks(-1); 

        var listaFiltrada = await App.Db.FiltrarHistoricoAsync(App.UsuarioLogado.Id, inicio, fim);
        lstHistorico.ItemsSource = listaFiltrada;
    }
}