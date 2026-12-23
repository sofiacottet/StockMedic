
using System;
using System.Data;
using Entity;

namespace Mapper
{
    public class EmpresaMapper
    {
        public Empresa Mapear(DataRow row)
        {
            Empresa empresa = new Empresa();

            empresa.IdEmpresa = Convert.ToInt32(row["ID_EMPRESA"]);
            empresa.Descripcion = row["DESCRIPCION"].ToString()!;

            return empresa;
        }
    }
}
