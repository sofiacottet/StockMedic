namespace StockMedic
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblCodigoBarras = new Label();
            txtCodigoBarras = new TextBox();
            lblNombreInsumo = new Label();
            txtNombreInsumo = new TextBox();
            lblDescripcionInsumo = new Label();
            txtDescripcionInsumo = new TextBox();
            lblEmpresa = new Label();
            cmbEmpresa = new ComboBox();
            lblCantidad = new Label();
            nudCantidad = new NumericUpDown();
            lblResponsable = new Label();
            txtResponsable = new TextBox();
            btnAgregar = new Button();
            btnConfirmar = new Button();
            btnListar = new Button();
            dgvIngresos = new DataGridView();
            lblIdIngreso = new Label();
            nudIdIngreso = new NumericUpDown();
            lblNuevaCantidad = new Label();
            nudNuevaCantidad = new NumericUpDown();
            btnModificar = new Button();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvIngresos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudIdIngreso).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudNuevaCantidad).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Microsoft Sans Serif", 8.25F);
            lblTitulo.Location = new Point(334, 39);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(205, 13);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "STOCKMEDIC - GESTIÓN DE INSUMOS";
            // 
            // lblCodigoBarras
            // 
            lblCodigoBarras.AutoSize = true;
            lblCodigoBarras.Location = new Point(53, 89);
            lblCodigoBarras.Name = "lblCodigoBarras";
            lblCodigoBarras.Size = new Size(100, 15);
            lblCodigoBarras.TabIndex = 1;
            lblCodigoBarras.Text = "Código de barras:";
            // 
            // txtCodigoBarras
            // 
            txtCodigoBarras.Location = new Point(185, 86);
            txtCodigoBarras.MaxLength = 6;
            txtCodigoBarras.Name = "txtCodigoBarras";
            txtCodigoBarras.Size = new Size(180, 23);
            txtCodigoBarras.TabIndex = 2;
            // 
            // lblNombreInsumo
            // 
            lblNombreInsumo.AutoSize = true;
            lblNombreInsumo.Location = new Point(50, 124);
            lblNombreInsumo.Name = "lblNombreInsumo";
            lblNombreInsumo.Size = new Size(116, 15);
            lblNombreInsumo.TabIndex = 3;
            lblNombreInsumo.Text = "Nombre del insumo:";
            // 
            // txtNombreInsumo
            // 
            txtNombreInsumo.Location = new Point(185, 121);
            txtNombreInsumo.Name = "txtNombreInsumo";
            txtNombreInsumo.Size = new Size(180, 23);
            txtNombreInsumo.TabIndex = 4;
            // 
            // lblDescripcionInsumo
            // 
            lblDescripcionInsumo.AutoSize = true;
            lblDescripcionInsumo.Location = new Point(32, 166);
            lblDescripcionInsumo.Name = "lblDescripcionInsumo";
            lblDescripcionInsumo.Size = new Size(134, 15);
            lblDescripcionInsumo.TabIndex = 5;
            lblDescripcionInsumo.Text = "Descripción del insumo:";
            // 
            // txtDescripcionInsumo
            // 
            txtDescripcionInsumo.Location = new Point(185, 158);
            txtDescripcionInsumo.Name = "txtDescripcionInsumo";
            txtDescripcionInsumo.Size = new Size(250, 23);
            txtDescripcionInsumo.TabIndex = 6;
            // 
            // lblEmpresa
            // 
            lblEmpresa.AutoSize = true;
            lblEmpresa.Location = new Point(456, 161);
            lblEmpresa.Name = "lblEmpresa";
            lblEmpresa.Size = new Size(111, 15);
            lblEmpresa.TabIndex = 7;
            lblEmpresa.Text = "Empresa fabricante:";
            // 
            // cmbEmpresa
            // 
            cmbEmpresa.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEmpresa.FormattingEnabled = true;
            cmbEmpresa.Location = new Point(607, 153);
            cmbEmpresa.Name = "cmbEmpresa";
            cmbEmpresa.Size = new Size(220, 23);
            cmbEmpresa.TabIndex = 8;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(481, 89);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(58, 15);
            lblCantidad.TabIndex = 9;
            lblCantidad.Text = "Cantidad:";
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(607, 86);
            nudCantidad.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(180, 23);
            nudCantidad.TabIndex = 10;
            nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblResponsable
            // 
            lblResponsable.AutoSize = true;
            lblResponsable.Location = new Point(428, 124);
            lblResponsable.Name = "lblResponsable";
            lblResponsable.Size = new Size(139, 15);
            lblResponsable.TabIndex = 11;
            lblResponsable.Text = "Nombre del responsable:";
            // 
            // txtResponsable
            // 
            txtResponsable.Location = new Point(607, 121);
            txtResponsable.Name = "txtResponsable";
            txtResponsable.Size = new Size(220, 23);
            txtResponsable.TabIndex = 12;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(116, 200);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(160, 40);
            btnAgregar.TabIndex = 13;
            btnAgregar.Text = "Agregar a la lista";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(294, 200);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(170, 40);
            btnConfirmar.TabIndex = 14;
            btnConfirmar.Text = "Confirmar cambios";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnListar
            // 
            btnListar.Location = new Point(518, 200);
            btnListar.Name = "btnListar";
            btnListar.Size = new Size(150, 40);
            btnListar.TabIndex = 15;
            btnListar.Text = "Listar ingresos";
            btnListar.UseVisualStyleBackColor = true;
            btnListar.Click += btnListar_Click;
            // 
            // dgvIngresos
            // 
            dgvIngresos.AllowUserToAddRows = false;
            dgvIngresos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIngresos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIngresos.Location = new Point(12, 265);
            dgvIngresos.MultiSelect = false;
            dgvIngresos.Name = "dgvIngresos";
            dgvIngresos.ReadOnly = true;
            dgvIngresos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIngresos.Size = new Size(1000, 220);
            dgvIngresos.TabIndex = 16;
            // 
            // lblIdIngreso
            // 
            lblIdIngreso.AutoSize = true;
            lblIdIngreso.Location = new Point(98, 515);
            lblIdIngreso.Name = "lblIdIngreso";
            lblIdIngreso.Size = new Size(82, 15);
            lblIdIngreso.TabIndex = 17;
            lblIdIngreso.Text = "ID del ingreso:";
            // 
            // nudIdIngreso
            // 
            nudIdIngreso.Location = new Point(207, 513);
            nudIdIngreso.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudIdIngreso.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudIdIngreso.Name = "nudIdIngreso";
            nudIdIngreso.Size = new Size(120, 23);
            nudIdIngreso.TabIndex = 18;
            nudIdIngreso.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblNuevaCantidad
            // 
            lblNuevaCantidad.AutoSize = true;
            lblNuevaCantidad.Location = new Point(423, 515);
            lblNuevaCantidad.Name = "lblNuevaCantidad";
            lblNuevaCantidad.Size = new Size(93, 15);
            lblNuevaCantidad.TabIndex = 19;
            lblNuevaCantidad.Text = "Nueva cantidad:";
            // 
            // nudNuevaCantidad
            // 
            nudNuevaCantidad.Location = new Point(566, 513);
            nudNuevaCantidad.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudNuevaCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudNuevaCantidad.Name = "nudNuevaCantidad";
            nudNuevaCantidad.Size = new Size(120, 23);
            nudNuevaCantidad.TabIndex = 20;
            nudNuevaCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(207, 555);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(170, 40);
            btnModificar.TabIndex = 21;
            btnModificar.Text = "Modificar cantidad";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(407, 555);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(160, 40);
            btnEliminar.TabIndex = 22;
            btnEliminar.Text = "Eliminar ingreso";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1037, 634);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(nudNuevaCantidad);
            Controls.Add(lblNuevaCantidad);
            Controls.Add(nudIdIngreso);
            Controls.Add(lblIdIngreso);
            Controls.Add(dgvIngresos);
            Controls.Add(btnListar);
            Controls.Add(btnConfirmar);
            Controls.Add(btnAgregar);
            Controls.Add(txtResponsable);
            Controls.Add(lblResponsable);
            Controls.Add(nudCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(cmbEmpresa);
            Controls.Add(lblEmpresa);
            Controls.Add(txtDescripcionInsumo);
            Controls.Add(lblDescripcionInsumo);
            Controls.Add(txtNombreInsumo);
            Controls.Add(lblNombreInsumo);
            Controls.Add(txtCodigoBarras);
            Controls.Add(lblCodigoBarras);
            Controls.Add(lblTitulo);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StockMedic - Gestión de Insumos";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvIngresos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudIdIngreso).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudNuevaCantidad).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblCodigoBarras;
        private TextBox txtCodigoBarras;
        private Label lblNombreInsumo;
        private TextBox txtNombreInsumo;
        private Label lblDescripcionInsumo;
        private TextBox txtDescripcionInsumo;
        private Label lblEmpresa;
        private ComboBox cmbEmpresa;
        private Label lblCantidad;
        private NumericUpDown nudCantidad;
        private Label lblResponsable;
        private TextBox txtResponsable;
        private Button btnAgregar;
        private Button btnConfirmar;
        private Button btnListar;
        private DataGridView dgvIngresos;
        private Label lblIdIngreso;
        private NumericUpDown nudIdIngreso;
        private Label lblNuevaCantidad;
        private NumericUpDown nudNuevaCantidad;
        private Button btnModificar;
        private Button btnEliminar;
    }
}
