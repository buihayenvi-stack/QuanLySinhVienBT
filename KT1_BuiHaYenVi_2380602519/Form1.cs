using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KT1_BuiHaYenVi_2380602519
{
    public partial class frmQLSV : Form
    {
        public frmQLSV()
        {
            InitializeComponent();
        }
        public  List<SinhVien> danhSachSinhVien = new List<SinhVien>();
        private bool isEditing = false;

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void frmQLSV_Load(object sender, EventArgs e)
        {
            FakeDataSinhVien(5);
            LoadGridView();

            // Vô hiệu hóa grb chi tiết sinh vien
            grbCTSV.Enabled = false;
        }
        private void FakeDataSinhVien(int soLuong)
        {
            for (int i = 1; i <= soLuong; i++)
            {
                danhSachSinhVien.Add(new SinhVien
                {
                    MSSV = "SV" + i.ToString("D3"),
                    HoTen = "Sinh viên " + i,
                    Lop = "CNTT" + (2020 + i % 4),
                    DTB = 6.5f + (i % 5)
                });
            }
        }
        private void LoadGridView()
        {
            gridDSSV.DataSource = null;
            gridDSSV.DataSource = danhSachSinhVien.ToList();
        }

        private void gridDSSV_SelectionChanged(object sender, EventArgs e)
        {
            int dongChon = gridDSSV.CurrentCell.RowIndex;
            if (gridDSSV.CurrentRow?.Index >= 0)
            {
                string mssv = gridDSSV.Rows[dongChon].Cells["MSSV"].Value.ToString();
                string hoTen = gridDSSV.Rows[dongChon].Cells["HoTen"].Value.ToString();
                string lop = gridDSSV.Rows[dongChon].Cells["Lop"].Value.ToString();
                string dtb = gridDSSV.Rows[dongChon].Cells["DTB"].Value.ToString();

            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            grbCTSV.Enabled = true;
            grbDSSV.Enabled = false;

            // Xóa trắng các TextBox
            txtMSSV.Text = string.Empty;
            txtHoTen.Text = string.Empty;
            txtLop.Text = string.Empty;
            txtDTB.Text = string.Empty;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            isEditing = false;
            txtMSSV.ReadOnly = false;

            grbCTSV.Enabled = false;
            grbDSSV.Enabled = true;

            txtMSSV.Text = string.Empty;
            txtHoTen.Text = string.Empty;
            txtLop.Text = string.Empty;
            txtDTB.Text = string.Empty;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMSSV.Text) ||
                string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                string.IsNullOrWhiteSpace(txtLop.Text) ||
                string.IsNullOrWhiteSpace(txtDTB.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!float.TryParse(txtDTB.Text, out float dtb) || dtb < 0 || dtb > 10)
            {
                MessageBox.Show("Điểm trung bình phải là số từ 0 đến 10!",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Nếu đang sửa
            if (isEditing)
            {
                var sv = danhSachSinhVien.FirstOrDefault(s => s.MSSV == txtMSSV.Text);
                if (sv != null)
                {
                    sv.HoTen = txtHoTen.Text;
                    sv.Lop = txtLop.Text;
                    sv.DTB = dtb;
                }

                MessageBox.Show("Cập nhật sinh viên thành công!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Nếu đang thêm mới
                if (danhSachSinhVien.Any(s => s.MSSV == txtMSSV.Text))
                {
                    MessageBox.Show("MSSV đã tồn tại!", "Lỗi",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                danhSachSinhVien.Add(new SinhVien
                {
                    MSSV = txtMSSV.Text,
                    HoTen = txtHoTen.Text,
                    Lop = txtLop.Text,
                    DTB = dtb
                });

                MessageBox.Show("Thêm sinh viên thành công!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            LoadGridView();
            btnHuy_Click(null, null);
            isEditing = false;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            grbCTSV.Enabled = true;

            if (gridDSSV.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int dongChon = gridDSSV.CurrentCell.RowIndex;

            // Lấy MSSV từ dòng được chọn
            string mssv = gridDSSV.Rows[dongChon].Cells["MSSV"].Value.ToString();
            var sv = danhSachSinhVien.FirstOrDefault(s => s.MSSV == mssv);

            if (sv == null)
            {
                MessageBox.Show("Sinh viên không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Bật chế độ sửa
            isEditing = true;

            // Mở vùng nhập và tắt danh sách
            grbCTSV.Enabled = true;
            grbDSSV.Enabled = false;

            // Khóa MSSV
            txtMSSV.ReadOnly = true;

            // Đưa dữ liệu lên các TextBox
            txtMSSV.Text = sv.MSSV;
            txtHoTen.Text = sv.HoTen;
            txtLop.Text = sv.Lop;
            txtDTB.Text = sv.DTB.ToString();

            txtHoTen.Focus();

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (gridDSSV.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            grbCTSV.Enabled = true;
            grbDSSV.Enabled = false;
            txtMSSV.ReadOnly = true;

            // Đổ dữ liệu lên form
            int row = gridDSSV.CurrentCell.RowIndex;
            string mssv = gridDSSV.Rows[row].Cells["MSSV"].Value.ToString();
            var sv = danhSachSinhVien.FirstOrDefault(s => s.MSSV == mssv);

            txtMSSV.Text = sv.MSSV;
            txtHoTen.Text = sv.HoTen;
            txtLop.Text = sv.Lop;
            txtDTB.Text = sv.DTB.ToString();

            if (MessageBox.Show($"Xóa sinh viên {sv.HoTen}?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                danhSachSinhVien.Remove(sv);
                LoadGridView();
                btnHuy_Click(null, null);
            }
            else
            {
                btnHuy_Click(null, null);
            }
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string timKiem = txtTimKiem.Text.Trim().ToLower();
            var ketQua = danhSachSinhVien
                .Where(sv => sv.MSSV.ToLower().Contains(timKiem) ||
                             sv.HoTen.ToLower().Contains(timKiem) ||
                             sv.Lop.ToLower().Contains(timKiem))
                .ToList();

            gridDSSV.DataSource = null;
            gridDSSV.DataSource = ketQua;
        }

        private void gridDSSV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
