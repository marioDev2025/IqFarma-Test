using CapaModelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace CapaDatos
{
    
    public class CD_Usuario
    {
        public static CD_Usuario _instancia = null;

        private CD_Usuario()
        {

        }

        public static CD_Usuario Instancia
        {
            get
            {
                if(_instancia == null)
                {
                    _instancia = new CD_Usuario();
                }
                return _instancia;
            }
        }

        public List<Area> ListarArea()
        {
            List<Area> lista = new List<Area>();

            using (SqlConnection cn = new SqlConnection(Conexion.CNN))
            {
                SqlCommand cmd = new SqlCommand("sp_ListarArea", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    cn.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        lista.Add(new Area()
                        {
                            IdArea = Convert.ToInt32(dr["cod_area"]),
                            Nombre = dr["nom_area"].ToString()
                        });
                    }

                    dr.Close();

                }
                catch (Exception ex)
                {
                    lista = null;
                }
            }

            return lista;
        }

        public List<Usuarios> ObtenerUsuarios()
        {
            List<Usuarios> rptListaUsuario = new List<Usuarios>();

            using (SqlConnection oConexion = new SqlConnection(Conexion.CNN))
            {
                SqlCommand cmd = new SqlCommand("sp_ListarUsuario", oConexion);
                cmd.CommandType = CommandType.StoredProcedure;

                try
                {
                    oConexion.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        rptListaUsuario.Add(new Usuarios()
                        {
                            IdUsuario = Convert.ToInt32(dr["cod_usu"]),
                            Nombres = dr["nom_usu"].ToString(),
                            Clave = dr["contra"].ToString(),
                            Fecha = dr["fecha"].ToString(),
                            IdArea = Convert.ToInt32(dr["cod_area"]),
                            Area = dr["nom_area"].ToString()
                        });
                    }

                    dr.Close();

                    return rptListaUsuario;
                }
                catch (Exception ex)
                {
                    rptListaUsuario = null;
                    return rptListaUsuario;
                }
            }
        }

        public bool InsertarUsuario(Usuarios usuario)
        {
            bool resultado = false;

            using (SqlConnection cn = new SqlConnection(Conexion.CNN))
            {
                SqlCommand cmd = new SqlCommand("sp_InsertarUsuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@nom_usu", usuario.Nombres);
                cmd.Parameters.AddWithValue("@contra", usuario.Clave);
                cmd.Parameters.AddWithValue("@cod_area", usuario.IdArea);

                try
                {
                    cn.Open();

                    cmd.ExecuteNonQuery();

                    resultado = true;
                }
                catch (Exception ex)
                {
                    resultado = false;
                }
            }

            return resultado;
        }

        public bool ModificarUsuario(Usuarios usuario)
        {
            bool resultado = false;
            using (SqlConnection cn = new SqlConnection(Conexion.CNN))
            {
                SqlCommand cmd = new SqlCommand("sp_ModificarUsuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@cod_usu", usuario.IdUsuario);
                cmd.Parameters.AddWithValue("@nom_usu", usuario.Nombres);
                cmd.Parameters.AddWithValue("@contra", usuario.Clave);
                cmd.Parameters.AddWithValue("@cod_area", usuario.IdArea);

                try
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    resultado = true;
                }
                catch (Exception ex)
                {
                    resultado = false;
                }

            }
            return resultado;
        }

        public bool EliminarUsuario(int idUsuario)
        {
            bool resultado = false;
            using (SqlConnection cn = new SqlConnection(Conexion.CNN))
            {
                SqlCommand cmd = new SqlCommand("sp_EliminarUsuario", cn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@cod_usu", idUsuario);

                try
                {
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    resultado = true;
                }
                catch (Exception ex)
                {
                    resultado = false;
                }

            }
            return resultado;
        }

    }


}
