using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace StreamingCRM
{
    public partial class EditSubscriptionForm : Form
    {
        private long _subscriptionId;
        private long _accountId;
        private int _platformId;

        public EditSubscriptionForm()
        {
            InitializeComponent();
        }

        public EditSubscriptionForm(long subscriptionId) : this()
        {
            _subscriptionId = subscriptionId;
            this.Load += EditSubscriptionForm_Load;
            btnGuardar.Click += btnGuardar_Click;
            btnCancelar.Click += btnCancelar_Click;
            btnQuitar.Click += btnQuitar_Click;

        }

        private void EditSubscriptionForm_Load(object? sender, EventArgs e)
        {
            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();

            string sql = @"
                SELECT 
                    c.Name        AS Cliente,
                    p.Name        AS Plataforma,
                    a.Id          AS AccountId,
                    a.PlatformId  AS PlatformId,
                    a.Email       AS Correo,
                    a.Password    AS Password,
                    a.Profile     AS Perfil,
                    a.Pin         AS PIN,
                    s.StartDate   AS Inicio,
                    s.DueDate     AS Vence
                FROM Subscriptions s
                JOIN Accounts a  ON a.Id = s.AccountId
                JOIN Platforms p ON p.Id = a.PlatformId
                JOIN Clients c   ON c.Id = s.ClientId
                WHERE s.Id = @sid;";

            using var cmd = new SQLiteCommand(sql, con);
            cmd.Parameters.AddWithValue("@sid", _subscriptionId);

            using var rd = cmd.ExecuteReader();
            if (!rd.Read())
            {
                MessageBox.Show("No se encontró la suscripción.");
                DialogResult = DialogResult.Cancel;
                return;
            }

            lblCliente.Text = rd["Cliente"]?.ToString() ?? "";
            lblPlataforma.Text = rd["Plataforma"]?.ToString() ?? "";

            _accountId = Convert.ToInt64(rd["AccountId"]);
            _platformId = Convert.ToInt32(rd["PlatformId"]);

            txtEmail.Text = rd["Correo"]?.ToString() ?? "";
            txtPassword.Text = rd["Password"]?.ToString() ?? "";
            txtProfile.Text = rd["Perfil"]?.ToString() ?? "";
            txtPin.Text = rd["PIN"]?.ToString() ?? "";

            dtpInicio.Value = DateTime.TryParse(rd["Inicio"]?.ToString(), out var di) ? di : DateTime.Today;
            dtpVence.Value = DateTime.TryParse(rd["Vence"]?.ToString(), out var dv) ? dv : DateTime.Today.AddDays(30);
        }

        private void btnGuardar_Click(object? sender, EventArgs e)
        {
            // Validación básica
            if (dtpVence.Value.Date < dtpInicio.Value.Date)
            {
                MessageBox.Show("La fecha de vencimiento no puede ser menor que la de inicio.");
                return;
            }

            var email = txtEmail.Text.Trim();
            var pass = txtPassword.Text.Trim();
            var profile = txtProfile.Text.Trim();
            var pin = string.IsNullOrWhiteSpace(txtPin.Text) ? null : txtPin.Text.Trim();

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(pass) ||
                string.IsNullOrWhiteSpace(profile))
            {
                MessageBox.Show("Correo, Password y Perfil son obligatorios.");
                return;
            }

            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();
            using var tx = con.BeginTransaction();

            try
            {
                // 1) Evitar duplicado: misma plataforma + correo + perfil en OTRA cuenta
                using (var chk = con.CreateCommand())
                {
                    chk.Transaction = tx;
                    chk.CommandText = @"
                        SELECT COUNT(1)
                        FROM Accounts
                        WHERE PlatformId=@pid AND Email=@e AND Profile=@pr AND Id<>@aid;";
                    chk.Parameters.AddWithValue("@pid", _platformId);
                    chk.Parameters.AddWithValue("@e", email);
                    chk.Parameters.AddWithValue("@pr", profile);
                    chk.Parameters.AddWithValue("@aid", _accountId);

                    long existe = (long)(chk.ExecuteScalar() ?? 0);
                    if (existe > 0)
                    {
                        MessageBox.Show("Ya existe otra cuenta con ese CORREO y ese PERFIL en esta plataforma.");
                        tx.Rollback();
                        return;
                    }
                }

                // 2) Actualizar credenciales de la cuenta
                using (var upAcc = con.CreateCommand())
                {
                    upAcc.Transaction = tx;
                    upAcc.CommandText = @"
                        UPDATE Accounts
                           SET Email=@e, Password=@p, Profile=@pr, Pin=@pin
                         WHERE Id=@aid;";
                    upAcc.Parameters.AddWithValue("@e", email);
                    upAcc.Parameters.AddWithValue("@p", pass);
                    upAcc.Parameters.AddWithValue("@pr", profile);
                    upAcc.Parameters.AddWithValue("@pin", (object?)pin ?? DBNull.Value);
                    upAcc.Parameters.AddWithValue("@aid", _accountId);
                    upAcc.ExecuteNonQuery();
                }

                // 3) Actualizar fechas de la suscripción
                using (var upSub = con.CreateCommand())
                {
                    upSub.Transaction = tx;
                    upSub.CommandText = @"
                        UPDATE Subscriptions
                           SET StartDate=@s, DueDate=@d
                         WHERE Id=@sid;";
                    upSub.Parameters.AddWithValue("@s", dtpInicio.Value.ToString("yyyy-MM-dd"));
                    upSub.Parameters.AddWithValue("@d", dtpVence.Value.ToString("yyyy-MM-dd"));
                    upSub.Parameters.AddWithValue("@sid", _subscriptionId);
                    upSub.ExecuteNonQuery();
                }

                tx.Commit();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show("No se pudo guardar: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btnQuitar_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show(
                    "Esto quitará la suscripción de este cliente y liberará la cuenta para volver a usarla.\n\n¿Continuar?",
                    "Quitar suscripción",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using var con = new SQLiteConnection(Db.ConnectionString);
            con.Open();
            using var tx = con.BeginTransaction();

            try
            {
                // 1) Liberar la cuenta
                using (var up = con.CreateCommand())
                {
                    up.Transaction = tx;
                    up.CommandText = "UPDATE Accounts SET Status='available' WHERE Id=@a;";
                    up.Parameters.AddWithValue("@a", _accountId);
                    up.ExecuteNonQuery();
                }

                // 2) Borrar la suscripción
                using (var del = con.CreateCommand())
                {
                    del.Transaction = tx;
                    del.CommandText = "DELETE FROM Subscriptions WHERE Id=@s;";
                    del.Parameters.AddWithValue("@s", _subscriptionId);
                    del.ExecuteNonQuery();
                }

                tx.Commit();

                // Avísale al formulario padre que refresque (opcional)
                this.Tag = "Deleted"; // para que el padre sepa que se quitó
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show("No se pudo quitar la suscripción: " + ex.Message);
            }
        }
    }
}

