using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace StreamingCRM
{
    public partial class ClientDetailsForm : Form
    {
        private readonly long _clientId;
        private readonly string _nombre;

        public ClientDetailsForm(long clientId, string nombre)
        {
            InitializeComponent(); // mantiene el diseñador
            _clientId = clientId;
            _nombre = nombre;

            // Título provisional hasta leer de BD
            lblTitle.Text = nombre;

            // Asegurar eventos si no quedaron conectados desde el diseñador
            this.Load += ClientDetailsForm_Load;
            dgvDetails.CellDoubleClick += dgvDetails_CellDoubleClick;

            // Ajustes de la grilla para que se vea mejor
            dgvDetails.ReadOnly = true;
            dgvDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetails.MultiSelect = false;
            dgvDetails.AllowUserToAddRows = false;
            dgvDetails.AllowUserToDeleteRows = false;
            dgvDetails.RowHeadersVisible = false;
            dgvDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }

        private void ClientDetailsForm_Load(object? sender, EventArgs e)
        {
            CargarCliente();
            CargarSuscripciones();
        }

        // ============ Datos básicos del cliente ============
        private void CargarCliente()
        {
            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();

            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT Name, Phone, IFNULL(Notes,'') AS Notes FROM Clients WHERE Id=@id;";
            cmd.Parameters.AddWithValue("@id", _clientId);

            using var rd = cmd.ExecuteReader();
            if (rd.Read())
            {
                lblTitle.Text = rd["Name"]?.ToString() ?? _nombre;
                lblPhone.Text = "Teléfono: " + (rd["Phone"]?.ToString() ?? "");
                lblNotes.Text = "Notas: " + (rd["Notes"]?.ToString() ?? "");
            }
            else
            {
                lblTitle.Text = _nombre;
                lblPhone.Text = "Teléfono: -";
                lblNotes.Text = "Notas: -";
            }
        }

        // ============ Suscripciones del cliente ============
        private void CargarSuscripciones()
        {
            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();

            string sql = @"
                SELECT 
                    s.Id       AS SubscriptionId,   -- oculto, para abrir edición
                    p.Name     AS Plataforma,
                    a.Email    AS Correo,
                    a.Password AS Contraseña,
                    a.Profile  AS Perfil,
                    a.Pin      AS PIN,
                    a.Status   AS Estado,
                    s.StartDate AS Inicio,
                    s.DueDate   AS Vence
                FROM Subscriptions s
                JOIN Accounts  a ON a.Id = s.AccountId
                JOIN Platforms p ON p.Id = a.PlatformId
                WHERE s.ClientId = @cid
                ORDER BY p.Name;";

            using var da = new SQLiteDataAdapter(sql, con);
            da.SelectCommand.Parameters.AddWithValue("@cid", _clientId);
            var dt = new DataTable();
            da.Fill(dt);

            dgvDetails.DataSource = dt;

            // Oculta la columna técnica
            if (dgvDetails.Columns["SubscriptionId"] != null)
                dgvDetails.Columns["SubscriptionId"].Visible = false;
        }

        // ============ Doble clic: abrir edición ============
        private void dgvDetails_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvDetails.CurrentRow == null)
                return;

            var cell = dgvDetails.CurrentRow.Cells["SubscriptionId"];
            if (cell == null || cell.Value == null || cell.Value == DBNull.Value)
                return;

            long subscriptionId = Convert.ToInt64(cell.Value);

            using var f = new EditSubscriptionForm(subscriptionId);
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                // Si desde EditSubscriptionForm se borró (Tag="Deleted")
                // igual recargamos toda la lista.
                CargarSuscripciones();
            }
        }
    }
}
