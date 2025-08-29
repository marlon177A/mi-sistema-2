using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace StreamingCRM
{
    public partial class InventoryForm : Form
    {
        private DataTable _platforms = new();

        public InventoryForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            this.Load += InventoryForm_Load;
            btnAdd.Click += btnAdd_Click;
            btnDelete.Click += btnDelete_Click;
        }

        private void InventoryForm_Load(object? sender, EventArgs e)
        {
            CargarPlataformas();
            CargarCuentas();
        }

        private void CargarPlataformas()
        {
            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();
            using var da = new SQLiteDataAdapter("SELECT Id, Name FROM Platforms ORDER BY Name", con);
            _platforms.Clear();
            da.Fill(_platforms);
            cboPlatform.DisplayMember = "Name";
            cboPlatform.ValueMember = "Id";
            cboPlatform.DataSource = _platforms;
        }

        private void CargarCuentas()
        {
            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();
            string sql = @"
                SELECT a.Id,
                       p.Name   AS Plataforma,
                       a.Email,
                       a.Profile,
                       a.Pin,
                       a.Status
                FROM Accounts a
                JOIN Platforms p ON p.Id = a.PlatformId
                ORDER BY p.Name, a.Email;";
            using var da = new SQLiteDataAdapter(sql, con);
            var dt = new DataTable();
            da.Fill(dt);
            dgvAccounts.DataSource = dt;
            if (dgvAccounts.Columns["Id"] != null)
                dgvAccounts.Columns["Id"].Visible = false;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (cboPlatform.SelectedValue is null)
            {
                MessageBox.Show("Selecciona una plataforma.");
                return;
            }
            int platformId = Convert.ToInt32(cboPlatform.SelectedValue);

            if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtProfile.Text))
            {
                MessageBox.Show("Email, Password y Profile son obligatorios.");
                return;
            }

            try
            {
                using var con = new SQLiteConnection(Db.ConnectionString);
                con.Open();

                using var cmd = con.CreateCommand();
                cmd.CommandText = @"
            INSERT INTO Accounts(PlatformId, Email, Password, Profile, Pin, Status)
            VALUES(@pid, @e, @p, @pr, @pin, 'available');";
                cmd.Parameters.AddWithValue("@pid", platformId);
                cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@p", txtPassword.Text.Trim());
                cmd.Parameters.AddWithValue("@pr", txtProfile.Text.Trim());
                cmd.Parameters.AddWithValue("@pin", string.IsNullOrWhiteSpace(txtPin.Text) ? (object)DBNull.Value : txtPin.Text.Trim());

                cmd.ExecuteNonQuery();
                Limpiar();
                CargarCuentas();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show("No se pudo agregar (¿email duplicado en misma plataforma?).\n" + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error: " + ex.Message);
            }
        }


        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvAccounts.CurrentRow == null)
                return;

            var row = dgvAccounts.CurrentRow;
            var idObj = row.Cells["Id"].Value;
            var status = row.Cells["Status"]?.Value?.ToString() ?? "";

            if (idObj == null) return;
            long id = Convert.ToInt64(idObj);

            if (status.Equals("assigned", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("No puedes eliminar una cuenta asignada.");
                return;
            }

            if (MessageBox.Show("¿Eliminar cuenta seleccionada?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM Accounts WHERE Id=@id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            CargarCuentas();
        }

        private void Limpiar()
        {
            txtEmail.Clear();
            txtPassword.Clear();
            txtProfile.Clear();
            txtPin.Clear();
            txtEmail.Focus();
        }
    }
}
