
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using Entity;
using Mapper;

namespace DAL
{
    public class IngresoDao
    {
        public List<Ingreso> Listar()
        {
            List<Ingreso> ingresos = new List<Ingreso>();

            string query = @"SELECT I.*, E.DESCRIPCION AS DESCRIPCION_EMPRESA
                             FROM INGRESO I
                             INNER JOIN EMPRESA E ON E.ID_EMPRESA = I.ID_EMPRESA_FABRICANTE";

            using (SqlConnection connection = new SqlConnection(ConnectionUtils.GetConnectionString()))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable tabla = new DataTable();
                        adapter.Fill(tabla);

                        IngresoMapper mapper = new IngresoMapper();

                        foreach (DataRow row in tabla.Rows)
                        {
                            Ingreso ingreso = mapper.Mapear(row);
                            ingresos.Add(ingreso);
                        }
                    }
                }
            }

            return ingresos;
        }

        public void Agregar(Ingreso ingreso)
        {
            string query = @"INSERT INTO INGRESO
        (CODIGO_BARRAS, NOMBRE_INSUMO, DESCRIPCION_INSUMO,
         ID_EMPRESA_FABRICANTE, CANTIDAD, NOMBRE_RESPONSABLE,
         FECHA_REGISTRO)
        VALUES
        (@codigoBarras, @nombreInsumo, @descripcionInsumo,
         @idEmpresa, @cantidad, @nombreResponsable,
         @fechaRegistro)";

            using (SqlConnection connection = new SqlConnection(ConnectionUtils.GetConnectionString()))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@codigoBarras", ingreso.CodigoBarras);
                command.Parameters.AddWithValue("@nombreInsumo", ingreso.NombreInsumo);
                command.Parameters.AddWithValue("@descripcionInsumo", ingreso.DescripcionInsumo);
                command.Parameters.AddWithValue("@idEmpresa", ingreso.Empresa.IdEmpresa);
                command.Parameters.AddWithValue("@cantidad", ingreso.Cantidad);
                command.Parameters.AddWithValue("@nombreResponsable", ingreso.NombreResponsable);
                command.Parameters.AddWithValue("@fechaRegistro", ingreso.FechaRegistro);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public bool Existe(int idIngreso)
        {
            string query = "SELECT COUNT(*) FROM INGRESO WHERE ID_INGRESO = @idIngreso";

            using (SqlConnection connection =
                new SqlConnection(ConnectionUtils.GetConnectionString()))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@idIngreso", idIngreso);

                    connection.Open();

                    int cantidad = Convert.ToInt32(command.ExecuteScalar());

                    return cantidad > 0;
                }
            }
        }

        public void ModificarCantidad(int idIngreso, int nuevaCantidad)
        {
            string query = "UPDATE INGRESO SET CANTIDAD = @cantidad WHERE ID_INGRESO = @idIngreso";

            using (SqlConnection connection = new SqlConnection(ConnectionUtils.GetConnectionString()))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@cantidad", nuevaCantidad);
                command.Parameters.AddWithValue("@idIngreso", idIngreso);

                connection.Open();
                if (command.ExecuteNonQuery() == 0)
                    throw new Exception("No se encontró el ingreso que desea modificar.");
            }
        }

        public void Eliminar(int idIngreso)
        {
            string query = "DELETE FROM INGRESO WHERE ID_INGRESO = @idIngreso";

            using (SqlConnection connection = new SqlConnection(ConnectionUtils.GetConnectionString()))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@idIngreso", idIngreso);

                connection.Open();
                if (command.ExecuteNonQuery() == 0)
                    throw new Exception("No se encontró el ingreso que desea eliminar.");
            }
        }
    }
}
