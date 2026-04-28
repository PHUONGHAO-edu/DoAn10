using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using BUS;

namespace GUI
{
    public partial class BaoCao : Form
    {
        public BaoCao()
        {
            InitializeComponent();
        }

        // 1. Hàm nạp dữ liệu Đảng viên (Dùng cho nút Bệnh nhân cũ)
        private void btnBaoCaoDangVien_Click(object sender, EventArgs e)
        {
            try
            {
                lblTieuDe.Text = "DANH SÁCH TẤT CẢ ĐẢNG VIÊN";
                dgvBaoCao.DataSource = DangVien_BUS.LayDangVien();

                // Chỉnh tiêu đề cột cho đẹp
                if (dgvBaoCao.Columns["MaDangVien"] != null) dgvBaoCao.Columns["MaDangVien"].HeaderText = "Mã Đảng Viên";
                if (dgvBaoCao.Columns["HoTen"] != null) dgvBaoCao.Columns["HoTen"].HeaderText = "Họ Tên";
                if (dgvBaoCao.Columns["DiaChi"] != null) dgvBaoCao.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                if (dgvBaoCao.Columns["SoDienThoai"] != null) dgvBaoCao.Columns["SoDienThoai"].HeaderText = "Số Điện Thoại";
                if (dgvBaoCao.Columns["GioiTinh"] != null) dgvBaoCao.Columns["GioiTinh"].HeaderText = "Giới Tính";
                if (dgvBaoCao.Columns["MaChiBo"] != null) dgvBaoCao.Columns["MaChiBo"].HeaderText = "Mã Chi Bộ";
                if (dgvBaoCao.Columns["NamSinh"] != null) dgvBaoCao.Columns["NamSinh"].HeaderText = "Năm Sinh";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi báo cáo Đảng viên: " + ex.Message);
            }
        }

        // 2. Hàm nạp dữ liệu Khen thưởng (Dùng cho nút Thuốc cũ)
        private void btnBaoCaoKhenThuong_Click(object sender, EventArgs e)
        {
            try
            {
                lblTieuDe.Text = "DANH SÁCH KHEN THƯỞNG ĐẢNG VIÊN";
                dgvBaoCao.DataSource = KhenThuong_BUS.LayKhenThuong();

                if (dgvBaoCao.Columns["MaKhenThuong"] != null) dgvBaoCao.Columns["MaKhenThuong"].HeaderText = "Mã Khen Thưởng";
                if (dgvBaoCao.Columns["HinhThuc"] != null) dgvBaoCao.Columns["HinhThuc"].HeaderText = "Hình Thức Khen Thưởng";
                if (dgvBaoCao.Columns["SoLuong"] != null) dgvBaoCao.Columns["SoLuong"].HeaderText = "Số Lượng";
                if (dgvBaoCao.Columns["TienThuong"] != null) dgvBaoCao.Columns["TienThuong"].HeaderText = "Tiền Thưởng";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi báo cáo Khen thưởng: " + ex.Message);
            }
        }

        // 3. Hàm nạp dữ liệu Thu Đảng phí (Dùng cho nút Doanh thu cũ)
        private void btnBaoCaoDangPhi_Click(object sender, EventArgs e)
        {
            try
            {
                lblTieuDe.Text = "DANH SÁCH THU ĐẢNG PHÍ";
                dgvBaoCao.DataSource = SoThuDangPhi_BUS.LaySoThuDangPhi();

                if (dgvBaoCao.Columns["MaPhieu"] != null) dgvBaoCao.Columns["MaPhieu"].HeaderText = "Mã Phiếu";
                if (dgvBaoCao.Columns["MaDangVien"] != null) dgvBaoCao.Columns["MaDangVien"].HeaderText = "Mã Đảng Viên";
                if (dgvBaoCao.Columns["HoTenDangVien"] != null) dgvBaoCao.Columns["HoTenDangVien"].HeaderText = "Họ Tên Đảng Viên";
                if (dgvBaoCao.Columns["SoTien"] != null) dgvBaoCao.Columns["SoTien"].HeaderText = "Số Tiền";
                if (dgvBaoCao.Columns["NgayDong"] != null) dgvBaoCao.Columns["NgayDong"].HeaderText = "Ngày Đóng";
                if (dgvBaoCao.Columns["KyDong"] != null) dgvBaoCao.Columns["KyDong"].HeaderText = "Kỳ Đóng";
                if (dgvBaoCao.Columns["NhanVienLap"] != null) dgvBaoCao.Columns["NhanVienLap"].HeaderText = "Nhân Viên Lập";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi báo cáo Đảng phí: " + ex.Message);
            }
        }

        // 4. Nút quay lại Menu chính
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        // 3. Hàm nạp danh sách Cán bộ
        private void btnBaoCaoCanBo_Click(object sender, EventArgs e)
        {
            try
            {
                lblTieuDe.Text = "DANH SÁCH CÁN BỘ QUẢN LÝ";
                dgvBaoCao.DataSource = QuanLyCanBo_BUS.LayCanBo();

                if (dgvBaoCao.Columns["MaCanBo"] != null) dgvBaoCao.Columns["MaCanBo"].HeaderText = "Mã Cán Bộ";
                if (dgvBaoCao.Columns["MaChucVu"] != null) dgvBaoCao.Columns["MaChucVu"].HeaderText = "Mã Chức Vụ";
                if (dgvBaoCao.Columns["HoTen"] != null) dgvBaoCao.Columns["HoTen"].HeaderText = "Họ Tên";
                if (dgvBaoCao.Columns["SoDienThoai"] != null) dgvBaoCao.Columns["SoDienThoai"].HeaderText = "Số Điện Thoại";
                if (dgvBaoCao.Columns["GioiTinh"] != null) dgvBaoCao.Columns["GioiTinh"].HeaderText = "Giới Tính";
                if (dgvBaoCao.Columns["DiaChi"] != null) dgvBaoCao.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                if (dgvBaoCao.Columns["NgaySinh"] != null) dgvBaoCao.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
                if (dgvBaoCao.Columns["Luong"] != null) dgvBaoCao.Columns["Luong"].HeaderText = "Lương";
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void BaoCao_Load(object sender, EventArgs e)
        {
            UIHelper.CleanFormBackground(this);
            UIHelper.FormatDataGridView(dgvBaoCao);
            UIHelper.FormatAllStandardButtons(this);
        }
    }
}