using MauiApp2.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiApp2.ViewModels
{
    public class ClientesViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Cliente> _clientes;
        public ObservableCollection<Cliente> Clientes
        {
            get => _clientes;
            set
            {
                _clientes = value;
                OnPropertyChanged();
            }
        }

        public ClientesViewModel()
        {
            // Datos de prueba simulados basados en el script
            Clientes = new ObservableCollection<Cliente>
            {
                new Cliente { ClienteID = 1, RUT = "12345678-9", Nombre = "Juan", Apellido = "Pérez", Email = "juan.perez@email.com", Telefono = "912345678", FechaRegistro = System.DateTime.Now },
                new Cliente { ClienteID = 2, RUT = "98765432-1", Nombre = "María", Apellido = "González", Email = "maria.gonzalez@email.com", Telefono = "987654321", FechaRegistro = System.DateTime.Now }
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
