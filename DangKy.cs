using BUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GUI
{
    public partial class DangKy : Form
    {
        public DangKy()
        {
            InitializeComponent();
        }
        public bool checkTaiKhoan(string ac)
        {
            return Regex.IsMatch(ac, "^[a-zA-Z0-9]{6,24}$");
        }
        public bool checkEmail(string em)
        {
            return Regex.IsMatch(em, "^[a-zA-Z0-9_.]{3,20}@gmail.com(.vn|)$");

        }
        private void btnDangKy_Click(object sender, EventArgs e)
        {
            string tenTK = txtTenDangNhap.Text;
            string mKhau = txtMatKhau.Text;
            string XNMK = txtXacNhanMatKhau.Text;
            string email = txtEmail.Text;
            // Kiểm tra độ dài và định dạng của tên tài khoản
            if (!checkTaiKhoan(tenTK))
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản dài 6-24 kí tự!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Kiểm tra độ dài và định dạng của mật khẩu
            if (!checkTaiKhoan(mKhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu dài 6-24 kí tự!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Kiểm tra xác nhận mật khẩu
            if (XNMK != mKhau)
            {
                MessageBox.Show("Vui lòng xác nhận mật khẩu chính xác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Kiểm tra định dạng của email
            if (!checkEmail(email))
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng Email!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Kiểm tra xem tên tài khoản đã được đăng ký chưa
            if (DangNhap_BUS.DangNhap("Select * from TaiKhoan where TenDangNhap= '" + tenTK + "' ").Count != 0)
            {
                MessageBox.Show("Tên tài khoản này đã được đăng ký!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                // Tạo câu truy vấn insert
                string truyvan = "insert into TaiKhoan(TenDangNhap, MatKhau, Quyen) values(@TenTK, @MK, 'User')";
                string chuoi = GUI.Properties.Settings.Default.QLDangVienConnectionString;
                using (SqlConnection conn = new SqlConnection(chuoi))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(truyvan, conn);
                    cmd.Parameters.AddWithValue("@TenTK", tenTK);
                    cmd.Parameters.AddWithValue("@MK", mKhau);
                    cmd.ExecuteNonQuery();//thuc thi cau truy van
                    conn.Close();
                    MessageBox.Show("Đăng ký thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch
            {
                MessageBox.Show("Tên tài khoản này đã được đăng ký vui lòng đăng ký tên tài khoản khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
    }
}
