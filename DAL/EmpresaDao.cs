
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Entity;
using Mapper;

namespace DAL
{
    public class EmpresaDao
    {
        public List<Empresa> Listar()
        {
            List<Empresa> empresas = new List<Empresa>();

            string query = "SELECT * FROM EMPRESA";

            using (SqlConnection connection = new SqlConnection(ConnectionUtils.GetConnectionString()))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable tabla = new DataTable();
                        adapter.Fill(tabla);

                        EmpresaMapper mapper = new EmpresaMapper();

                        foreach (DataRow row in tabla.Rows)
                        {
                            Empresa empresa = mapper.Mapear(row);
                            empresas.Add(empresa);
                        }
                    }
                }
            }

            return empresas;
        }
    
    
public bool Existe(int idEmpresa)
        {
            string query = "SELECT COUNT(*) FROM EMPRESA WHERE ID_EMPRESA = @idEmpresa";

            using (SqlConnection connection = new SqlConnection(ConnectionUtils.GetConnectionString()))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idEmpresa", idEmpresa);

                    connection.Open();

                    int cantidad = Convert.ToInt32(command.ExecuteScalar());

                    return cantidad > 0;
                }
            }
        }

    }
}
