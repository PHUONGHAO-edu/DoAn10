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
    public partial class ChiTietDangPhi : Form
    {
        public ChiTietDangPhi()
        {
            InitializeComponent();
        }

        private void ChiTietDangPhi_Load(object sender, EventArgs e)
        {
            UIHelper.CleanFormBackground(this);
            UIHelper.FormatDataGridView(dtvChiTiet);
            UIHelper.FormatAllStandardButtons(this);
            cbbKyDong.SelectedIndex = 0; // "Tất cả"
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Lấy tất cả dữ liệu
                List<SoThuDangPhi_DTO> lstAll = SoThuDangPhi_BUS.LaySoThuDangPhi();
                
                // Áp dụng bộ lọc
                string keyword = txtTimKiem.Text.Trim().ToLower();
                string kyDong = cbbKyDong.Text;

                var lstFiltered = lstAll.Where(x => 
                    (string.IsNullOrEmpty(keyword) || 
                     x.HoTenDangVien.ToLower().Contains(keyword) || 
                     x.MaDangVien.ToLower().Contains(keyword)) &&
                    (kyDong == "Tất cả" || x.KyDong == kyDong)
                ).ToList();

                // Cấu hình cột hiển thị
                dtvChiTiet.AutoGenerateColumns = false;
                if (dtvChiTiet.Columns.Count == 0)
                {
                    dtvChiTiet.Columns.Add(new DataGridViewTextBoxColumn() { Name = "MaPhieu", HeaderText = "Mã Phiếu", DataPropertyName = "MaPhieu" });
                    dtvChiTiet.Columns.Add(new DataGridViewTextBoxColumn() { Name = "MaDangVien", HeaderText = "Mã ĐV", DataPropertyName = "MaDangVien" });
                    dtvChiTiet.Columns.Add(new DataGridViewTextBoxColumn() { Name = "HoTenDangVien", HeaderText = "Họ Tên Đảng Viên", DataPropertyName = "HoTenDangVien" });
                    dtvChiTiet.Columns.Add(new DataGridViewTextBoxColumn() { Name = "SoTien", HeaderText = "Số Tiền", DataPropertyName = "SoTien" });
                    dtvChiTiet.Columns.Add(new DataGridViewTextBoxColumn() { Name = "KyDong", HeaderText = "Kỳ Đóng", DataPropertyName = "KyDong" });
                    dtvChiTiet.Columns.Add(new DataGridViewTextBoxColumn() { Name = "NgayDong", HeaderText = "Ngày Đóng", DataPropertyName = "NgayDong" });
                }

                dtvChiTiet.DataSource = lstFiltered;

                // Tính tổng tiền
                decimal tongTien = 0;
                foreach (var item in lstFiltered)
                {
                    if (decimal.TryParse(item.SoTien, out decimal tien))
                    {
                        tongTien += tien;
                    }
                }
                
                lblTongTien.Text = "Tổng tiền: " + tongTien.ToString("N0") + " VNĐ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu chi tiết: " + ex.Message);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = "";
            cbbKyDong.SelectedIndex = 0;
            LoadData();
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void cbbKyDong_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dtvChiTiet_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dtvChiTiet.Columns[e.ColumnIndex].Name == "SoTien" && e.Value != null)
            {
                if (decimal.TryParse(e.Value.ToString(), out decimal value))
                {
                    e.Value = value.ToString("N0");
                    e.FormattingApplied = true;
                }
            }
        }
    }
}
