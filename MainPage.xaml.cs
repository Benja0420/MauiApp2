using MauiApp2.Views;

namespace MauiApp2;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnLogoutClicked(object sender, EventArgs e)
    {
        // 1. Borramos el estado de la sesión guardado en el dispositivo
        Preferences.Default.Remove("IsLoggedIn");

        // 2. Destruimos el Home de la memoria y redirigimos estrictamente al Login
        Application.Current.MainPage = new LoginPage();
    }
}
