using Capa.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

public class UsuariosDAL
{
    private string conexion = "Server=DESKTOP-ICARL7K\\SQLEXPRESS;Database=Biblioteca;Trusted_Connection=True;";

    public List<Usuarios> Listar()
    {
        List<Usuarios> lista = new List<Usuarios>();

        using (SqlConnection cn = new SqlConnection(conexion))
        {
            SqlCommand cmd = new SqlCommand("sp_listar_usuarios", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Usuarios()
                {
                    IdUsuario = Convert.ToInt32(dr["id_usuario"]),
                    NombreUsuario = dr["Nombre_Usuario"].ToString(),
                    Email = dr["email"].ToString(),
                    Telefono = dr["telefono"].ToString(),
                    Usuario = dr["usuario"].ToString(),
                    Clave = dr["clave"].ToString(),
                    IdRol = Convert.ToInt32(dr["id_rol"]),
                    Estado = Convert.ToBoolean(dr["estado"])
                });
            }
        }

        return lista;
    }

    public void Insertar(Usuarios u)
    {
        using (SqlConnection cn = new SqlConnection(conexion))
        {
            SqlCommand cmd = new SqlCommand("sp_insertar_usuario", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Nombre_Usuario", u.NombreUsuario);
            cmd.Parameters.AddWithValue("@email", u.Email);
            cmd.Parameters.AddWithValue("@telefono", u.Telefono);
            cmd.Parameters.AddWithValue("@usuario", u.Usuario);
            cmd.Parameters.AddWithValue("@clave", u.Clave);
            cmd.Parameters.AddWithValue("@id_rol", u.IdRol);
            cmd.Parameters.AddWithValue("@estado", u.Estado);

            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public void Actualizar(Usuarios u)
    {
        using (SqlConnection cn = new SqlConnection(conexion))
        {
            SqlCommand cmd = new SqlCommand("sp_actualizar_usuario", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@id_usuario", u.IdUsuario);
            cmd.Parameters.AddWithValue("@Nombre_Usuario", u.NombreUsuario);
            cmd.Parameters.AddWithValue("@email", u.Email);
            cmd.Parameters.AddWithValue("@telefono", u.Telefono);
            cmd.Parameters.AddWithValue("@usuario", u.Usuario);
            cmd.Parameters.AddWithValue("@clave", u.Clave);
            cmd.Parameters.AddWithValue("@id_rol", u.IdRol);
            cmd.Parameters.AddWithValue("@estado", u.Estado);

            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public void Eliminar(int id)
    {
        using (SqlConnection cn = new SqlConnection(conexion))
        {
            SqlCommand cmd = new SqlCommand("sp_eliminar_usuario", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@id_usuario", id);

            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}