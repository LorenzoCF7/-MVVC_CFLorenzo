using InterfazWPF.Models;
using InterfazWPF.Views;
using System.Windows;
using System.Windows.Controls;

namespace InterfazWPF
{
    public partial class MainView : Page
    {
        public MainView()
        {
            InitializeComponent();
        }
        private void Carrito(object sender, RoutedEventArgs e)
        {
            
                this.NavigationService.Navigate(new CarritoView());
        
        }

        private void AgregarAlCarrito_Click(object sender, RoutedEventArgs e)
        {
            // Aquí se añade el plato al carrito
            Button boton = sender as Button;
            string plato = boton.Content.ToString();

            // Por ahora solo mostramos un mensaje
            MessageBox.Show($"Se ha añadido '{plato}' al carrito.");

            // Luego puedes almacenar esto en una lista o base de datos
        }
    }
}
