using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class Producto
    {
        private int codigo;
        private string nombre;
        private double preciocosto;
        private double preciocompra;
        private double stockmaximo;
        private double precioventa;
        private double stockactual;
        private double stockminimo;

        //primero empiezan en privado


        public Producto() { }

        //depues la propiedad publica
        public Producto(int codigo, string nombre, double preciocosto, double preciocompra_actual, double stockmaximo, double precioventa, double stockactual, double stockminimo)
        {
            Codigo= codigo;
            Nombre = nombre;
            PrecioCosto = preciocosto;
            PrecioCompra_Actual = preciocompra_actual;
            StockMaximo = stockmaximo;
            PrecioVenta = precioventa;
            StockActual = stockactual;
            StockMinimo = stockminimo;



        }


        // el get sirve para leer el dato

        public int Codigo{ get; set; }
        public string Nombre { get; set; }
        public double PrecioCosto { get; set; }
        public double PrecioCompra_Actual { get; set; }
        public double StockMaximo { get; set; }
        public double PrecioVenta { get; set; }
        public double StockActual { get; set; }
         public double StockMinimo { get; set; }




    }
}

