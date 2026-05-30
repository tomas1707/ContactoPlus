namespace ContactosPlus
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (usuario == "admin" && password == "1234")
            {
                // Crear formulario principal
                FrmDirectorioTelefonico frmPrincipal = new FrmDirectorioTelefonico();

                txtUsuario.Text = ""; //limpiamos el textbox de usuario
                txtPassword.Text = ""; //limpiamos el textobox de contraseña 
                
                this.Hide(); //Ocultamos login

                frmPrincipal.FormClosed += (s, args) =>this.Show();

                frmPrincipal.Show(); //Mostramos formulario principal
               
            }
            else
            {
                MessageBox.Show(
                    "Usuario o contraseña incorrectos",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }


}
