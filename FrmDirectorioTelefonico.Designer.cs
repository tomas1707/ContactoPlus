namespace ContactosPlus
{
    partial class FrmDirectorioTelefonico
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "FrmDirectorioTelefonico";

            this.lblTitulo = new System.Windows.Forms.Label();

            this.grpDatos = new System.Windows.Forms.GroupBox();

            this.lblId = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();

            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();

            this.lblApellidos = new System.Windows.Forms.Label();
            this.txtApellidos = new System.Windows.Forms.TextBox();

            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();

            this.lblExtension = new System.Windows.Forms.Label();
            this.txtExtension = new System.Windows.Forms.TextBox();

            this.lblCargo = new System.Windows.Forms.Label();
            this.txtCargo = new System.Windows.Forms.TextBox();

            this.lblEmpresa = new System.Windows.Forms.Label();
            this.txtEmpresa = new System.Windows.Forms.TextBox();

            this.lblCorreo = new System.Windows.Forms.Label();
            this.txtCorreo = new System.Windows.Forms.TextBox();

            this.lblObservaciones = new System.Windows.Forms.Label();
            this.txtObservaciones = new System.Windows.Forms.RichTextBox();

            this.chkActivo = new System.Windows.Forms.CheckBox();

            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();

            this.dgvDirectorio = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvDirectorio)).BeginInit();

            this.SuspendLayout();

            // FORM

            this.ClientSize = new System.Drawing.Size(1300, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Directorio Telefónico Empresarial";

            // TITULO

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F,
                System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Text = "Gestión de Directorio Telefónico";

            // GROUPBOX

            this.grpDatos.Location = new System.Drawing.Point(20, 60);
            this.grpDatos.Size = new System.Drawing.Size(1240, 260);
            this.grpDatos.Text = "Datos de Contacto";

            // ID

            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(20, 35);
            this.lblId.Text = "Id";

            this.txtId.Location = new System.Drawing.Point(20, 55);
            this.txtId.Size = new System.Drawing.Size(100, 27);
            this.txtId.ReadOnly = true;

            // NOMBRE

            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(150, 35);
            this.lblNombre.Text = "Nombre";

            this.txtNombre.Location = new System.Drawing.Point(150, 55);
            this.txtNombre.Size = new System.Drawing.Size(250, 27);

            // APELLIDOS

            this.lblApellidos.AutoSize = true;
            this.lblApellidos.Location = new System.Drawing.Point(430, 35);
            this.lblApellidos.Text = "Apellidos";

            this.txtApellidos.Location = new System.Drawing.Point(430, 55);
            this.txtApellidos.Size = new System.Drawing.Size(300, 27);

            // TELEFONO

            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(20, 100);
            this.lblTelefono.Text = "Teléfono";

            this.txtTelefono.Location = new System.Drawing.Point(20, 120);
            this.txtTelefono.Size = new System.Drawing.Size(180, 27);

            // EXTENSION

            this.lblExtension.AutoSize = true;
            this.lblExtension.Location = new System.Drawing.Point(220, 100);
            this.lblExtension.Text = "Extensión";

            this.txtExtension.Location = new System.Drawing.Point(220, 120);
            this.txtExtension.Size = new System.Drawing.Size(100, 27);

            // CARGO

            this.lblCargo.AutoSize = true;
            this.lblCargo.Location = new System.Drawing.Point(350, 100);
            this.lblCargo.Text = "Puesto o Cargo";

            this.txtCargo.Location = new System.Drawing.Point(350, 120);
            this.txtCargo.Size = new System.Drawing.Size(250, 27);

            // EMPRESA

            this.lblEmpresa.AutoSize = true;
            this.lblEmpresa.Location = new System.Drawing.Point(630, 100);
            this.lblEmpresa.Text = "Empresa u Organismo";

            this.txtEmpresa.Location = new System.Drawing.Point(630, 120);
            this.txtEmpresa.Size = new System.Drawing.Size(350, 27);

            // CORREO

            this.lblCorreo.AutoSize = true;
            this.lblCorreo.Location = new System.Drawing.Point(20, 165);
            this.lblCorreo.Text = "Correo Electrónico";

            this.txtCorreo.Location = new System.Drawing.Point(20, 185);
            this.txtCorreo.Size = new System.Drawing.Size(350, 27);

            // OBSERVACIONES

            this.lblObservaciones.AutoSize = true;
            this.lblObservaciones.Location = new System.Drawing.Point(400, 165);
            this.lblObservaciones.Text = "Observaciones";

            this.txtObservaciones.Location =
                new System.Drawing.Point(400, 185);

            this.txtObservaciones.Size =
                new System.Drawing.Size(450, 50);

            // ACTIVO

            this.chkActivo.AutoSize = true;
            this.chkActivo.Checked = true;
            this.chkActivo.Location = new System.Drawing.Point(900, 190);
            this.chkActivo.Text = "Activo";

            // BOTONES

            int topBotones = 340;

            this.btnNuevo.Location = new System.Drawing.Point(20, topBotones);
            this.btnNuevo.Size = new System.Drawing.Size(120, 40);
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);

            this.btnGuardar.Location = new System.Drawing.Point(150, topBotones);
            this.btnGuardar.Size = new System.Drawing.Size(120, 40);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnEditar.Location = new System.Drawing.Point(280, topBotones);
            this.btnEditar.Size = new System.Drawing.Size(120, 40);
            this.btnEditar.Text = "Editar";
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);

            this.btnEliminar.Location = new System.Drawing.Point(410, topBotones);
            this.btnEliminar.Size = new System.Drawing.Size(120, 40);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            this.btnBuscar.Location = new System.Drawing.Point(540, topBotones);
            this.btnBuscar.Size = new System.Drawing.Size(120, 40);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);

            this.btnLimpiar.Location = new System.Drawing.Point(670, topBotones);
            this.btnLimpiar.Size = new System.Drawing.Size(120, 40);
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            // DATAGRIDVIEW

            this.dgvDirectorio.Location =
                new System.Drawing.Point(20, 400);

            this.dgvDirectorio.Size =
                new System.Drawing.Size(1240, 350);

            this.dgvDirectorio.AllowUserToAddRows = false;
            this.dgvDirectorio.AllowUserToDeleteRows = false;

            this.dgvDirectorio.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            this.dgvDirectorio.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // AGREGAR CONTROLES

            this.grpDatos.Controls.Add(this.lblId);
            this.grpDatos.Controls.Add(this.txtId);

            this.grpDatos.Controls.Add(this.lblNombre);
            this.grpDatos.Controls.Add(this.txtNombre);

            this.grpDatos.Controls.Add(this.lblApellidos);
            this.grpDatos.Controls.Add(this.txtApellidos);

            this.grpDatos.Controls.Add(this.lblTelefono);
            this.grpDatos.Controls.Add(this.txtTelefono);

            this.grpDatos.Controls.Add(this.lblExtension);
            this.grpDatos.Controls.Add(this.txtExtension);

            this.grpDatos.Controls.Add(this.lblCargo);
            this.grpDatos.Controls.Add(this.txtCargo);

            this.grpDatos.Controls.Add(this.lblEmpresa);
            this.grpDatos.Controls.Add(this.txtEmpresa);

            this.grpDatos.Controls.Add(this.lblCorreo);
            this.grpDatos.Controls.Add(this.txtCorreo);

            this.grpDatos.Controls.Add(this.lblObservaciones);
            this.grpDatos.Controls.Add(this.txtObservaciones);

            this.grpDatos.Controls.Add(this.chkActivo);

            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.grpDatos);

            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnBuscar);
            this.Controls.Add(this.btnLimpiar);

            this.Controls.Add(this.dgvDirectorio);

            ((System.ComponentModel.ISupportInitialize)
                (this.dgvDirectorio)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;

        private System.Windows.Forms.GroupBox grpDatos;

        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;

        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.TextBox txtApellidos;

        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;

        private System.Windows.Forms.Label lblExtension;
        private System.Windows.Forms.TextBox txtExtension;

        private System.Windows.Forms.Label lblCargo;
        private System.Windows.Forms.TextBox txtCargo;

        private System.Windows.Forms.Label lblEmpresa;
        private System.Windows.Forms.TextBox txtEmpresa;

        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.TextBox txtCorreo;

        private System.Windows.Forms.Label lblObservaciones;
        private System.Windows.Forms.RichTextBox txtObservaciones;

        private System.Windows.Forms.CheckBox chkActivo;

        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiar;

        private System.Windows.Forms.DataGridView dgvDirectorio;
    }
}