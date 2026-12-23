using System;

namespace Entity
{
    public class Ingreso
    {
        public int IdIngreso { get; set; }
        public string CodigoBarras { get; set; } = string.Empty;
        public string NombreInsumo { get; set; } = string.Empty;
        public string DescripcionInsumo { get; set; } = string.Empty;
        public Empresa Empresa { get; set; } = new Empresa();
        public int Cantidad { get; set; }
        public string NombreResponsable { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
    }
}