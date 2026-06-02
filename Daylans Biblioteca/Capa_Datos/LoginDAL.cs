using Capa.Entidades;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public class LoginDAL
{
    private readonly string conexion = ConfigurationManager.ConnectionStrings["cn"].ConnectionString;

    public Login Validar(string usuario, string clave)
    {
        Login obj = null;

        using (SqlConnection cn = new SqlConnection(conexion))
        {
            SqlCommand cmd = new SqlCommand("sp_login", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@usuario", usuario);
            cmd.Parameters.AddWithValue("@clave", clave);

            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                obj = new Login()
                {
                    IdUsuario = Convert.ToInt32(dr["id_usuario"]),
                    NombreUsuario = dr["Nombre_Usuario"].ToString(),
                    IdRol = Convert.ToInt32(dr["id_rol"]),
                    NombreRol = dr["nombre_rol"].ToString()
                };
            }
        }

        return obj;
    }
}