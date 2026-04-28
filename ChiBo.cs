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
    public partial class ChiBo : Form
    {
        public ChiBo()
        {
            InitializeComponent();
        }

        private void Benh_Load(object sender, EventArgs e)
        {
            UIHelper.CleanFormBackground(this);
            UIHelper.FormatDataGridView(dgvChiBo);
            UIHelper.FormatAllStandardButtons(this);
            List<ChiBo_DTO> benh = ChiBo_BUS.LayChiBo();
            dgvChiBo.DataSource = benh;
            dgvChiBo.Columns["MaChiBo"].HeaderText = "Mã Chi Bộ";
            dgvChiBo.Columns["TenChiBo"].HeaderText = "Tên Chi Bộ";
            dgvChiBo.Columns["TenChiBo"].Width = 150;

        }

        private void dtvBenh_Click(object sender, EventArgs e)
        {
            if (dgvChiBo.SelectedRows.Count > 0)
            {
                DataGridViewRow dr = dgvChiBo.SelectedRows[0];
                txtMaChiBo.Text = dr.Cells["MaChiBo"].Value.ToString();
                txtTenChiBo.Text = dr.Cells["TenChiBo"].Value.ToString();
            }

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtMaChiBo.Text == "" || txtTenChiBo.Text == "")
            {
                MessageBox.Show("Không được để trống dữ liệu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
            ChiBo_DTO benh = new ChiBo_DTO();
            benh.MaChiBo = txtMaChiBo.Text;
            benh.TenChiBo = txtTenChiBo.Text;
            if (ChiBo_BUS.ThemChiBo(benh) == false)
            {
                MessageBox.Show("Không thêm được", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Benh_Load(sender, e);
            MessageBox.Show("Đã thêm", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (txtMaChiBo.Text == "" || txtTenChiBo.Text == "")
            {
                MessageBox.Show("Chọn chi bộ cần sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ChiBo_DTO benh = new ChiBo_DTO();
            benh.MaChiBo = txtMaChiBo.Text;
            benh.TenChiBo = txtTenChiBo.Text;
            if (ChiBo_BUS.SuaChiBo(benh))
            {
                Benh_Load(sender, e);
                MessageBox.Show("Đã sửa", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Không sửa được", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtTenBenh_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
