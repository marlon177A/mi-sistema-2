namespace StreamingCRM
{
    partial class InventoryForm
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
            cboPlatform = new ComboBox();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            txtProfile = new TextBox();
            txtPin = new TextBox();
            btnAdd = new Button();
            btnDelete = new Button();
            dgvAccounts = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAccounts).BeginInit();
            SuspendLayout();
            // 
            // cboPlatform
            // 
            cboPlatform.FormattingEnabled = true;
            cboPlatform.Location = new Point(12, 37);
            cboPlatform.Name = "cboPlatform";
            cboPlatform.Size = new Size(269, 28);
            cboPlatform.TabIndex = 0;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(287, 38);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(232, 27);
            txtEmail.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(540, 38);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(233, 27);
            txtPassword.TabIndex = 1;
            // 
            // txtProfile
            // 
            txtProfile.Location = new Point(287, 91);
            txtProfile.Name = "txtProfile";
            txtProfile.Size = new Size(232, 27);
            txtProfile.TabIndex = 1;
            // 
            // txtPin
            // 
            txtPin.Location = new Point(540, 91);
            txtPin.Name = "txtPin";
            txtPin.Size = new Size(233, 27);
            txtPin.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(425, 124);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Agregar";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(540, 124);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Eliminar";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // dgvAccounts
            // 
            dgvAccounts.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvAccounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAccounts.Location = new Point(12, 169);
            dgvAccounts.MultiSelect = false;
            dgvAccounts.Name = "dgvAccounts";
            dgvAccounts.ReadOnly = true;
            dgvAccounts.RowHeadersWidth = 51;
            dgvAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAccounts.Size = new Size(776, 269);
            dgvAccounts.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(362, 15);
            label2.Name = "label2";
            label2.Size = new Size(55, 20);
            label2.TabIndex = 5;
            label2.Text = "correo:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(611, 15);
            label3.Name = "label3";
            label3.Size = new Size(83, 20);
            label3.TabIndex = 5;
            label3.Text = "Contraseña";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(611, 68);
            label4.Name = "label4";
            label4.Size = new Size(88, 20);
            label4.TabIndex = 5;
            label4.Text = "pin de Perfil";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(362, 68);
            label5.Name = "label5";
            label5.Size = new Size(82, 20);
            label5.TabIndex = 5;
            label5.Text = "N°de perfil";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(42, 9);
            label6.Name = "label6";
            label6.Size = new Size(89, 20);
            label6.TabIndex = 5;
            label6.Text = "plataformas";
            // 
            // InventoryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(dgvAccounts);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(txtPin);
            Controls.Add(txtProfile);
            Controls.Add(txtPassword);
            Controls.Add(txtEmail);
            Controls.Add(cboPlatform);
            Name = "InventoryForm";
            Text = "InventoryForm";
            ((System.ComponentModel.ISupportInitialize)dgvAccounts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboPlatform;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtProfile;
        private TextBox txtPin;
        private Button btnAdd;
        private Button btnDelete;
        private DataGridView dgvAccounts;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}