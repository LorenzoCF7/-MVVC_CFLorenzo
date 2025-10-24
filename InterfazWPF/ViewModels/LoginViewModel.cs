using System.Linq;
using System.Windows;
using System.Windows.Input;
using InterfazWPF.Models;
using InterfazWPF.Services;

namespace InterfazWPF.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly DataService _db = new();

        public string Nombre { get; set; }   // Usuario
        public string Email { get; set; }    // Opcional si quieres email
        public ICommand LoginCommand { get; }

        public event Action? OnLoginSuccess; // Evento para cambiar de vista

        public LoginViewModel()
        {
            _db.Database.EnsureCreated();
            LoginCommand = new RelayCommand(p =>
            {
                var password = p as string;
                LoginOrRegister(Nombre, password);
            });
        }

        private void LoginOrRegister(string nombre, string password)
        {
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            // Verificar si el usuario existe
            var usuario = _db.Usuarios.FirstOrDefault(u => u.Nombre == nombre);

            if (usuario != null)
            {
                // Existe → verificar contraseña
                if (usuario.Password == password)
                {
                    OnLoginSuccess?.Invoke(); // Cambia a MainView
                }
                else
                {
                    MessageBox.Show("Contraseña incorrecta.");
                }
            }
            else
            {
                // No existe → crear cuenta
                usuario = new Usuario
                {
                    Nombre = nombre,
                    Password = password,
                };
                _db.Usuarios.Add(usuario);
                _db.SaveChanges();

                MessageBox.Show("Usuario creado con éxito.");
                OnLoginSuccess?.Invoke(); // Cambia a MainView
            }
        }
    }
}
