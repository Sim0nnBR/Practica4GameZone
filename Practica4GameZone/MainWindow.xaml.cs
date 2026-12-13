using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Globalization;
using MySql.Data.MySqlClient;
using Catalogo.Componentes;

namespace Practica4GameZone
{
    public partial class MainWindow : Window
    {
        private List<CarritoEventArgs> carrito =
            new List<CarritoEventArgs>();

        private SpeechRecognitionEngine? reconocedor;
        private SpeechSynthesizer voz = new SpeechSynthesizer();

        private volatile bool hablando = false;

        private F_Carrito? ventanaCarrito;

        private string[] numeros =
        {
            "uno", "dos", "tres",
            "cuatro", "cinco", "seis"
        };

        private string[] juegos =
        {
            "GTA VI",
            "FC 27",
            "FNAF",
            "Minecraft",
            "Red Dead Redemption 2",
            "God of War Ragnarok"
        };

        public MainWindow()
        {
            InitializeComponent();
            CargarJuegos();
            IniciarVoz();
        }

        private void CargarJuegos()
        {
            try
            {
                DatabaseHelper db = new DatabaseHelper();

                using (MySqlConnection conexion = db.AbrirConexion())
                {
                    string sql = "SELECT * FROM Juegos ORDER BY id";

                    MySqlCommand comando =
                        new MySqlCommand(sql, conexion);

                    MySqlDataReader lector = comando.ExecuteReader();

                    while (lector.Read())
                    {
                        TarjetaJuego tarjeta = new TarjetaJuego();

                        tarjeta.JuegoId = Convert.ToInt32(lector["id"]);
                        tarjeta.Titulo = lector["titulo"].ToString();
                        tarjeta.Plataforma = lector["plataforma"].ToString();
                        tarjeta.Precio = Convert.ToDecimal(lector["precio"]);

                        string imagen = lector["imagen"].ToString();

                        tarjeta.Imagen = new BitmapImage(
                            new Uri("pack://application:,,,/Practica4GameZone;component/Imagenes/" + imagen));

                        int posicion = Array.IndexOf(juegos, tarjeta.Titulo);

                        if (posicion >= 0)
                        {
                            tarjeta.ComandoVoz =
                                "Voz: Comprar " + numeros[posicion];
                        }

                        tarjeta.AgregadoAlCarrito += AgregarAlCarrito;

                        panelJuegos.Children.Add(tarjeta);
                    }

                    lector.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los juegos: " + ex.Message);
            }
        }

        private void AgregarAlCarrito(object sender, CarritoEventArgs e)
        {
            carrito.Add(e);
            ActualizarCarrito();

            MessageBox.Show(e.Titulo + " añadido al carrito");
        }

        private decimal CalcularTotal()
        {
            decimal total = 0;

            foreach (CarritoEventArgs juego in carrito)
            {
                total += juego.Precio;
            }

            return total;
        }

        private void ActualizarCarrito()
        {
            btnCarrito.Content = "Carrito (" + carrito.Count + ")";

            txtTotal.Text = "Total: " +
                CalcularTotal().ToString("F2") + " €";

            if (ventanaCarrito != null)
            {
                ventanaCarrito.ActualizarLista();
            }
        }

        private void BtnCarrito_Click(object sender, RoutedEventArgs e)
        {
            AbrirCarrito();
        }

        private void AbrirCarrito()
        {
            if (ventanaCarrito == null)
            {
                ventanaCarrito = new F_Carrito(carrito);

                ventanaCarrito.Owner = this;

                ventanaCarrito.Closed += (sender, e) =>
                {
                    ventanaCarrito = null;
                    ActualizarCarrito();
                };

                ventanaCarrito.ShowDialog();
            }
        }

        private void IniciarVoz()
        {
            try
            {
                voz.SpeakCompleted += (sender, e) =>
                {
                    hablando = false;
                };

                reconocedor = new SpeechRecognitionEngine(
                    new CultureInfo("es-ES"));

                Choices comandos = new Choices();

                foreach (string numero in numeros)
                {
                    comandos.Add("comprar " + numero);
                    comandos.Add("eliminar " + numero);
                }

                comandos.Add("abrir cesta");
                comandos.Add("cerrar cesta");
                comandos.Add("vaciar carrito");
                comandos.Add("consultar precio");
                comandos.Add("consultar cantidad");
                comandos.Add("mostrar ayuda");

                GrammarBuilder constructor = new GrammarBuilder();

                constructor.Culture = new CultureInfo("es-ES");
                constructor.Append(comandos);

                Grammar gramatica = new Grammar(constructor);

                reconocedor.LoadGrammar(gramatica);
                reconocedor.SetInputToDefaultAudioDevice();

                reconocedor.SpeechRecognized += ReconocerComando;

                reconocedor.RecognizeAsync(RecognizeMode.Multiple);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de reconocimiento: " + ex.Message);
            }
        }

        private void ReconocerComando(object sender,
                                      SpeechRecognizedEventArgs e)
        {
            System.Diagnostics.Debug.WriteLine(
                "Escuchado: " + e.Result.Text +
                " Confianza: " + e.Result.Confidence);

            if (e.Result.Confidence < 0.45 || hablando)
            {
                return;
            }

            Dispatcher.BeginInvoke(new Action(() =>
            {
                bool carritoActivo = ventanaCarrito != null
                    && ventanaCarrito.IsActive;

                if (hablando || (!IsActive && !carritoActivo))
                {
                    return;
                }

                string comando = e.Result.Text;

                for (int i = 0; i < numeros.Length; i++)
                {
                    if (comando == "comprar " + numeros[i])
                    {
                        AgregarPorVoz(juegos[i]);
                        return;
                    }

                    if (comando == "eliminar " + numeros[i])
                    {
                        EliminarPorVoz(juegos[i]);
                        return;
                    }
                }

                switch (comando)
                {
                    case "abrir cesta":
                        Hablar("Abriendo carrito");
                        AbrirCarrito();
                        break;

                    case "cerrar cesta":

                        if (ventanaCarrito != null)
                        {
                            ventanaCarrito.Close();
                            Hablar("Carrito cerrado");
                        }
                        else
                        {
                            Hablar("El carrito ya está cerrado");
                        }

                        break;

                    case "vaciar carrito":

                        carrito.Clear();
                        ActualizarCarrito();
                        Hablar("Carrito vaciado correctamente");

                        break;

                    case "consultar precio":

                        Hablar("El total del carrito es " +
                            CalcularTotal().ToString("F2") + " euros");

                        break;

                    case "consultar cantidad":

                        Hablar("Tienes " + carrito.Count +
                            " videojuegos en el carrito");

                        break;

                    case "mostrar ayuda":

                        Hablar("Estos son los comandos disponibles");

                        MessageBox.Show(
                            "Comprar uno: GTA VI\n" +
                            "Comprar dos: FC 27\n" +
                            "Comprar tres: FNAF\n" +
                            "Comprar cuatro: Minecraft\n" +
                            "Comprar cinco: Red Dead Redemption 2\n" +
                            "Comprar seis: God of War Ragnarok\n\n" +
                            "Eliminar uno, dos, tres, cuatro, cinco o seis\n" +
                            "Abrir cesta\n" +
                            "Cerrar cesta\n" +
                            "Vaciar carrito\n" +
                            "Consultar precio\n" +
                            "Consultar cantidad",
                            "Ayuda de GameZone");

                        break;
                }
            }));
        }

        private void AgregarPorVoz(string titulo)
        {
            foreach (TarjetaJuego tarjeta in panelJuegos.Children)
            {
                if (tarjeta.Titulo == titulo)
                {
                    carrito.Add(new CarritoEventArgs(
                        tarjeta.JuegoId,
                        tarjeta.Titulo,
                        tarjeta.Plataforma,
                        tarjeta.Precio));

                    ActualizarCarrito();

                    Hablar(titulo + " añadido al carrito");

                    return;
                }
            }

            Hablar("No se ha encontrado el videojuego");
        }

        private void EliminarPorVoz(string titulo)
        {
            for (int i = 0; i < carrito.Count; i++)
            {
                if (carrito[i].Titulo == titulo)
                {
                    carrito.RemoveAt(i);

                    ActualizarCarrito();

                    Hablar(titulo + " eliminado del carrito");

                    return;
                }
            }

            Hablar("Ese videojuego no está en el carrito");
        }

        private void Hablar(string mensaje)
        {
            try
            {
                hablando = true;
                voz.SpeakAsync(mensaje);
            }
            catch (Exception ex)
            {
                hablando = false;
                MessageBox.Show("Error de voz: " + ex.Message);
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            if (reconocedor != null)
            {
                reconocedor.RecognizeAsyncCancel();
                reconocedor.Dispose();
            }

            voz.Dispose();

            base.OnClosed(e);
        }
    }
}