using System;
using System.Windows.Forms;
using BLL;

namespace UI
{
    public partial class Form1 : Form
    {
        private readonly SinhVienBLL sinhVienBLL = new SinhVienBLL();
        private int selectedId = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            dgvSinhVien.DataSource = sinhVienBLL.GetAll();
            DinhDangCot();

            txtHoTen.Clear();
            txtDiem.Clear();
            selectedId = -1;
        }

        private void DinhDangCot()
        {
            if (dgvSinhVien.Columns["Id"] != null) dgvSinhVien.Columns["Id"].HeaderText = "Mã SV";
            if (dgvSinhVien.Columns["FullName"] != null) dgvSinhVien.Columns["FullName"].HeaderText = "Họ tên";
            if (dgvSinhVien.Columns["Score"] != null) dgvSinhVien.Columns["Score"].HeaderText = "Điểm";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                txtHoTen.Text = row.Cells["FullName"].Value?.ToString();
                txtDiem.Text = row.Cells["Score"].Value?.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                sinhVienBLL.Add(txtHoTen.Text, txtDiem.Text);
                MessageBox.Show("Thêm sinh viên thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                sinhVienBLL.Update(selectedId, txtHoTen.Text, txtDiem.Text);
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult kq = MessageBox.Show(
                    "Bạn có chắc chắn muốn xóa sinh viên này không?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo);

                if (kq == DialogResult.Yes)
                {
                    sinhVienBLL.Delete(selectedId);
                    MessageBox.Show("Đã xóa sinh viên!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            try
            {
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLocDat_Click(object sender, EventArgs e)
        {
            try
            {
                dgvSinhVien.DataSource = sinhVienBLL.GetPassedStudents();
                DinhDangCot();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
