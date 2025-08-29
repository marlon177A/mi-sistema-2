using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace StreamingCRM
{
    public class UpdateClientForm : Form
    {
        // ====== Estado ======
        private readonly long _clientId;
        private readonly string _nombre;

        // Datos para la lista
        private DataTable _plataformas = new();
        private bool[] _yaTiene = Array.Empty<bool>();

        // ====== Controles ======
        private readonly Label lblTitulo = new()
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 11, FontStyle.Bold)
        };

        private readonly CheckedListBox clbPlataformas = new()
        {
            CheckOnClick = true,
            IntegralHeight = false,
            Dock = DockStyle.Fill,
            HorizontalScrollbar = true
        };

        private readonly DateTimePicker dtpInicio = new() { Format = DateTimePickerFormat.Short, Dock = DockStyle.Left };
        private readonly DateTimePicker dtpVence = new() { Format = DateTimePickerFormat.Short, Dock = DockStyle.Left };

        private readonly Label lblTotal = new()
        {
            AutoSize = true,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };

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

        // ====== Ctor ======
        public UpdateClientForm(long clientId, string nombre)
        {
            _clientId = clientId;
            _nombre = nombre;

            Text = "Añadir plataformas al cliente";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(700, 560);
            KeyPreview = true;

            BuildUi();

            // Eventos
            Load += UpdateClientForm_Load;
            clbPlataformas.ItemCheck += clbPlataformas_ItemCheck;
            btnGuardar.Click += btnGuardar_Click;
            btnCancelar.Click += (_, __) => { DialogResult = DialogResult.Cancel; Close(); };

            // Fechas por defecto + coherencia
            dtpInicio.Value = DateTime.Today;
            dtpVence.Value = DateTime.Today.AddDays(30);
            dtpInicio.ValueChanged += (_, __) =>
            {
                if (dtpVence.Value < dtpInicio.Value)
                    dtpVence.Value = dtpInicio.Value.AddDays(30);
            };

            AcceptButton = btnGuardar;
            CancelButton = btnCancelar;
        }

        // ====== UI por código ======
        private void BuildUi()
        {
            // Tabla principal
            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 7,
                Padding = new Padding(12),
                AutoSize = false,
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));

            grid.RowStyles.Clear();
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 0: Título
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // 1: Plataformas (ocupa el resto)
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 2: Inicio
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 3: Vence
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 4: Total
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 5: (separador opcional)
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // 6: Botones

            // Fila 0 — Título
            grid.Controls.Add(new Label { Text = "Cliente", AutoSize = true }, 0, 0);
            lblTitulo.Text = _nombre;
            grid.Controls.Add(lblTitulo, 1, 0);

            // Fila 1 — Plataformas
            grid.Controls.Add(new Label { Text = "Plataformas", AutoSize = true }, 0, 1);
            grid.Controls.Add(clbPlataformas, 1, 1);

            // Fila 2 — Inicio
            grid.Controls.Add(new Label { Text = "Inicio", AutoSize = true }, 0, 2);
            grid.Controls.Add(dtpInicio, 1, 2);

            // Fila 3 — Vence
            grid.Controls.Add(new Label { Text = "Vence", AutoSize = true }, 0, 3);
            grid.Controls.Add(dtpVence, 1, 3);

            // Fila 4 — Total (solo NUEVAS)
            grid.Controls.Add(new Label { Text = "Total (nuevas)", AutoSize = true }, 0, 4);
            grid.Controls.Add(lblTotal, 1, 4);

            // Fila 6 — Botones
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
            grid.Controls.Add(pnlButtons, 1, 6);

            Controls.Add(grid);
        }

        // ====== Carga ======
        private void UpdateClientForm_Load(object? sender, EventArgs e)
        {
            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();

            // 1) Todas las plataformas con precio
            using (var da = new SQLiteDataAdapter(
                @"SELECT pl.Id, pl.Name, IFNULL(pr.Price, 0) AS Price
                  FROM Platforms pl
                  LEFT JOIN Prices pr ON pr.PlatformId = pl.Id
                  ORDER BY pl.Name;", con))
            {
                _plataformas.Clear();
                da.Fill(_plataformas);
            }

            // 2) Plataformas que YA tiene el cliente
            var ya = new HashSet<long>();
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT DISTINCT a.PlatformId
                    FROM Subscriptions s
                    JOIN Accounts a ON a.Id = s.AccountId
                    WHERE s.ClientId = @cid;";
                cmd.Parameters.AddWithValue("@cid", _clientId);
                using var rd = cmd.ExecuteReader();
                while (rd.Read())
                    ya.Add(rd.GetInt64(0));
            }

            // 3) Llenar lista y marcar existentes (no se permitirán desmarcar)
            clbPlataformas.Items.Clear();
            _yaTiene = new bool[_plataformas.Rows.Count];

            for (int i = 0; i < _plataformas.Rows.Count; i++)
            {
                var r = _plataformas.Rows[i];
                long pid = Convert.ToInt64(r["Id"]);
                decimal price = Convert.ToDecimal(r["Price"]);
                string name = r["Name"]?.ToString() ?? "";

                bool tiene = ya.Contains(pid);
                _yaTiene[i] = tiene;

                string etiqueta = tiene ? $"{name} (ya tiene)" : $"{name} (C${price:0.##})";
                clbPlataformas.Items.Add(etiqueta, tiene);
            }

            ActualizarTotal();
        }

        // Evita desmarcar lo que ya tenía y recalcula total
        private void clbPlataformas_ItemCheck(object? sender, ItemCheckEventArgs e)
        {
            int i = e.Index;
            if (i >= 0 && i < _yaTiene.Length && _yaTiene[i])
            {
                e.NewValue = CheckState.Checked; // mantener marcadas las existentes
                return;
            }
            BeginInvoke((Action)ActualizarTotal);
        }

        private void ActualizarTotal()
        {
            decimal total = 0m;
            for (int i = 0; i < clbPlataformas.Items.Count; i++)
            {
                if (_yaTiene[i]) continue; // solo nuevas
                if (clbPlataformas.GetItemChecked(i))
                    total += Convert.ToDecimal(_plataformas.Rows[i]["Price"]);
            }
            lblTotal.Text = $"C${total:0.##}";
        }

        // ====== Guardar ======
        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            if (dtpVence.Value.Date < dtpInicio.Value.Date)
            {
                MessageBox.Show("La fecha de vencimiento no puede ser menor que la de inicio.");
                return;
            }

            // Debe haber al menos una NUEVA marcada
            bool hayNuevas = false;
            for (int i = 0; i < clbPlataformas.Items.Count; i++)
                if (!_yaTiene[i] && clbPlataformas.GetItemChecked(i))
                    hayNuevas = true;

            if (!hayNuevas)
            {
                MessageBox.Show("Marca al menos una plataforma NUEVA para asignar.");
                return;
            }

            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();
            using var tx = con.BeginTransaction();

            try
            {
                string inicio = dtpInicio.Value.ToString("yyyy-MM-dd");
                string vence = dtpVence.Value.ToString("yyyy-MM-dd");

                for (int i = 0; i < clbPlataformas.Items.Count; i++)
                {
                    if (_yaTiene[i]) continue;                       // ya la tenía
                    if (!clbPlataformas.GetItemChecked(i)) continue; // no marcada

                    int platformId = Convert.ToInt32(_plataformas.Rows[i]["Id"]);
                    string platName = _plataformas.Rows[i]["Name"]?.ToString() ?? "(?)";

                    // 1) Buscar cuenta disponible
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
                            throw new Exception($"No hay cuentas disponibles para {platName}.");
                        accountId = Convert.ToInt64(val);
                    }

                    // 2) Marcar cuenta como asignada
                    using (var upd = con.CreateCommand())
                    {
                        upd.Transaction = tx;
                        upd.CommandText = "UPDATE Accounts SET Status='assigned' WHERE Id=@id;";
                        upd.Parameters.AddWithValue("@id", accountId);
                        upd.ExecuteNonQuery();
                    }

                    // 3) Crear suscripción
                    using (var ins = con.CreateCommand())
                    {
                        ins.Transaction = tx;
                        ins.CommandText = @"INSERT INTO Subscriptions(ClientId, AccountId, StartDate, DueDate)
                                            VALUES(@c,@a,@s,@d);";
                        ins.Parameters.AddWithValue("@c", _clientId);
                        ins.Parameters.AddWithValue("@a", accountId);
                        ins.Parameters.AddWithValue("@s", inicio);
                        ins.Parameters.AddWithValue("@d", vence);
                        ins.ExecuteNonQuery();
                    }
                }

                tx.Commit();
                MessageBox.Show("Plataformas añadidas correctamente.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show("No se pudo asignar: " + ex.Message);
            }
        }
    }
}
