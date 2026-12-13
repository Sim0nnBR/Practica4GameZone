using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Catalogo.Componentes
{
    public partial class TarjetaJuego : UserControl
    {
        private decimal precio;

        public TarjetaJuego()
        {
            InitializeComponent();
        }

        [Category("Juego")]
        [Description("Identificador del videojuego")]
        [DefaultValue(0)]
        public int JuegoId { get; set; }

        [Category("Juego")]
        [Description("Título del videojuego")]
        [DefaultValue("Título del juego")]
        public string Titulo
        {
            get { return txtTitulo.Text; }
            set { txtTitulo.Text = value; }
        }

        [Category("Juego")]
        [Description("Plataforma del videojuego")]
        [DefaultValue("PS5")]
        public string Plataforma
        {
            get { return txtPlataforma.Text; }
            set { txtPlataforma.Text = value; }
        }

        [Category("Juego")]
        [Description("Precio del videojuego")]
        [DefaultValue(typeof(decimal), "0")]
        public decimal Precio
        {
            get { return precio; }
            set
            {
                precio = value;
                txtPrecio.Text = precio.ToString("F2") + " €";
            }
        }

        [Category("Juego")]
        [Description("Imagen del videojuego")]
        public ImageSource Imagen
        {
            get { return imgJuego.Source; }
            set { imgJuego.Source = value; }
        }

        [Category("Juego")]
        [Description("Comando para comprar por voz")]
        [DefaultValue("Comando de voz")]
        public string ComandoVoz
        {
            get { return txtComando.Text; }
            set { txtComando.Text = value; }
        }

        public event EventHandler<CarritoEventArgs>? AgregadoAlCarrito;

        private void BtnAgregar_Click(object sender, RoutedEventArgs e)
        {
            AgregadoAlCarrito?.Invoke(this,
                new CarritoEventArgs(
                    JuegoId, Titulo, Plataforma, Precio));
        }
    }
}