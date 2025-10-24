using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using InterfazWPF.Models;

namespace InterfazWPF.Views
{
    public partial class CarritoView : Page
    {
        private List<CarritoItem> carrito = new();

        public CarritoView()
        {
            InitializeComponent();

            // Datos de prueba (luego se cargarían desde la base de datos o el ViewModel)
            carrito.Add(new CarritoItem { Nombre = "Pizza Margarita", Cantidad = 2, Precio = 8.5m });
            carrito.Add(new CarritoItem { Nombre = "Tiramisú", Cantidad = 1, Precio = 4.0m });

            lvCarrito.ItemsSource = carrito;
            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            decimal total = carrito.Sum(p => p.Total);
            txtTotal.Text = $"Total: {total} €";
        }

        private void FinalizarCompra_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Compra finalizada correctamente. ¡Gracias por tu pedido!");
            carrito.Clear();
            lvCarrito.ItemsSource = null;
            ActualizarTotal();
        }

        private void Volver_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.GoBack();
        }
    }

    // Clase simple para mostrar los productos en el carrito
    public class CarritoItem
    {
        public string Nombre { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Total => Cantidad * Precio;
    }
}
