using Mysqlx.Cursor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kiosco
{
    public class CuentaCorriente
    {
        // Atributos privados
        private int id_usuario;
        private int dni_cliente;
        private DateTime fecha_creacion;
        private int nro_cuenta;
        private decimal saldo;
        private decimal saldo_maximo;

        // Constructor vacío
        public CuentaCorriente() { }

        // Constructor con parámetros
        public CuentaCorriente(int idUsuario, int dniCliente, DateTime fechaCreacion,
                               int nroCuenta, decimal saldo, decimal saldoMaximo)
        {
            IdUsuario = idUsuario;
            DniCliente = dniCliente;
            FechaCreacion = fechaCreacion;
            NroCuenta = nroCuenta;
            Saldo = saldo;
            SaldoMaximo = saldoMaximo;
        }

        // PROPIEDADES (idénticas al formato de Compra)
        public int IdUsuario { get => id_usuario; set => id_usuario = value; }
        public int DniCliente { get => dni_cliente; set => dni_cliente = value; }
        public DateTime FechaCreacion { get => fecha_creacion; set => fecha_creacion = value; }
        public int NroCuenta { get => nro_cuenta; set => nro_cuenta = value; }
        public decimal Saldo { get => saldo; set => saldo = value; }
        public decimal SaldoMaximo { get => saldo_maximo; set => saldo_maximo = value; }
    }
}
