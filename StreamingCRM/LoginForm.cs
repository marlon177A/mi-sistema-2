using System;
using System.Windows.Forms;

namespace StreamingCRM
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _auth = new AuthService();

        public LoginForm()
        {
            InitializeComponent();

            // Comodidades
            this.AcceptButton = btnLogin;                     // Enter = Ingresar
            this.StartPosition = FormStartPosition.CenterScreen;

            // Estado inicial: contraseña oculta
            txtPass.UseSystemPasswordChar = true;

            // Asegura que el evento esté enganchado (además del diseñador)
            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged;

            this.Load += LoginForm_Load;
        }

        private void LoginForm_Load(object? sender, EventArgs e)
        {
            // Si el seed dejó 'admin' plano, lo pasa a hash una sola vez
            _auth.EnsureAdminHashed();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var user = txtUser.Text.Trim();
            var pass = txtPass.Text; // no trim a contraseñas, por si acaso

            if (_auth.ValidateLogin(user, pass))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.");
            }
        }

        private void chkMostrar_CheckedChanged(object? sender, EventArgs e)
        {
            bool mostrar = chkMostrar.Checked;

            if (mostrar)
            {
                // Mostrar en claro
                txtPass.UseSystemPasswordChar = false;
                txtPass.PasswordChar = '\0';   // quita cualquier máscara fija
            }
            else
            {
                // Ocultar
                txtPass.PasswordChar = '●';    // opcional (puedes omitir esta línea)
                txtPass.UseSystemPasswordChar = true;
            }

            // Deja el cursor al final
            txtPass.SelectionStart = txtPass.Text.Length;
        }
    }
}
