using Entity;
using BLL;
using System.Collections.Generic;

namespace StockMedic
{
    public partial class Form1 : Form
    {

        private List<Ingreso> ingresosPendientes = new List<Ingreso>();
        private IngresoBLL ingresoBLL = new IngresoBLL();

        public Form1()
        {
            InitializeComponent();

            try
            {
                EmpresaBLL empresaBLL = new EmpresaBLL();

                cmbEmpresa.DataSource = empresaBLL.Listar();
                cmbEmpresa.DisplayMember = "Descripcion";
                cmbEmpresa.ValueMember = "IdEmpresa";
                cmbEmpresa.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error al cargar empresas",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbEmpresa.SelectedItem == null)
                {
                    MessageBox.Show("Debe seleccionar una empresa fabricante.");
                    return;
                }

                Ingreso ingreso = new Ingreso();

                ingreso.CodigoBarras = txtCodigoBarras.Text.Trim();
                ingreso.NombreInsumo = txtNombreInsumo.Text.Trim();
                ingreso.DescripcionInsumo = txtDescripcionInsumo.Text.Trim();
                ingreso.Empresa = (Empresa)cmbEmpresa.SelectedItem;
                ingreso.Cantidad = (int)nudCantidad.Value;
                ingreso.NombreResponsable = txtResponsable.Text.Trim();
                ingreso.FechaRegistro = DateTime.Now;

                ingresoBLL.Validar(ingreso);

                ingresosPendientes.Add(ingreso);

                MessageBox.Show("Insumo agregado a la lista en memoria.");

                txtCodigoBarras.Clear();
                txtNombreInsumo.Clear();
                txtDescripcionInsumo.Clear();
                txtResponsable.Clear();

                nudCantidad.Value = 1;
                cmbEmpresa.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {

            try
            {
                if (ingresosPendientes.Count == 0)
                {
                    MessageBox.Show("No hay ingresos pendientes para guardar.");
                    return;
                }

                ingresoBLL.AgregarMasivo(ingresosPendientes);

                ingresosPendientes.Clear();

                MessageBox.Show(
                    "Todos los ingresos se guardaron correctamente.",
                    "Operación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error al guardar ingresos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

        private void btnListar_Click(object sender, EventArgs e)
        {

            try
            {
                dgvIngresos.DataSource = null;

                dgvIngresos.DataSource = ingresoBLL.Listar();

                MessageBox.Show(
                    "Listado de ingresos actualizado correctamente.",
                    "StockMedic",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error al listar ingresos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {

            try
            {
                int idIngreso = (int)nudIdIngreso.Value;
                int nuevaCantidad = (int)nudNuevaCantidad.Value;

                ingresoBLL.ModificarCantidad(idIngreso, nuevaCantidad);

                MessageBox.Show(
                    "Cantidad modificada correctamente.",
                    "StockMedic",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                dgvIngresos.DataSource = null;
                dgvIngresos.DataSource = ingresoBLL.Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error al modificar cantidad",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            try
            {
                int idIngreso = (int)nudIdIngreso.Value;

                DialogResult respuesta = MessageBox.Show(
                    "¿Está seguro de que desea eliminar este ingreso?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    ingresoBLL.Eliminar(idIngreso);

                    MessageBox.Show(
                        "Ingreso eliminado correctamente.",
                        "StockMedic",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    dgvIngresos.DataSource = null;
                    dgvIngresos.DataSource = ingresoBLL.Listar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error al eliminar ingreso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }
    }
}
