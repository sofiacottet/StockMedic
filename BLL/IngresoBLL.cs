using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using DAL;
using Entity;

namespace BLL
{
    public class IngresoBLL
    {
        private readonly IngresoDao ingresoDao = new IngresoDao();
        private readonly EmpresaDao empresaDao = new EmpresaDao();

        public List<Ingreso> Listar()
        {
            try
            {
                return ingresoDao.Listar();
            }
            catch (Exception ex)
            {
                throw new Exception($"No se pudieron listar los ingresos. {ex.Message}", ex);
            }
        }

        public void Validar(Ingreso ingreso)
        {
            try
            {
                ValidarIngreso(ingreso);
            }
            catch (Exception ex)
            {
                throw new Exception($"El ingreso no es válido. {ex.Message}", ex);
            }
        }

        public void AgregarMasivo(List<Ingreso> ingresos)
        {
            try
            {
                if (ingresos == null || ingresos.Count == 0)
                    throw new Exception("Debe agregar al menos un ingreso.");

                using (TransactionScope scope = CrearTransaccion())
                {
                    foreach (Ingreso ingreso in ingresos)
                    {
                        ValidarIngreso(ingreso);
                        ingreso.FechaRegistro = DateTime.Now;
                        ingresoDao.Agregar(ingreso);
                    }

                    // Si no se llega a Complete(), al salir del using se deshace todo.
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"No se pudieron guardar los ingresos. {ex.Message}", ex);
            }
        }

        public void ModificarCantidad(int idIngreso, int nuevaCantidad)
        {
            try
            {
                if (idIngreso <= 0)
                    throw new Exception("Debe ingresar un ID de ingreso válido.");

                if (nuevaCantidad <= 0)
                    throw new Exception("La cantidad debe ser mayor a cero.");

                using (TransactionScope scope = CrearTransaccion())
                {
                    if (!ingresoDao.Existe(idIngreso))
                        throw new Exception("El ingreso que desea modificar no existe.");

                    ingresoDao.ModificarCantidad(idIngreso, nuevaCantidad);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"No se pudo modificar la cantidad. {ex.Message}", ex);
            }
        }

        public void Eliminar(int idIngreso)
        {
            try
            {
                if (idIngreso <= 0)
                    throw new Exception("Debe ingresar un ID de ingreso válido.");

                using (TransactionScope scope = CrearTransaccion())
                {
                    if (!ingresoDao.Existe(idIngreso))
                        throw new Exception("El ingreso que desea eliminar no existe.");

                    ingresoDao.Eliminar(idIngreso);
                    scope.Complete();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"No se pudo eliminar el ingreso. {ex.Message}", ex);
            }
        }

        private static TransactionScope CrearTransaccion()
        {
            TransactionOptions opciones = new TransactionOptions
            {
                IsolationLevel = IsolationLevel.ReadCommitted,
                Timeout = TransactionManager.DefaultTimeout
            };

            return new TransactionScope(TransactionScopeOption.Required, opciones);
        }

        private void ValidarIngreso(Ingreso ingreso)
        {
            if (ingreso == null)
                throw new Exception("El ingreso no puede ser nulo.");

            if (string.IsNullOrWhiteSpace(ingreso.CodigoBarras) ||
                ingreso.CodigoBarras.Length != 6 ||
                !ingreso.CodigoBarras.All(char.IsLetterOrDigit))
                throw new Exception("El código de barras debe tener 6 caracteres alfanuméricos.");

            if (string.IsNullOrWhiteSpace(ingreso.NombreInsumo) ||
                ingreso.NombreInsumo.Trim().Length <= 3)
                throw new Exception("El nombre del insumo debe tener más de 3 caracteres.");

            if (string.IsNullOrWhiteSpace(ingreso.DescripcionInsumo) ||
                ingreso.DescripcionInsumo.Trim().Length <= 5)
                throw new Exception("La descripción debe tener más de 5 caracteres.");

            if (ingreso.Empresa == null || ingreso.Empresa.IdEmpresa <= 0)
                throw new Exception("Debe seleccionar una empresa fabricante válida.");

            if (!empresaDao.Existe(ingreso.Empresa.IdEmpresa))
                throw new Exception("La empresa fabricante seleccionada no existe en la base de datos.");

            if (ingreso.Cantidad <= 0)
                throw new Exception("La cantidad debe ser mayor a cero.");

            if (string.IsNullOrWhiteSpace(ingreso.NombreResponsable) ||
                ingreso.NombreResponsable.Trim().Length <= 4)
                throw new Exception("El nombre del responsable debe tener más de 4 caracteres.");
        }
    }
}
