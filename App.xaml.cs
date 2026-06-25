using Microsoft.Extensions.DependencyInjection;
using MauiApp2.Views;

namespace MauiApp2
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // 1. Verificamos si ya inició sesión anteriormente
            bool isUserLoggedIn = Preferences.Default.Get("IsLoggedIn", false);

            if (isUserLoggedIn)
            {
                // Si está logeado, cargamos el AppShell (que contiene tu MainPage limpio)
                MainPage = new AppShell();
            }
            else
            {
                // Si NO está logeado, arrancamos directamente en la pantalla de Login
                MainPage = new LoginPage();
            }
        }
    }
}