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
        private decimal preciocosto;
        private decimal preciocompra;
        private int stockmaximo;
        private  decimal precioventa;
        private int stockactual;
        private int stockminimo;

        //primero empiezan en privado


        public Producto() { }

        //depues la propiedad publica
        public Producto(int codigo, string nombre, decimal preciocosto, decimal preciocompra_actual, int stockmaximo, decimal precioventa, int stockactual, int stockminimo)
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
        public decimal PrecioCosto { get; set; }
        public decimal PrecioCompra_Actual { get; set; }
        public int StockMaximo { get; set; }
        public decimal PrecioVenta { get; set; }
        public int StockActual { get; set; }
         public int StockMinimo { get; set; }




    }
}

