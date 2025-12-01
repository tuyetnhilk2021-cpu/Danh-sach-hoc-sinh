using System;
using System.Windows.Forms;

namespace QLTTSV
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            // Khởi tạo danh sách khoa
            cmbKhoa.SelectedIndex = 0;

            txtTongNam.Text = "0";
            txtTongNu.Text = "0";
        }

        private void btnThemSua_Click(object sender, EventArgs e)
        {
            string gt = rdoNam.Checked ? "Nam" : "Nữ";

            // THÊM DỮ LIỆU VÀO DATAGRIDVIEW
            dgvSinhVien.Rows.Add(
                txtMaSV.Text,
                txtHoTen.Text,
                gt,
                txtDiemTB.Text,
                cmbKhoa.SelectedItem.ToString()
            );

            // Cập nhật tổng nam/nữ
            DemSoLuong();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.SelectedRows.Count > 0)
            {
                dgvSinhVien.Rows.RemoveAt(dgvSinhVien.SelectedRows[0].Index);
                DemSoLuong();
            }
        }

        private void DemSoLuong()
        {
            int nam = 0, nu = 0;

            foreach (DataGridViewRow row in dgvSinhVien.Rows)
            {
                if (row.Cells[2].Value != null)
                {
                    string gt = row.Cells[2].Value.ToString();
                    if (gt == "Nam") nam++;
                    if (gt == "Nữ") nu++;
                }
            }

            txtTongNam.Text = nam.ToString();
            txtTongNu.Text = nu.ToString();
        }
    }
}
