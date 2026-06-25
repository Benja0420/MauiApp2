using MauiApp2;

namespace MauiApp2.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            // 1. Obtener los valores de los controles Entry de tu XAML
            // (Asegúrate de que en tu archivo .xaml les hayas puesto x:Name="txtUsername" y x:Name="txtPassword")
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            // 2. Tu validación provisional
            if (username == "admin" && password == "password")
            {
                // Guardamos en las preferencias del dispositivo que el usuario inició sesión
                // Así, si cierra la app y la vuelve a abrir, no le pedirá login otra vez (Ver Paso 2 de la respuesta anterior)
                Preferences.Default.Set("IsLoggedIn", true);

                // Cambia la vista de raíz destruyendo el Login y cargando el Home limpio
                Application.Current.MainPage = new AppShell();
            }
            else
            {
                // Alerta nativa de error en .NET MAUI
                // Nota: Al usar 'await', el método arriba debe llevar la palabra 'async'
                await DisplayAlert("Error de Acceso", "El usuario o la contraseña son incorrectos.", "Aceptar");
            }
        }
    }
}
