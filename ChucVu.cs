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
    public partial class ChucVu : Form
    {
        public ChucVu()
        {
            InitializeComponent();
        }

        private void ChucVu_Load(object sender, EventArgs e)
        {
            UIHelper.CleanFormBackground(this);
            UIHelper.FormatDataGridView(dtvChucVu);
            UIHelper.FormatAllStandardButtons(this);
            List<ChucVu_DTO> lstcv = ChucVu_BUS.LayChucVu();
            dtvChucVu.DataSource = lstcv;
            dtvChucVu.Columns["Ma_chuc_vu1"].HeaderText = "Mã chức vụ";
            dtvChucVu.Columns["Ten_chuc_vu1"].HeaderText = "Tên chức vụ";

        }

        private void dtvChucVu_Click(object sender, EventArgs e)
        {
            if (dtvChucVu.SelectedRows.Count > 0)
            {
                DataGridViewRow dr = dtvChucVu.SelectedRows[0];
                txtMaChucVu.Text = dr.Cells["Ma_chuc_vu1"].Value.ToString();
                txtTenChucVu.Text = dr.Cells["Ten_chuc_vu1"].Value.ToString();
            }

        }

        private void txtMaChucVu_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtvChucVu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtMaChucVu.Text == "" || txtTenChucVu.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ChucVu_DTO cv = new ChucVu_DTO();
            cv.Ma_chuc_vu1 = txtMaChucVu.Text;
            cv.Ten_chuc_vu1 = txtTenChucVu.Text;

            if (ChucVu_BUS.ThemChucVu(cv))
            {
                MessageBox.Show("Thêm chức vụ thành công!");
                ChucVu_Load(sender, e);
            }
            else
            {
                MessageBox.Show("Thêm thất bại!");
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaChucVu.Text == "" || txtTenChucVu.Text == "")
            {
                MessageBox.Show("Vui lòng chọn chức vụ cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ChucVu_DTO cv = new ChucVu_DTO();
            cv.Ma_chuc_vu1 = txtMaChucVu.Text;
            cv.Ten_chuc_vu1 = txtTenChucVu.Text;

            if (ChucVu_BUS.SuaChucVu(cv))
            {
                MessageBox.Show("Cập nhật chức vụ thành công!");
                ChucVu_Load(sender, e);
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (txtMaChucVu.Text == "")
            {
                MessageBox.Show("Vui lòng chọn chức vụ cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ChucVu_DTO cv = new ChucVu_DTO();
            cv.Ma_chuc_vu1 = txtMaChucVu.Text;

            if (ChucVu_BUS.XoaChucVu(cv))
            {
                MessageBox.Show("Xóa chức vụ thành công!");
                ChucVu_Load(sender, e);
                btnLamMoi_Click(sender, e);
            }
            else
            {
                MessageBox.Show("Xóa thất bại!");
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaChucVu.Text = "";
            txtTenChucVu.Text = "";
            txtMaChucVu.Focus();
        }
    }
}
