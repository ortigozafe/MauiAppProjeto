using Microsoft.Maui.Controls;
using MauiAppProjeto.Services; 
using MauiAppProjeto.Views;    
using MauiAppProjeto.Models;  
using System.IO;

namespace MauiAppProjeto
{
    public partial class App : Application
    {
        public static DatabaseService Db { get; private set; }

        public static Usuario UsuarioLogado { get; set; }

        public App()
        {
            InitializeComponent();

            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "meubanco.db3");

            Db = new DatabaseService(dbPath);

            MainPage = new NavigationPage(new LoginPage());
        }
    }
}