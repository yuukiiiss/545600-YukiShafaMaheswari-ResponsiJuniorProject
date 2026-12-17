namespace ResponsiJunpro2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblNama = new Label();
            lblProyek = new Label();
            lblStatus = new Label();
            lblFitur = new Label();
            lblBug = new Label();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            txtNama = new TextBox();
            txtProyek = new TextBox();
            txtStatus = new TextBox();
            dgvDeveloper = new DataGridView();
            txtFitur = new TextBox();
            txtBug = new TextBox();
            btnLoadData = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDeveloper).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(198, 43);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(247, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = " DEVELOPER TEAM PERFORMANCE TRACKER";
            lblTitle.Click += label1_Click;
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Location = new Point(56, 127);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(98, 15);
            lblNama.TabIndex = 1;
            lblNama.Text = "Nama Developer:";
            lblNama.Click += label1_Click_1;
            // 
            // lblProyek
            // 
            lblProyek.AutoSize = true;
            lblProyek.Location = new Point(56, 166);
            lblProyek.Name = "lblProyek";
            lblProyek.Size = new Size(72, 15);
            lblProyek.TabIndex = 2;
            lblProyek.Text = "Pilih Proyek:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(56, 210);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(86, 15);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "Status Kontrak:";
            // 
            // lblFitur
            // 
            lblFitur.AutoSize = true;
            lblFitur.Location = new Point(56, 298);
            lblFitur.Name = "lblFitur";
            lblFitur.Size = new Size(72, 15);
            lblFitur.TabIndex = 4;
            lblFitur.Text = "Fitur Selesai:";
            // 
            // lblBug
            // 
            lblBug.AutoSize = true;
            lblBug.Location = new Point(56, 340);
            lblBug.Name = "lblBug";
            lblBug.Size = new Size(72, 15);
            lblBug.TabIndex = 5;
            lblBug.Text = "Jumlah Bug:";
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(56, 401);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(75, 23);
            btnInsert.TabIndex = 6;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(238, 401);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 23);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(409, 401);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 23);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // txtNama
            // 
            txtNama.Location = new Point(213, 124);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(100, 23);
            txtNama.TabIndex = 9;
            // 
            // txtProyek
            // 
            txtProyek.Location = new Point(213, 166);
            txtProyek.Name = "txtProyek";
            txtProyek.Size = new Size(100, 23);
            txtProyek.TabIndex = 10;
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(213, 210);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(100, 23);
            txtStatus.TabIndex = 11;
            // 
            // dgvDeveloper
            // 
            dgvDeveloper.AllowUserToAddRows = false;
            dgvDeveloper.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDeveloper.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDeveloper.Location = new Point(56, 444);
            dgvDeveloper.MultiSelect = false;
            dgvDeveloper.Name = "dgvDeveloper";
            dgvDeveloper.ReadOnly = true;
            dgvDeveloper.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDeveloper.Size = new Size(439, 150);
            dgvDeveloper.TabIndex = 12;
            // 
            // txtFitur
            // 
            txtFitur.Location = new Point(213, 290);
            txtFitur.Name = "txtFitur";
            txtFitur.Size = new Size(100, 23);
            txtFitur.TabIndex = 13;
            // 
            // txtBug
            // 
            txtBug.Location = new Point(213, 340);
            txtBug.Name = "txtBug";
            txtBug.Size = new Size(100, 23);
            txtBug.TabIndex = 14;
            // 
            // btnLoadData
            // 
            btnLoadData.Location = new Point(554, 401);
            btnLoadData.Name = "btnLoadData";
            btnLoadData.Size = new Size(75, 23);
            btnLoadData.TabIndex = 15;
            btnLoadData.Text = "Load Data";
            btnLoadData.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(664, 606);
            Controls.Add(btnLoadData);
            Controls.Add(txtBug);
            Controls.Add(txtFitur);
            Controls.Add(dgvDeveloper);
            Controls.Add(txtStatus);
            Controls.Add(txtProyek);
            Controls.Add(txtNama);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(lblBug);
            Controls.Add(lblFitur);
            Controls.Add(lblStatus);
            Controls.Add(lblProyek);
            Controls.Add(lblNama);
            Controls.Add(lblTitle);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvDeveloper).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblNama;
        private Label lblProyek;
        private Label lblStatus;
        private Label lblFitur;
        private Label lblBug;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox txtNama;
        private TextBox txtProyek;
        private TextBox txtStatus;
        private DataGridView dgvDeveloper;
        private TextBox txtFitur;
        private TextBox txtBug;
        private Button btnLoadData;
    }
}
