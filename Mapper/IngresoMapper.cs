
using System;
using System.Data;
using Entity;

namespace Mapper
{
    public class IngresoMapper
    {
        public Ingreso Mapear(DataRow row)
        {
            Ingreso ingreso = new Ingreso();

            ingreso.IdIngreso = Convert.ToInt32(row["ID_INGRESO"]);
            ingreso.CodigoBarras = row["CODIGO_BARRAS"].ToString()!;
            ingreso.NombreInsumo = row["NOMBRE_INSUMO"].ToString()!;
            ingreso.DescripcionInsumo = row["DESCRIPCION_INSUMO"].ToString()!;

            ingreso.Empresa = new Empresa();
            ingreso.Empresa.IdEmpresa = Convert.ToInt32(row["ID_EMPRESA_FABRICANTE"]);
            ingreso.Empresa.Descripcion = row["DESCRIPCION_EMPRESA"].ToString()!;

            ingreso.Cantidad = Convert.ToInt32(row["CANTIDAD"]);
            ingreso.NombreResponsable = row["NOMBRE_RESPONSABLE"].ToString()!;
            ingreso.FechaRegistro = Convert.ToDateTime(row["FECHA_REGISTRO"]);

            return ingreso;
        }
    }
}
