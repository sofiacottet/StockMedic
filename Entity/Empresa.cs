namespace Entity
{
    public class Empresa
    {
        public int IdEmpresa { get; set; }
        public string Descripcion { get; set; } = string.Empty;

        public override string ToString() => Descripcion;
    }
}