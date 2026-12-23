
using System;
using System.Collections.Generic;
using DAL;
using Entity;

namespace BLL
{
    public class EmpresaBLL
    {
        private EmpresaDao empresaDao = new EmpresaDao();

        public List<Empresa> Listar()
        {
            try
            {
                return empresaDao.Listar();
            }
            catch (Exception ex)
            {
                throw new Exception($"No se pudieron listar las empresas. {ex.Message}", ex);
            }
        }
    }
}
