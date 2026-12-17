using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using Prueba10.Models;

namespace Prueba10.Datos
{
    public class BDCompras
    {
        string conexxion = "Data Source=192.168.18.21;Initial Catalog=Gasto;Integrated Security=True";

        public bool Guardar(BECompras compras)
        {
            bool rspt;
            try
            {
                using (var cn = new SqlConnection(conexxion))
                {
                    cn.Open();
                    SqlCommand cm = new SqlCommand("ComprasCrear", cn);
                    cm.Parameters.AddWithValue("l_DesCompras", compras.l_DesCompras);
                    cm.Parameters.AddWithValue("n_Precio", compras.n_Precio);
                    cm.Parameters.AddWithValue("l_fecha", compras.l_fecha);
                    cm.CommandType = CommandType.StoredProcedure;
                    cm.ExecuteNonQuery();
                }
                rspt = true;
            }
            catch(Exception e)
            {
                rspt = false;
            }
            return rspt;
        }

        public bool Editar(BECompras compras)
        {
            bool rspt;
            try
            {
                using (var cn = new SqlConnection(conexxion))
                {
                    cn.Open();
                    SqlCommand cm = new SqlCommand("ComprasEditar", cn);
                    cm.Parameters.AddWithValue("id_Compras", compras.id_Compras);
                    cm.Parameters.AddWithValue("l_DesCompras", compras.l_DesCompras);
                    cm.Parameters.AddWithValue("n_Precio", compras.n_Precio); 
                    cm.CommandType = CommandType.StoredProcedure;
                    cm.ExecuteNonQuery();
                }
                rspt = true;
            }
            catch (Exception e)
            {
                rspt = false;
            }
            return rspt;
        }

        public bool Eliminar(BECompras compras)
        {
            bool rspt;
            try
            {
                using (var cn = new SqlConnection(conexxion))
                {
                    cn.Open();
                    SqlCommand cm = new SqlCommand("ComprasEliminar", cn);
                    cm.Parameters.AddWithValue("id_Compras", compras.id_Compras); 
                    cm.CommandType = CommandType.StoredProcedure;
                    cm.ExecuteNonQuery();
                }
                rspt = true;
            }
            catch (Exception e)
            {
                rspt = false;
            }
            return rspt;
        }
        public List<BECompras> Listar()
        {
            var rspt = new List<BECompras>();
            try
            {
                using (var cn = new SqlConnection(conexxion))
                {
                    cn.Open();
                    SqlCommand cm = new SqlCommand("ComprasTodo", cn);
                    cm.CommandType = CommandType.StoredProcedure;
                    using (var dr = cm.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            rspt.Add(new BECompras() {
                                l_DesCompras = dr["l_DesCompras"].ToString(),
                                n_Precio = Convert.ToInt32(dr["n_Precio"].ToString()),
                                id_Compras = Convert.ToInt32(dr["id_Compras"].ToString()), 
                            });
                        }
                    }
                } 
            }
            catch (Exception e)
            {
                
            }
            return rspt;
        }

        public BECompras Selecionar(BECompras compras)
        {
            var rspt = new BECompras();
            try
            {
                using (var cn = new SqlConnection(conexxion))
                {
                    cn.Open();
                    SqlCommand cm = new SqlCommand("ComprasSelecionar", cn);
                    cm.Parameters.AddWithValue("id_Compras", compras.id_Compras);
                    cm.CommandType = CommandType.StoredProcedure;
                    using (var dr = cm.ExecuteReader())
                    {
                        while (dr.Read())
                        { 
                            rspt.l_DesCompras = dr["l_DesCompras"].ToString();
                            rspt.n_Precio = Convert.ToInt32(dr["n_Precio"].ToString());
                            rspt.id_Compras = Convert.ToInt32(dr["id_Compras"].ToString()); 
                        }
                    }
                }
            }
            catch (Exception e)
            {

            }
            return rspt;
        }
    }
}