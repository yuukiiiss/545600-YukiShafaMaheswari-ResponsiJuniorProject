using System;
using System.Data;
using System.Drawing.Text;
using System.Windows.Forms;
using Npgsql;
using ResponsiJunpro2.Data;
using ResponsiJunpro2.Models;
namespace ResponsiJunpro2
{
    public partial class Form1 : Form
    {
        private int selectedDeveloperId = 0;
        public Form1()
        {
            InitializeComponent();
            btnLoadData.Click += BtnLoadData_Click;
            btn.Insert.Click += BtnInsert_Click;
            btn.Update.Click += BtnUpdate_Click;
            btn.Delete.Click += BtnDelete_Click;
            dgvDeveloper.CellClick += DgvDeveloper_CellClick;
            this.Load += Form1_Load;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDeveloper();
            LoadData();
        }

        //READ CATEGORY
        private void LoadDeveloper()
        {
            try
            {
                using (NpsqlCOnnection conn = DatabaseConnection.GetConnected())
                {
                    conn.Open();
                    string sql = @"
                       SELECT id_proyek, nama_proyek, client, budget
                       FROM proyek
                       ORDER BY nama_proyek
                     ";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        cmbProyek.DataSource = dt;
                        cmbProyek.DisplayMember = "nama_proyek";
                        cmdProyek.ValueMember = "id_proyek";
                        cmbCategory.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading proyek: " + ex.Message);
            }
        }
        // READ DEVELOPER
        private void btnLoadData_Click(object sender, EventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            try
            {
                using (NpgsqlConnection conn = DatabaseConnection.GetConnected())
                {
                    conn.Open();
                    string sql = @"
                        SELECT d.id_developer, d.nama_dev, d.status_kontrak, d.fitur_selesai, d.jumlah_bug, p.nama_proyek
                        FROM developer d
                        LEFT JOIN proyek p ON d.id_proyek = p.id_proyek
                        ORDER BY d.nama_dev
                    ";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    using (NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvDeveloper.DataSource = dt;
                    }
                }
                dgvDeveloper.ReadOnly = true;
                dgvDeveloper.AllowUserToAddRows = false;
                dgvDeveloper.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvDeveloper.MultiSelect = false;
                dgvDeveloper.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }
        //CREATE
        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;
            Developer developer = GetDeveloperFromForm();
            try
            {
                using (NpgsqlConnection conn = DatabaseConnection.GetConnected())
                {
                    conn.Open();
                    string sql = @"
                        INSERT INTO developer (nama_dev, status_kontrak, fitur_selesai, jumlah_bug, id_proyek)
                        VALUES (@nama, @status_kontrak, @fitur_selesai, @jumlah_bug, @proyek);
                    ";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("nama", developer.Nama);
                        cmd.Parameters.AddWithValue("status_kontrak", developer.Status);
                        cmd.Parameters.AddWithValue("fitur_selesai", developer.Fitur);
                        cmd.Parameters.AddWithValue("jumlah_bug", developer.Bug);
                        cmd.Parameters.AddWithValue("id_proyek", Convert.ToInt32(cmb.Proyek.SelectedValue));
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Data developer berhasil ditambahkan.");
                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting data: " + ex.Message);
            }
        }
            //UPDATE
            private void btnUpdate_Click(object sender, EventArgs e)
            {
                if (selectedDeveloperId == 0)
                {
                    MessageBox.Show("Pilih developer yang ingin diupdate.");
                    return;
                }
                if (!ValidateInput())
                    return;
                Developer developer = GetDeveloperFromForm();
                try
                {
                    using (NpgsqlConnection conn = DatabaseConnection.GetConnected())
                    {
                        conn.Open();
                        string sql = @"
                            UPDATE developer
                            SET nama_dev = @nama, status_kontrak = @status_kontrak, fitur_selesai = @fitur_selesai, jumlah_bug = @jumlah_bug, id_proyek = @proyek
                            WHERE id_developer = @id;
                        ";
                        using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                        {
                            cmd.Parameters.AddWithValue("nama", developer.Nama);
                            cmd.Parameters.AddWithValue("status_kontrak", developer.Status);
                            cmd.Parameters.AddWithValue("fitur_selesai", developer.Fitur);
                            cmd.Parameters.AddWithValue("jumlah_bug", developer.Bug);
                            cmd.Parameters.AddWithValue("proyek", Convert.ToInt32(cmbProyek.SelectedValue));
                            cmd.Parameters.AddWithValue("id", selectedDeveloperId);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Data developer berhasil diupdate.");
                    ClearForm();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating data: " + ex.Message);
                }
            }
        //DELETE
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedDeveloperId == 0)
            {
                MessageBox.Show("Pilih developer yang ingin dihapus.");
                return;
            }
            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin menghapus developer ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
                return;

            try
            {
                using (NpgsqlConnection conn = DatabaseConnection.GetConnected())
                {
                    conn.Open();
                    string sql = @"
                        DELETE FROM developer
                        WHERE id_developer = @id;
                    ";
                    using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("id", selectedDeveloperId);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Data developer berhasil dihapus.");
                ClearForm();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting data: " + ex.Message);
            } }
            //CREATE DEVELOPER OBJECT FROM FORM
            private Developer GetDeveloperFromForm()
            {
                return new Developer
                {
                    Nama = txtNama.Text.Trim(),
                    Status = txtStatus.Text.Trim(),
                    Fitur = txtFitur.Text.Trim(),
                    Bug = txtBug.Text.Trim()
                };
            }
        //ENCAPSULATION: VALIDATE INPUT
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("Nama developer tidak boleh kosong.");
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtStatus.Text))
            {
                MessageBox.Show("Status kontrak tidak boleh kosong.");
                return false;
            }
            if (cmbProyek.SelectedIndex == -1)
            {
                MessageBox.Show("Pilih proyek terlebih dahulu.");
                return false;
            }
            return true;
        }
        //SELECT PRODUCT
        private void DgvDeveloper_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
                DataGridViewRow row = dgvDeveloper.Rows[e.RowIndex];
                selectedDeveloperId = Convert.ToInt32(row.Cells["id_developer"].Value);
                txtNama.Text = row.Cells["nama_dev"].Value.ToString();
                txtStatus.Text = row.Cells["status_kontrak"].Value.ToString();
                txtFitur.Text = row.Cells["fitur_selesai"].Value.ToString();
                txtBug.Text = row.Cells["jumlah_bug"].Value.ToString();
                cmbProyek.SelectedValue = Convert.ToInt32(row.Cells["id_proyek"].Value);
        }
        //CLEAR FORM
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
        private void ClearForm()
        {
            txtNama.Clear();
            txtStatus.Clear();
            txtFitur.Clear();
            txtBug.Clear();
            cmbProyek.SelectedIndex = -1;
            dgvDeveloper.ClearSelection();
            selectedDeveloperId = 0;
        }

    }
}