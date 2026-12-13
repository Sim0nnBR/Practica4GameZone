using System.Collections.Generic;
using System.Windows;
using Catalogo.Componentes;

namespace Practica4GameZone
{
    public partial class F_Carrito : Window
    {
        private List<CarritoEventArgs> carrito;

        public F_Carrito(List<CarritoEventArgs> juegos)
        {
            InitializeComponent();
            carrito = juegos;
            ActualizarLista();
        }

        public void ActualizarLista()
        {
            listaCarrito.Items.Clear();

            decimal total = 0;

            foreach (CarritoEventArgs juego in carrito)
            {
                listaCarrito.Items.Add(
                    juego.Titulo + " - " +
                    juego.Plataforma + " - " +
                    juego.Precio.ToString("F2") + " €");

                total += juego.Precio;
            }

            txtTotal.Text = "Total: " + total.ToString("F2") + " €";
        }

        private void BtnQuitar_Click(object sender, RoutedEventArgs e)
        {
            int posicion = listaCarrito.SelectedIndex;

            if (posicion >= 0)
            {
                carrito.RemoveAt(posicion);
                ActualizarLista();
            }
            else
            {
                MessageBox.Show("Selecciona un juego primero.");
            }
        }

        private void BtnVaciar_Click(object sender, RoutedEventArgs e)
        {
            carrito.Clear();
            ActualizarLista();
        }

        private void BtnVolver_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}