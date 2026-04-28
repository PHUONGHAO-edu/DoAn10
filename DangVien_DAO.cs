using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class DangVien_DAO
    {
        static SqlConnection con;

        public static List<DangVien_DTO> LayDangVien()
        {
            // Truy vấn lấy Đảng viên và tên Chi bộ tương ứng
            string truyvan = @"SELECT dv.*, cb.TenChiBo FROM DangVien dv, ChiBo cb WHERE dv.MaChiBo = cb.MaChiBo";
            con = DataProvider.KetNoi();
            DataTable tb = DataProvider.LayDuLieu(truyvan, con);
            List<DangVien_DTO> lstDangVien = new List<DangVien_DTO>();

            for (int i = 0; i < tb.Rows.Count; i++)
            {
                DangVien_DTO dv = new DangVien_DTO();
                dv.MaDangVien = tb.Rows[i]["MaDangVien"].ToString();
                dv.HoTen = tb.Rows[i]["HoTen"].ToString();
                dv.GioiTinh = tb.Rows[i]["GioiTinh"].ToString();
                dv.DiaChi = tb.Rows[i]["DiaChi"].ToString();
                dv.SoDienThoai = tb.Rows[i]["SoDienThoai"].ToString();
                dv.NamSinh = tb.Rows[i]["NamSinh"].ToString();
                dv.MaChiBo = tb.Rows[i]["MaChiBo"].ToString();
                // dv.TenChiBo = tb.Rows[i]["TenChiBo"].ToString(); // Nếu DTO có trường này
                lstDangVien.Add(dv);
            }
            return lstDangVien;
        }

        public static bool ThemDangVien(DangVien_DTO dv)
        {
            string truyvan = string.Format(@"INSERT INTO DangVien VALUES (N'{0}', N'{1}', N'{2}', N'{3}', N'{4}', N'{5}', N'{6}')",
                dv.MaDangVien, dv.MaChiBo, dv.HoTen, dv.GioiTinh, dv.DiaChi, dv.SoDienThoai, dv.NamSinh);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool SuaDangVien(DangVien_DTO dv)
        {
            string truyvan = string.Format(@"UPDATE DangVien SET MaChiBo=N'{1}', HoTen=N'{2}', GioiTinh=N'{3}', DiaChi=N'{4}', SoDienThoai=N'{5}', NamSinh=N'{6}' WHERE MaDangVien=N'{0}'",
                dv.MaDangVien, dv.MaChiBo, dv.HoTen, dv.GioiTinh, dv.DiaChi, dv.SoDienThoai, dv.NamSinh);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool XoaDangVien(DangVien_DTO dv)
        {
            string truyvan = string.Format(@"DELETE FROM DangVien WHERE MaDangVien=N'{0}'", dv.MaDangVien);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
        public static List<DangVien_DTO> TimKiemTen(string ten)
        {
            // Dùng câu lệnh LIKE trong SQL để tìm kiếm gần đúng
            string truyvan = string.Format("SELECT dv.*, cb.TenChiBo FROM DangVien dv, ChiBo cb WHERE dv.MaChiBo = cb.MaChiBo AND dv.HoTen LIKE N'%{0}%'", ten);
            con = DataProvider.KetNoi();
            DataTable tb = DataProvider.LayDuLieu(truyvan, con);
            List<DangVien_DTO> lst = new List<DangVien_DTO>();
            for (int i = 0; i < tb.Rows.Count; i++)
            {
                DangVien_DTO dv = new DangVien_DTO();
                dv.MaDangVien = tb.Rows[i]["MaDangVien"].ToString();
                dv.HoTen = tb.Rows[i]["HoTen"].ToString();
                // ... gán tiếp các trường khác giống hàm LayDangVien ...
                lst.Add(dv);
            }
            return lst;
        }
    }
}