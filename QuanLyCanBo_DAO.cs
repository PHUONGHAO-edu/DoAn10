using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class QuanLyCanBo_DAO
    {
        static SqlConnection con;

        public static List<QuanLyCanBo_DTO> LayCanBo()
        {
            string truyvan = @"select * from CanBo"; // Đổi tên bảng thành CanBo
            con = DataProvider.KetNoi();
            DataTable tb = DataProvider.LayDuLieu(truyvan, con);
            List<QuanLyCanBo_DTO> lstCanBo = new List<QuanLyCanBo_DTO>();
            for (int i = 0; i < tb.Rows.Count; i++)
            {
                QuanLyCanBo_DTO cb = new QuanLyCanBo_DTO();
                cb.MaCanBo = tb.Rows[i]["MaCanBo"].ToString();
                cb.MaChucVu = tb.Rows[i]["MaChucVu"].ToString();
                cb.HoTen = tb.Rows[i]["HoTen"].ToString();
                cb.SoDienThoai = tb.Rows[i]["SoDienThoai"].ToString();
                cb.GioiTinh = tb.Rows[i]["GioiTinh"].ToString();
                cb.DiaChi = tb.Rows[i]["DiaChi"].ToString();
                cb.NgaySinh = tb.Rows[i]["NgaySinh"].ToString();
                cb.Luong = tb.Rows[i]["Luong"].ToString();
                lstCanBo.Add(cb);
            }
            return lstCanBo;
        }

        public static bool ThemCanBo(QuanLyCanBo_DTO cb)
        {
            // Cập nhật câu lệnh INSERT chuẩn
            string truyvan = string.Format(@"INSERT INTO CanBo (MaCanBo, MaChucVu, HoTen, SoDienThoai, GioiTinh, DiaChi, NgaySinh, Luong) VALUES (N'{0}', N'{1}', N'{2}', N'{3}', N'{4}', N'{5}', N'{6}', N'{7}')",
                cb.MaCanBo, cb.MaChucVu, cb.HoTen, cb.SoDienThoai, cb.GioiTinh, cb.DiaChi, cb.NgaySinh, cb.Luong);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool XoaCanBo(QuanLyCanBo_DTO cb)
        {
            string truyvan = string.Format(@"DELETE FROM CanBo WHERE MaCanBo = N'{0}'", cb.MaCanBo);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool SuaCanBo(QuanLyCanBo_DTO cb)
        {
            // Cập nhật câu lệnh UPDATE chuẩn
            string truyvan = string.Format(@"UPDATE CanBo SET MaChucVu = N'{0}', HoTen = N'{1}', SoDienThoai = N'{2}', GioiTinh = N'{3}', DiaChi = N'{4}', NgaySinh = N'{5}', Luong = N'{6}' WHERE MaCanBo = N'{7}'",
                cb.MaChucVu, cb.HoTen, cb.SoDienThoai, cb.GioiTinh, cb.DiaChi, cb.NgaySinh, cb.Luong, cb.MaCanBo);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
    }
}