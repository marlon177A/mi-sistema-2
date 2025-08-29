using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace StreamingCRM
{
    public partial class AddClientForm : Form
    {
        // Campos de la UI
        private readonly TextBox txtNombre = new() { Dock = DockStyle.Fill };
        private readonly TextBox txtTelefono = new() { Dock = DockStyle.Fill };
        private readonly TextBox txtNotas = new() { Multiline = true, Height = 60, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill };

        private readonly CheckedListBox clbPlataformas = new()
        {
            CheckOnClick = true,
            IntegralHeight = false,     // permite altura arbitraria
            Dock = DockStyle.Fill,      // se estira en su celda
            HorizontalScrollbar = true
        };

        private readonly DateTimePicker dtpInicio = new() { Format = DateTimePickerFormat.Short, Dock = DockStyle.Left };
        private readonly DateTimePicker dtpVence = new() { Format = DateTimePickerFormat.Short, Dock = DockStyle.Left };

        private readonly Label lblTotal = new() { AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

        private readonly Button btnGuardar = new()
        {
            Text = "Guardar",
            AutoSize = true,
            MinimumSize = new Size(110, 36),
            Padding = new Padding(10, 6, 10, 6),
            Margin = new Padding(8, 6, 0, 6)
        };

        private readonly Button btnCancelar = new()
        {
            Text = "Cancelar",
            AutoSize = true,
            MinimumSize = new Size(110, 36),
            Padding = new Padding(10, 6, 10, 6),
            Margin = new Padding(8, 6, 0, 6)
        };

        private DataTable _plataformas = new();

        public AddClientForm()
        {
            InitializeComponent();

            Text = "Añadir cliente";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(700, 600);
            KeyPreview = true;

            // Layout
            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 8,
                Padding = new Padding(12),
                AutoSize = false,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize
            };

            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));

            grid.RowStyles.Clear();
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 0 Nombre
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 1 Teléfono
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 2 Notas
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // 3 Plataformas (ocupa el resto)
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 4 Inicio
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 5 Vence
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 6 Total
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 7 Botones

            grid.Controls.Add(new Label { Text = "Nombre", AutoSize = true }, 0, 0);
            grid.Controls.Add(txtNombre, 1, 0);

            grid.Controls.Add(new Label { Text = "Teléfono", AutoSize = true }, 0, 1);
            grid.Controls.Add(txtTelefono, 1, 1);

            grid.Controls.Add(new Label { Text = "Notas", AutoSize = true }, 0, 2);
            grid.Controls.Add(txtNotas, 1, 2);

            grid.Controls.Add(new Label { Text = "Plataformas", AutoSize = true }, 0, 3);
            grid.Controls.Add(clbPlataformas, 1, 3);

            grid.Controls.Add(new Label { Text = "Inicio", AutoSize = true }, 0, 4);
            grid.Controls.Add(dtpInicio, 1, 4);

            grid.Controls.Add(new Label { Text = "Vence", AutoSize = true }, 0, 5);
            grid.Controls.Add(dtpVence, 1, 5);

            grid.Controls.Add(new Label { Text = "Total", AutoSize = true }, 0, 6);
            grid.Controls.Add(lblTotal, 1, 6);

            var pnlButtons = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.RightToLeft,
                Dock = DockStyle.Fill,
                AutoSize = true,
                WrapContents = false,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };
            pnlButtons.Controls.Add(btnGuardar);
            pnlButtons.Controls.Add(btnCancelar);
            grid.Controls.Add(pnlButtons, 1, 7);

            Controls.Add(grid);

            // Eventos
            Load += AddClientForm_Load;
            btnGuardar.Click += btnGuardar_Click;
            btnCancelar.Click += (_, __) => DialogResult = DialogResult.Cancel;
            clbPlataformas.ItemCheck += (_, __) => BeginInvoke((Action)ActualizarTotal);

            dtpInicio.ValueChanged += (_, __) =>
            {
                if (dtpVence.Value < dtpInicio.Value)
                    dtpVence.Value = dtpInicio.Value.AddDays(30);
            };
        }

        private void AddClientForm_Load(object? sender, EventArgs e)
        {
            dtpInicio.Value = DateTime.Today;
            dtpVence.Value = DateTime.Today.AddDays(30);

            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();

            using var da = new SQLiteDataAdapter(
                @"SELECT pl.Id, pl.Name, IFNULL(pr.Price, 0) AS Price
                  FROM Platforms pl
                  LEFT JOIN Prices pr ON pr.PlatformId = pl.Id
                  ORDER BY pl.Name", con);

            _plataformas.Clear();
            da.Fill(_plataformas);

            clbPlataformas.Items.Clear();
            foreach (DataRow r in _plataformas.Rows)
                clbPlataformas.Items.Add($"{r["Name"]} (${Convert.ToDecimal(r["Price"]):0.00})");

            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            decimal total = 0m;
            for (int i = 0; i < clbPlataformas.Items.Count; i++)
                if (clbPlataformas.GetItemChecked(i))
                    total += Convert.ToDecimal(_plataformas.Rows[i]["Price"]);
            lblTotal.Text = $"${total:0.00}";
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Nombre y Teléfono son obligatorios.");
                return;
            }
            if (clbPlataformas.CheckedItems.Count == 0)
            {
                MessageBox.Show("Selecciona al menos una plataforma.");
                return;
            }
            if (dtpVence.Value.Date < dtpInicio.Value.Date)
            {
                MessageBox.Show("La fecha de vencimiento no puede ser menor que la de inicio.");
                return;
            }

            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();
            using var tx = con.BeginTransaction();

            try
            {
                // 1) Cliente
                long clientId;
                using (var cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"INSERT INTO Clients(Name, Phone, Notes)
                                        VALUES(@n,@p,@no);
                                        SELECT last_insert_rowid();";
                    cmd.Parameters.AddWithValue("@n", txtNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtTelefono.Text.Trim());
                    cmd.Parameters.AddWithValue("@no", string.IsNullOrWhiteSpace(txtNotas.Text) ? (object)DBNull.Value : txtNotas.Text.Trim());
                    clientId = (long)(cmd.ExecuteScalar() ?? 0);
                }

                // 2) Asignaciones
                string inicio = dtpInicio.Value.ToString("yyyy-MM-dd");
                string vence = dtpVence.Value.ToString("yyyy-MM-dd");

                for (int i = 0; i < clbPlataformas.Items.Count; i++)
                {
                    if (!clbPlataformas.GetItemChecked(i)) continue;

                    int platformId = Convert.ToInt32(_plataformas.Rows[i]["Id"]);

                    // Cuenta disponible
                    long accountId;
                    using (var find = con.CreateCommand())
                    {
                        find.Transaction = tx;
                        find.CommandText = @"SELECT Id FROM Accounts
                                             WHERE PlatformId=@pid AND Status='available'
                                             LIMIT 1;";
                        find.Parameters.AddWithValue("@pid", platformId);
                        var val = find.ExecuteScalar();
                        if (val == null)
                            throw new Exception($"No hay cuentas disponibles para {_plataformas.Rows[i]["Name"]}.");
                        accountId = (long)val;
                    }

                    // Marcar asignada
                    using (var upd = con.CreateCommand())
                    {
                        upd.Transaction = tx;
                        upd.CommandText = "UPDATE Accounts SET Status='assigned' WHERE Id=@id;";
                        upd.Parameters.AddWithValue("@id", accountId);
                        upd.ExecuteNonQuery();
                    }

                    // Suscripción
                    using (var ins = con.CreateCommand())
                    {
                        ins.Transaction = tx;
                        ins.CommandText = @"INSERT INTO Subscriptions(ClientId, AccountId, StartDate, DueDate)
                                            VALUES(@c,@a,@s,@d);";
                        ins.Parameters.AddWithValue("@c", clientId);
                        ins.Parameters.AddWithValue("@a", accountId);
                        ins.Parameters.AddWithValue("@s", inicio);
                        ins.Parameters.AddWithValue("@d", vence);
                        ins.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                MessageBox.Show("Cliente guardado y cuentas asignadas.");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show("No se pudo guardar: " + ex.Message);
            }
        }
    }
}
