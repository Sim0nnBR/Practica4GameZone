using System;

namespace Catalogo.Componentes
{
    public class CarritoEventArgs : EventArgs
    {
        public int JuegoId { get; set; }
        public string Titulo { get; set; }
        public string Plataforma { get; set; }
        public decimal Precio { get; set; }

        public CarritoEventArgs(int juegoId, string titulo,
                               string plataforma, decimal precio)
        {
            JuegoId = juegoId;
            Titulo = titulo;
            Plataforma = plataforma;
            Precio = precio;
        }
    }
}