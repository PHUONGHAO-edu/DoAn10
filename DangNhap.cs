using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string TenTk = txtTenTk.Text;
            string MatKhau = txtMk.Text;
            if (TenTk.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhâp tên tài khoản", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (MatKhau.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhâp mật khẩu", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                string truyvan = @"select * from TaiKhoan where TenDangNhap = '" + TenTk + "' and MatKhau= '" + MatKhau + "' ";
                var dangNhapList = DangNhap_BUS.DangNhap(truyvan);
                if (dangNhapList.Count != 0)
                {
                    DangNhap_DTO dangnhap = dangNhapList[0];
                    MessageBox.Show("Đăng nhập thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (dangnhap.VaiTro.ToLower() == "admin")
                    {
                        this.Hide();
                        GUI.Menu menu = new GUI.Menu();
                        menu.ShowDialog();
                        menu = null;
                        this.Show();
                    }
                    else if (dangnhap.VaiTro.ToLower() == "user")
                    {
                        this.Hide();
                        Menunhanvien menunv = new Menunhanvien();
                        menunv.ShowDialog();
                        menunv = null;
                        this.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Tài khoàn không chính xác", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận thoát", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit(); // Thoát ứng dụng
            }
            else if (result == DialogResult.No)
            {
                // Không làm gì, quay lại ứng dụng
            }
            else if (result == DialogResult.Cancel)
            {
                // Không làm gì, quay lại ứng dụng
            }
        }
        private void linklbDangKy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            DangKy dk = new DangKy();
            this.Hide();
            var result = dk.ShowDialog();
            if (result == DialogResult.OK && !this.IsDisposed)
            {
                this.Show();
            }
        }

        private void linkLbQuenMk_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            QuenMk qmk = new QuenMk();
            this.Hide();
            qmk.ShowDialog();
            qmk = null;
            this.Show();
        }

        private void Hienmk_CheckedChanged(object sender, EventArgs e)
        {
            if (Hienmk.Checked)
            {
                txtMk.UseSystemPasswordChar = true;
            }
            else
            {
                txtMk.UseSystemPasswordChar = false;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}

