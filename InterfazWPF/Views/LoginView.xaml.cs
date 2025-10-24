using InterfazWPF.Models;
using InterfazWPF.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace InterfazWPF.Views
{
    public partial class LoginView : Page
    {
        private readonly DataService _db = new();

        public LoginView()
        {
            InitializeComponent();
            _db.Database.EnsureCreated();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            var usuario = _db.Usuarios.FirstOrDefault(u => u.Nombre == nombre);

            if (usuario != null)
            {
                if (usuario.Password == password)
                {
                    MessageBox.Show("Login correcto");
                    this.NavigationService.Navigate(new MainView());
                }
                else
                {
                    MessageBox.Show("Contraseña incorrecta");
                }
            }
            else
            {
                usuario = new Usuario { Nombre = nombre, Password = password };
                _db.Usuarios.Add(usuario);
                _db.SaveChanges();

                MessageBox.Show("Usuario creado correctamente");
                this.NavigationService.Navigate(new MainView());
            }
        }
    }
}
