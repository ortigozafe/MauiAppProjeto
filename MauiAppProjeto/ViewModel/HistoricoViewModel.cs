using MauiAppProjeto.Models;
using MauiAppProjeto.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;

namespace MauiAppProjeto.ViewModels
{
    public class HistoricoViewModel : BaseViewModel
    {
        private ObservableCollection<HistoricoClima> listaCompleta;
        private ObservableCollection<HistoricoClima> listaFiltrada;
        private DateTime dataInicio = DateTime.Now.AddDays(-7);
        private DateTime dataFim = DateTime.Now;

        public ObservableCollection<HistoricoClima> ListaFiltrada
        {
            get => listaFiltrada;
            set { listaFiltrada = value; OnPropertyChanged(); }
        }

        public DateTime DataInicio
        {
            get => dataInicio;
            set { dataInicio = value; OnPropertyChanged(); FiltrarLista(); }
        }

        public DateTime DataFim
        {
            get => dataFim;
            set { dataFim = value; OnPropertyChanged(); FiltrarLista(); }
        }

        public HistoricoViewModel()
        {
            CarregarDados();
        }

        private async void CarregarDados()
        {
            var db = new DatabaseService();
            var userId = Preferences.Get("UsuarioId", 0);
            var dados = await db.GetConsultasPorUsuarioAsync(userId);

            listaCompleta = new ObservableCollection<HistoricoClima>(dados);
            FiltrarLista();
        }

        private void FiltrarLista()
        {
            if (listaCompleta == null) return;

            var filtrados = listaCompleta.Where(c =>
                c.DataConsulta.Date >= DataInicio.Date &&
                c.DataConsulta.Date <= DataFim.Date
            ).ToList();

            ListaFiltrada = new ObservableCollection<HistoricoClima>(filtrados);
        }
    }
}
