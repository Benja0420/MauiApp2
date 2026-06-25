using MauiApp2.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiApp2.ViewModels
{
    public class ProductosViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Producto> _productos;
        public ObservableCollection<Producto> Productos
        {
            get => _productos;
            set
            {
                _productos = value;
                OnPropertyChanged();
            }
        }

        public ProductosViewModel()
        {
            // Datos de prueba
            Productos = new ObservableCollection<Producto>
            {
                new Producto { ProductoID = 1, Nombre = "Polera Básica", Talla = "M", Color = "Azul", Precio = 12990, Stock = 15, FechaRegistro = System.DateTime.Now },
                new Producto { ProductoID = 2, Nombre = "Jeans Clásico", Talla = "32", Color = "Negro", Precio = 25990, Stock = 8, FechaRegistro = System.DateTime.Now },
                new Producto { ProductoID = 3, Nombre = "Chaqueta Invierno", Talla = "L", Color = "Gris", Precio = 45990, Stock = 3, FechaRegistro = System.DateTime.Now },
                new Producto { ProductoID = 4, Nombre = "Zapatillas Deportivas", Talla = "42", Color = "Blanco", Precio = 39990, Stock = 12, FechaRegistro = System.DateTime.Now },
                new Producto { ProductoID = 5, Nombre = "Gorro Lana", Talla = "Único", Color = "Rojo", Precio = 8990, Stock = 20, FechaRegistro = System.DateTime.Now }
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
