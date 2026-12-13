using System;
using System.Windows;
using System.Windows.Threading;
using MySql.Data.MySqlClient;

namespace Practica4GameZone
{
    public partial class F_Login : Window
    {
        private int intentosFallidos = 0;
        private bool usuarioBloqueado = false;
        private DispatcherTimer temporizador;

        public F_Login()
        {
            InitializeComponent();

            temporizador = new DispatcherTimer();
            temporizador.Interval = TimeSpan.FromSeconds(30);
            temporizador.Tick += Temporizador_Tick;
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (usuarioBloqueado)
            {
                txtMensaje.Text = "Usuario bloqueado temporalmente.";
                return;
            }

            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Password;

            if (usuario == "" || password == "")
            {
                txtMensaje.Text = "Introduzca usuario y contraseña.";
                return;
            }

            try
            {
                DatabaseHelper db = new DatabaseHelper();

                using (MySqlConnection conexion = db.AbrirConexion())
                {
                    string sql = "SELECT COUNT(*) FROM Usuarios " +
                                 "WHERE nombre_usuario = @usuario " +
                                 "AND password = @password";

                    MySqlCommand comando =
                        new MySqlCommand(sql, conexion);

                    comando.Parameters.AddWithValue("@usuario", usuario);
                    comando.Parameters.AddWithValue("@password", password);

                    int resultado = Convert.ToInt32(comando.ExecuteScalar());

                    if (resultado > 0)
                    {
                        intentosFallidos = 0;

                        MessageBox.Show("Inicio de sesión correcto.");

                        MainWindow ventanaPrincipal = new MainWindow();
                        ventanaPrincipal.Show();

                        this.Close();
                    }
                    else
                    {
                        intentosFallidos++;

                        txtMensaje.Text =
                            "Usuario o contraseña incorrectos.";

                        if (intentosFallidos >= 3)
                        {
                            usuarioBloqueado = true;
                            btnLogin.IsEnabled = false;

                            txtMensaje.Text =
                                "Usuario bloqueado durante 30 segundos.";

                            temporizador.Start();
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                txtMensaje.Text =
                    "Error de conexión con la base de datos.";
            }
        }

        private void BtnNuevoUsuario_Click(object sender, RoutedEventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Password;

            if (usuario == "" || password == "")
            {
                txtMensaje.Text = "Introduce usuario y contraseña.";
                return;
            }

            try
            {
                DatabaseHelper db = new DatabaseHelper();

                using (MySqlConnection conexion = db.AbrirConexion())
                {
                    string sql = "INSERT INTO Usuarios " +
                                 "(nombre_usuario, password) " +
                                 "VALUES (@usuario, @password)";

                    MySqlCommand comando =
                        new MySqlCommand(sql, conexion);

                    comando.Parameters.AddWithValue("@usuario", usuario);
                    comando.Parameters.AddWithValue("@password", password);

                    comando.ExecuteNonQuery();

                    MessageBox.Show("Usuario registrado correctamente.");

                    txtUsuario.Clear();
                    txtPassword.Clear();
                    txtMensaje.Text = "";
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    txtMensaje.Text = "El usuario ya existe.";
                }
                else
                {
                    txtMensaje.Text =
                        "Error de conexión con la base de datos.";
                }
            }
        }

        private void Temporizador_Tick(object? sender, EventArgs e)
        {
            temporizador.Stop();

            usuarioBloqueado = false;
            intentosFallidos = 0;
            btnLogin.IsEnabled = true;

            txtMensaje.Text = "";
        }

        private void BtnSalir_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}