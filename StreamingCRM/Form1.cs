using System;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace StreamingCRM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            btnEdit.Click += btnEdit_Click;
            this.Load += Form1_Load;   // carga inicial de datos
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            MessageBox.Show($"Base de datos lista en:\n{Db.DbPath}", "OK");
            CargarClientes();
        }

        // Muestra TODO por suscripción (una fila por plataforma asignada)
        private void CargarClientes()
        {
            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();

            string sql = @"
                SELECT 
                    c.Id         AS ClientId,
                    c.Name       AS Nombre,
                    c.Phone      AS Telefono,
                    p.Name       AS Plataforma,
                    a.Email      AS Correo,
                    a.Password   AS Contraseña,
                    a.Profile    AS Perfil,
                    a.Pin        AS PIN,
                    a.Status     AS Estado,
                    s.StartDate  AS Inicio,
                    s.DueDate    AS Vence,
                    s.Id         AS SubscriptionId
                FROM Clients c
                LEFT JOIN Subscriptions s ON s.ClientId = c.Id
                LEFT JOIN Accounts a      ON a.Id = s.AccountId
                LEFT JOIN Platforms p     ON p.Id = a.PlatformId
                ORDER BY c.Name, p.Name;";

            using var da = new SQLiteDataAdapter(sql, con);
            var dt = new DataTable();
            da.Fill(dt);

            dgvClientes.DataSource = dt;

            // Ocultar columnas técnicas
            foreach (var name in new[] { "ClientId", "SubscriptionId" })
            {
                var col = dgvClientes.Columns[name];
                if (col != null) col.Visible = false;
            }
        }

        // Semáforo de vencimiento en la columna "Vence"
        private void dgvClientes_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvClientes.Columns[e.ColumnIndex].Name != "Vence") return;
            if (e.Value == null || e.Value == DBNull.Value) return;

            if (DateTime.TryParse(e.Value.ToString(), out var due))
            {
                double days = (due.Date - DateTime.Today).TotalDays;
                if (days < 0)
                {
                    e.CellStyle.BackColor = Color.Firebrick;
                    e.CellStyle.ForeColor = Color.White;
                }
                else if (days <= 7)
                {
                    e.CellStyle.BackColor = Color.Gold;
                }
                else
                {
                    e.CellStyle.BackColor = Color.PaleGreen;
                }
            }
        }

        // Abrir Inventario
        private void BtnInventory_Click(object? sender, EventArgs e)
        {
            using var f = new InventoryForm();
            f.ShowDialog(this);
            CargarClientes();
        }

        // Añadir cliente
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            using var f = new AddClientForm();
            if (f.ShowDialog(this) == DialogResult.OK)
                CargarClientes();
        }

        // Eliminar cliente (libera cuentas y borra cliente + subs)
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;

            var idCell = dgvClientes.CurrentRow.Cells["ClientId"]?.Value;
            if (idCell == null) return;
            long clientId = Convert.ToInt64(idCell);

            if (MessageBox.Show("¿Dar de baja al cliente y liberar sus cuentas?",
                                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();
            using var tx = con.BeginTransaction();
            try
            {
                // Liberar cuentas
                using (var cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        UPDATE Accounts
                           SET Status='available'
                         WHERE Id IN (SELECT AccountId FROM Subscriptions WHERE ClientId=@cid);";
                    cmd.Parameters.AddWithValue("@cid", clientId);
                    cmd.ExecuteNonQuery();
                }

                // Borrar suscripciones
                using (var cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "DELETE FROM Subscriptions WHERE ClientId=@cid;";
                    cmd.Parameters.AddWithValue("@cid", clientId);
                    cmd.ExecuteNonQuery();
                }

                // Borrar cliente
                using (var cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "DELETE FROM Clients WHERE Id=@cid;";
                    cmd.Parameters.AddWithValue("@cid", clientId);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                CargarClientes();
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show("No se pudo eliminar: " + ex.Message);
            }
        }

        // WhatsApp
        private void btnWhats_Click(object? sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;

            string nombre = dgvClientes.CurrentRow.Cells["Nombre"]?.Value?.ToString() ?? "";
            string telefono = dgvClientes.CurrentRow.Cells["Telefono"]?.Value?.ToString() ?? "";
            string vence = dgvClientes.CurrentRow.Cells["Vence"]?.Value?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(telefono))
            {
                MessageBox.Show("El cliente no tiene teléfono.");
                return;
            }

            string texto = Uri.EscapeDataString($"Hola {nombre}, tu servicio vence el {vence}. ¿Deseas renovarlo?");
            string url = $"https://wa.me/{telefono}?text={texto}";
            Process.Start(new ProcessStartInfo { FileName = url, UseShellExecute = true });
        }

        // Doble clic: si luego quieres abrir una ventana de Detalles
        private void dgvClientes_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvClientes.Rows[e.RowIndex];
            var idObj = row.Cells["ClientId"]?.Value;
            if (idObj == null) return;

            long clientId = Convert.ToInt64(idObj);
            string nombre = row.Cells["Nombre"]?.Value?.ToString() ?? "";

            using var f = new ClientDetailsForm(clientId, nombre);
            f.ShowDialog(this);
        }

        private void btnEdit_Click(object? sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una fila de la tabla.");
                return;
            }

            // ¿La columna existe en la grilla?
            if (!dgvClientes.Columns.Contains("SubscriptionId"))
            {
                MessageBox.Show("No encuentro la columna SubscriptionId. Revisa CargarClientes().");
                return;
            }

            var subIdObj = dgvClientes.CurrentRow.Cells["SubscriptionId"].Value;

            if (subIdObj == null || subIdObj == DBNull.Value)
            {
                MessageBox.Show("Esa fila no tiene suscripción (elige una con plataforma).");
                return;
            }

            long subscriptionId = Convert.ToInt64(subIdObj);

            using var f = new EditSubscriptionForm(subscriptionId);
            if (f.ShowDialog(this) == DialogResult.OK)
                CargarClientes();
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null) return;

            long clientId = 0;

            // OJO: ajusta estos nombres si en tu grilla están con acentos distintos
            string nombre = dgvClientes.CurrentRow.Cells["Nombre"]?.Value?.ToString() ?? "";
            string telefono = dgvClientes.CurrentRow.Cells["Telefono"]?.Value?.ToString() ?? "";

            // 1) Intentar leer la columna "Id" si existe en la grilla
            if (dgvClientes.Columns.Contains("Id"))
            {
                var idObj = dgvClientes.CurrentRow.Cells["Id"]?.Value;
                if (idObj != null && idObj != DBNull.Value)
                    clientId = Convert.ToInt64(idObj);
            }

            // 2) Si no está la columna "Id", obtenerlo desde la BD por nombre+teléfono
            if (clientId == 0)
            {
                using var con = new SQLiteConnection(Db.ConnectionString);
                con.Open();
                using var cmd = con.CreateCommand();
                cmd.CommandText = "SELECT Id FROM Clients WHERE Name=@n AND Phone=@p LIMIT 1;";
                cmd.Parameters.AddWithValue("@n", nombre);
                cmd.Parameters.AddWithValue("@p", telefono);
                var val = cmd.ExecuteScalar();

                if (val == null || val == DBNull.Value)
                {
                    MessageBox.Show("No pude encontrar el Id del cliente seleccionado.");
                    return;
                }

                clientId = Convert.ToInt64(val);
            }

            using (var f = new UpdateClientForm(clientId, nombre))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    CargarClientes();   // refresca grilla
            }
        }


    }
}
