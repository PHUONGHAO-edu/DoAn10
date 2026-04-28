using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace GUI
{
    public partial class CanBoQuanLy : Form
    {
        public CanBoQuanLy()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtMaCanBo.Text == "" || cbbMaChucVu.SelectedValue == null || txtHoTen.Text == "")
            {
                MessageBox.Show("Không được để trống dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            QuanLyCanBo_DTO nv = new QuanLyCanBo_DTO();
            nv.MaCanBo = txtMaCanBo.Text;
            nv.MaChucVu = cbbMaChucVu.SelectedValue.ToString();
            nv.HoTen = txtHoTen.Text;
            nv.SoDienThoai = txtSdt.Text;
            if (rdNam.Checked == true)
            {
                nv.GioiTinh = "Nam";
            }
            else
            {
                nv.GioiTinh = "Nữ";
            }
            nv.DiaChi = txtDiaChi.Text;
            nv.NgaySinh = DateTimeNgSinh.Text;
            nv.Luong = txtLuong.Text;

            if (QuanLyCanBo_BUS.ThemCanBo(nv) == false)
            {
                MessageBox.Show("Không thêm được", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            QuanLyCanBo_Load(sender, e);
            MessageBox.Show("Đã thêm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaCanBo.Text == "" || cbbMaChucVu.SelectedValue == null || txtHoTen.Text == "")
            {
                MessageBox.Show("Chọn nhân viên cần xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            QuanLyCanBo_DTO nv = new QuanLyCanBo_DTO();
            nv.MaCanBo = txtMaCanBo.Text;
            if (QuanLyCanBo_BUS.XoaCanBo(nv) == true)
            {
                QuanLyCanBo_Load(sender, e);
                MessageBox.Show("Đã xóa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Không xóa được", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaCanBo.Text == "" || cbbMaChucVu.SelectedValue == null || txtHoTen.Text == "")
            {
                MessageBox.Show("Chọn cán bộ cần sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            QuanLyCanBo_DTO nv = new QuanLyCanBo_DTO();
            nv.MaCanBo = txtMaCanBo.Text;
            nv.MaChucVu = cbbMaChucVu.SelectedValue.ToString();
            nv.HoTen = txtHoTen.Text;
            nv.SoDienThoai = txtSdt.Text;
            if (rdNam.Checked == true)
            {
                nv.GioiTinh = "Nam";
            }
            else
            {
                nv.GioiTinh = "Nữ";
            }
            nv.DiaChi = txtDiaChi.Text;
            nv.NgaySinh = DateTimeNgSinh.Text;
            nv.Luong = txtLuong.Text;

            if (QuanLyCanBo_BUS.SuaCanBo(nv) == true)
            {
                QuanLyCanBo_Load(sender, e);
                MessageBox.Show("Đã sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                MessageBox.Show("Không sửa được", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaCanBo.Text = "";
            cbbMaChucVu.SelectedIndex = -1;
            txtHoTen.Text = "";
            txtDiaChi.Text = "";
            txtSdt.Text = "";
            txtLuong.Text = "";
        }

        private void QuanLyCanBo_Load(object sender, EventArgs e)
        {
            UIHelper.CleanFormBackground(this);
            UIHelper.FormatDataGridView(dtvNhanVien);
            UIHelper.FormatAllStandardButtons(this);
            List<QuanLyCanBo_DTO> lstnhanvien = QuanLyCanBo_BUS.LayCanBo();
            dtvNhanVien.DataSource = lstnhanvien;
            dtvNhanVien.Columns["MaCanBo"].HeaderText = "Mã Cán Bộ ";
            dtvNhanVien.Columns["MaChucVu"].HeaderText = "Mã chức vụ";
            dtvNhanVien.Columns["HoTen"].HeaderText = "Họ tên";
            dtvNhanVien.Columns["HoTen"].Width = 150;
            dtvNhanVien.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
            dtvNhanVien.Columns["GioiTinh"].HeaderText = "Giới tính";
            dtvNhanVien.Columns["DiaChi"].HeaderText = "Địa chỉ";
            dtvNhanVien.Columns["NgaySinh"].HeaderText = "Ngày sinh";
            dtvNhanVien.Columns["Luong"].HeaderText = "Lương";
            List<ChucVu_DTO> dsChucVu = ChucVu_BUS.LayChucVu();
            cbbMaChucVu.DataSource = dsChucVu;
            cbbMaChucVu.DisplayMember = "Ten_chuc_vu1"; // Tên hiển thị
            cbbMaChucVu.ValueMember = "Ma_chuc_vu1";    // Giá trị thực
        }

        private void dtvNhanVien_Click(object sender, EventArgs e)
        {
            if (dtvNhanVien.SelectedRows.Count > 0)
            {
                DataGridViewRow dr = dtvNhanVien.SelectedRows[0];
                txtMaCanBo.Text = dr.Cells["MaCanBo"].Value.ToString();
                cbbMaChucVu.SelectedValue = dr.Cells["MaChucVu"].Value.ToString();
                txtHoTen.Text = dr.Cells["HoTen"].Value.ToString();
                txtSdt.Text = dr.Cells["SoDienThoai"].Value.ToString();
                if (dr.Cells["GioiTinh"].Value.ToString() == "Nam")
                {
                    rdNam.Checked = true;
                }
                else
                {
                    rdNu.Checked = true;
                }
                txtDiaChi.Text = dr.Cells["DiaChi"].Value.ToString();
                DateTimeNgSinh.Text = dr.Cells["NgaySinh"].Value.ToString();
                txtLuong.Text = dr.Cells["Luong"].Value.ToString();
            }

        }

        private void cbbMaChucVu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
