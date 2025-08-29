#nullable disable
namespace StreamingCRM
{
    partial class EditSubscriptionForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dtpVence = new DateTimePicker();
            dtpInicio = new DateTimePicker();
            flowPerfilPin = new FlowLayoutPanel();
            label3 = new Label();
            txtProfile = new TextBox();
            label5 = new Label();
            txtPin = new TextBox();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            label12 = new Label();
            label10 = new Label();
            label8 = new Label();
            label6 = new Label();
            label4 = new Label();
            lblPlataforma = new Label();
            label2 = new Label();
            lblCliente = new Label();
            label1 = new Label();
            table = new TableLayoutPanel();
            flowButtons = new FlowLayoutPanel();
            btnGuardar = new Button();
            btnCancelar = new Button();
            btnQuitar = new Button();
            flowPerfilPin.SuspendLayout();
            table.SuspendLayout();
            flowButtons.SuspendLayout();
            SuspendLayout();
            // 
            // dtpVence
            // 
            dtpVence.Format = DateTimePickerFormat.Short;
            dtpVence.Location = new Point(227, 358);
            dtpVence.Name = "dtpVence";
            dtpVence.Size = new Size(250, 27);
            dtpVence.TabIndex = 17;
            // 
            // dtpInicio
            // 
            dtpInicio.Format = DateTimePickerFormat.Short;
            dtpInicio.Location = new Point(227, 299);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(250, 27);
            dtpInicio.TabIndex = 16;
            // 
            // flowPerfilPin
            // 
            flowPerfilPin.AutoSize = true;
            flowPerfilPin.Controls.Add(label3);
            flowPerfilPin.Controls.Add(txtProfile);
            flowPerfilPin.Controls.Add(label5);
            flowPerfilPin.Controls.Add(txtPin);
            flowPerfilPin.Dock = DockStyle.Fill;
            flowPerfilPin.Location = new Point(227, 240);
            flowPerfilPin.Name = "flowPerfilPin";
            flowPerfilPin.Size = new Size(409, 52);
            flowPerfilPin.TabIndex = 15;
            flowPerfilPin.WrapContents = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 0);
            label3.Name = "label3";
            label3.Size = new Size(42, 20);
            label3.TabIndex = 0;
            label3.Text = "Perfil";
            // 
            // txtProfile
            // 
            txtProfile.Location = new Point(51, 3);
            txtProfile.Name = "txtProfile";
            txtProfile.Size = new Size(80, 27);
            txtProfile.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(137, 0);
            label5.Name = "label5";
            label5.Size = new Size(32, 20);
            label5.TabIndex = 2;
            label5.Text = "PIN";
            // 
            // txtPin
            // 
            txtPin.Dock = DockStyle.Fill;
            txtPin.Location = new Point(175, 3);
            txtPin.Name = "txtPin";
            txtPin.Size = new Size(80, 27);
            txtPin.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.Location = new Point(227, 181);
            txtPassword.Name = "txtPassword";
            txtPassword.RightToLeft = RightToLeft.No;
            txtPassword.Size = new Size(409, 27);
            txtPassword.TabIndex = 14;
            // 
            // txtEmail
            // 
            txtEmail.Dock = DockStyle.Fill;
            txtEmail.Location = new Point(227, 122);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(409, 27);
            txtEmail.TabIndex = 13;
            txtEmail.TextAlign = HorizontalAlignment.Center;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Dock = DockStyle.Fill;
            label12.Location = new Point(4, 355);
            label12.Name = "label12";
            label12.Size = new Size(216, 58);
            label12.TabIndex = 12;
            label12.Text = "Vence:";
            label12.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Dock = DockStyle.Fill;
            label10.Location = new Point(4, 296);
            label10.Name = "label10";
            label10.Size = new Size(216, 58);
            label10.TabIndex = 10;
            label10.Text = "Inicio:";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Dock = DockStyle.Fill;
            label8.Location = new Point(4, 237);
            label8.Name = "label8";
            label8.Size = new Size(216, 58);
            label8.TabIndex = 8;
            label8.Text = "Perfil / PIN:";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Dock = DockStyle.Fill;
            label6.Location = new Point(4, 178);
            label6.Name = "label6";
            label6.Size = new Size(216, 58);
            label6.TabIndex = 6;
            label6.Text = "Password:";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Dock = DockStyle.Fill;
            label4.Location = new Point(4, 119);
            label4.Name = "label4";
            label4.Size = new Size(216, 58);
            label4.TabIndex = 4;
            label4.Text = "Correo:";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPlataforma
            // 
            lblPlataforma.AutoSize = true;
            lblPlataforma.Dock = DockStyle.Fill;
            lblPlataforma.Location = new Point(227, 60);
            lblPlataforma.Name = "lblPlataforma";
            lblPlataforma.Size = new Size(409, 58);
            lblPlataforma.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Fill;
            label2.Location = new Point(4, 60);
            label2.Name = "label2";
            label2.Size = new Size(216, 58);
            label2.TabIndex = 2;
            label2.Text = "Plataforma:";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Dock = DockStyle.Fill;
            lblCliente.Location = new Point(227, 1);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(409, 58);
            lblCliente.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(4, 1);
            label1.Name = "label1";
            label1.Size = new Size(216, 58);
            label1.TabIndex = 0;
            label1.Text = "Cliente:";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // table
            // 
            table.AllowDrop = true;
            table.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            table.ColumnCount = 2;
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            table.Controls.Add(label1, 0, 0);
            table.Controls.Add(lblCliente, 1, 0);
            table.Controls.Add(label2, 0, 1);
            table.Controls.Add(lblPlataforma, 1, 1);
            table.Controls.Add(label4, 0, 2);
            table.Controls.Add(label6, 0, 3);
            table.Controls.Add(label8, 0, 4);
            table.Controls.Add(label10, 0, 5);
            table.Controls.Add(label12, 0, 6);
            table.Controls.Add(txtEmail, 1, 2);
            table.Controls.Add(txtPassword, 1, 3);
            table.Controls.Add(flowPerfilPin, 1, 4);
            table.Controls.Add(dtpVence, 1, 6);
            table.Controls.Add(flowButtons, 1, 7);
            table.Controls.Add(dtpInicio, 1, 5);
            table.Dock = DockStyle.Fill;
            table.Location = new Point(0, 0);
            table.Name = "table";
            table.RowCount = 8;
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 12.5F));
            table.Size = new Size(640, 480);
            table.TabIndex = 0;
            // 
            // flowButtons
            // 
            flowButtons.Controls.Add(btnGuardar);
            flowButtons.Controls.Add(btnCancelar);
            flowButtons.Controls.Add(btnQuitar);
            flowButtons.Location = new Point(227, 417);
            flowButtons.Name = "flowButtons";
            flowButtons.Size = new Size(359, 59);
            flowButtons.TabIndex = 18;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(3, 3);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(103, 3);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnQuitar
            // 
            btnQuitar.AutoSize = true;
            btnQuitar.Location = new Point(203, 3);
            btnQuitar.Name = "btnQuitar";
            btnQuitar.Size = new Size(137, 30);
            btnQuitar.TabIndex = 20;
            btnQuitar.Text = "Quitar suscripción";
            btnQuitar.UseVisualStyleBackColor = true;
            btnQuitar.Click += btnQuitar_Click;
            // 
            // EditSubscriptionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 480);
            Controls.Add(table);
            Margin = new Padding(3, 4, 3, 4);
            Name = "EditSubscriptionForm";
            Text = "Editar suscripción";
            Load += EditSubscriptionForm_Load;
            flowPerfilPin.ResumeLayout(false);
            flowPerfilPin.PerformLayout();
            table.ResumeLayout(false);
            table.PerformLayout();
            flowButtons.ResumeLayout(false);
            flowButtons.PerformLayout();
            ResumeLayout(false);
        }
        private DateTimePicker dtpVence;
        private DateTimePicker dtpInicio;
        private FlowLayoutPanel flowPerfilPin;
        private Label label3;
        private TextBox txtProfile;
        private Label label5;
        private TextBox txtPin;
        private TextBox txtPassword;
        private TextBox txtEmail;
        private Label label12;
        private Label label10;
        private Label label8;
        private Label label6;
        private Label label4;
        private Label lblPlataforma;
        private Label label2;
        private Label lblCliente;
        private Label label1;
        private TableLayoutPanel table;
        private FlowLayoutPanel flowButtons;
        private Button btnGuardar;
        private Button btnCancelar;
        private Button btnQuitar;
    }
}
