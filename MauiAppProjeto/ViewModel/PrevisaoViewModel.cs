using MauiAppProjeto.Models;
using MauiAppProjeto.Services;
using MauiAppProjeto.Views;
using System;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace MauiAppProjeto.ViewModels
{
    public class PrevisaoViewModel : BaseViewModel
    {
        private string cidade;
        private string resultadoTexto;
        private bool isBusy;

        public string Cidade { get => cidade; set { cidade = value; OnPropertyChanged(); } }
        public string ResultadoTexto { get => resultadoTexto; set { resultadoTexto = value; OnPropertyChanged(); } }
        public bool IsBusy { get => isBusy; set { isBusy = value; OnPropertyChanged(); } }

        public ICommand BuscarPrevisaoCommand { get; }
        public ICommand VerHistoricoCommand { get; }
        public ICommand LogoutCommand { get; }

        public PrevisaoViewModel()
        {
            BuscarPrevisaoCommand = new Command(BuscarPrevisao);
            VerHistoricoCommand = new Command(async () => await App.Current.MainPage.Navigation.PushAsync(new HistoricoPage()));
            LogoutCommand = new Command(FazerLogout);
        }

        private async void BuscarPrevisao()
        {
            if (string.IsNullOrWhiteSpace(Cidade)) return;

            IsBusy = true;
            var service = new WeatherService();
            var dados = await service.GetPrevisaoAsync(Cidade);

            if (dados != null)
            {
                var (descricao, temp) = dados.Value;
                ResultadoTexto = $"Em {Cidade}: {descricao}, {temp}°C";

                var db = new DatabaseService();
                var userId = Preferences.Get("UsuarioId", 0);

                if (userId != 0)
                {
                    var consulta = new HistoricoClima
                    {
                        UsuarioId = userId,
                        Cidade = Cidade,
                        DescricaoTempo = descricao,
                        Temperatura = temp,
                        DataConsulta = DateTime.Now
                    };
                    await db.SalvarConsultaAsync(consulta);
                }
            }
            else
            {
                ResultadoTexto = "Não foi possível obter a previsão. Verifique o nome da cidade ou a chave API.";
            }
            IsBusy = false;
        }

        private void FazerLogout()
        {
            Preferences.Clear();
            App.Current.MainPage = new NavigationPage(new LoginPage());
        }
    }
}
