using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
namespace kiosco
{
    public class Conexion
    {
        //atributos clase
         private const string servidor = "127.0.0.1";
         private const string puerto = "3306";
         private const string username = "root";
         private const string password = "umajaponluna123";
         private const string database = "kiosco";

         //atributos instancia
         private string cadena_conexion;
         //constructor
         public Conexion()
         {
             cadena_conexion = $"server={servidor};port={puerto};user id={username};password={password};database={database};";
         }

         // Método que devuelve la conexión
         public MySqlConnection getConexion()
         {
             return new MySqlConnection(cadena_conexion);
         }
     
    }
}
