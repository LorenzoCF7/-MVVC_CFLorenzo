using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Windows.Input;
using InterfazWPF.Models;

namespace InterfazWPF.ViewModels
{
    public class CarritoViewModel : BaseViewModel
    {
        public ObservableCollection<CarritoItem> Carrito { get; set; } = new();

        public decimal Total => Carrito.Sum(i => i.Subtotal);

        public ICommand AgregarCommand { get; }
        public ICommand EliminarCommand { get; }

        public CarritoViewModel()
        {
            AgregarCommand = new RelayCommand(p => AgregarProducto((Producto)p));
            EliminarCommand = new RelayCommand(p => EliminarProducto((Producto)p));
        }

        private void AgregarProducto(Producto producto)
        {
            var item = Carrito.FirstOrDefault(c => c.Producto.Id == producto.Id);
            if (item == null)
                Carrito.Add(new CarritoItem { Producto = producto, Cantidad = 1 });
            else
                item.Cantidad++;
            OnPropertyChanged(nameof(Total));
        }

        private void EliminarProducto(Producto producto)
        {
            var item = Carrito.FirstOrDefault(c => c.Producto.Id == producto.Id);
            if (item != null)
                Carrito.Remove(item);
            OnPropertyChanged(nameof(Total));
        }
    }
}
