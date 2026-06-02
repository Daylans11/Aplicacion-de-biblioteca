using Capa.Entidades;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

public class RolesDAL
{
    private string conexion = "Server=DESKTOP-ICARL7K\\SQLEXPRESS;Database=Biblioteca;Trusted_Connection=True;";

    public List<Roles> Listar()
    {
        List<Roles> lista = new List<Roles>();

        using (SqlConnection cn = new SqlConnection(conexion))
        {
            SqlCommand cmd = new SqlCommand("sp_listar_roles", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cn.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                lista.Add(new Roles()
                {
                    IdRol = Convert.ToInt32(dr["id_rol"]),
                    NombreRol = dr["nombre_rol"].ToString()
                });
            }
        }

        return lista;
    }

    public void Insertar(Roles r)
    {
        using (SqlConnection cn = new SqlConnection(conexion))
        {
            SqlCommand cmd = new SqlCommand("sp_insertar_rol", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@nombre_rol", r.NombreRol);

            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public void Actualizar(Roles r)
    {
        using (SqlConnection cn = new SqlConnection(conexion))
        {
            SqlCommand cmd = new SqlCommand("sp_actualizar_rol", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@id_rol", r.IdRol);
            cmd.Parameters.AddWithValue("@nombre_rol", r.NombreRol);

            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    public void Eliminar(int id)
    {
        using (SqlConnection cn = new SqlConnection(conexion))
        {
            SqlCommand cmd = new SqlCommand("sp_eliminar_rol", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@id_rol", id);

            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}