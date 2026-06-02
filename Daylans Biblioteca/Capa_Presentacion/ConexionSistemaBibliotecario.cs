using System.Data.SqlClient;

namespace Capa.Presentacion
{
    public class ConexionSistemaBibliotecario
    {
        public static SqlConnection ObtenerConexion()
        {
            SqlConnection cn = new SqlConnection("Data Source=localhost;Initial Catalog=Biblioteca;Integrated Security=True");
            return cn;
        }
    }
}
