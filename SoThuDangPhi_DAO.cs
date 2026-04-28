using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class SoThuDangPhi_DAO
    {
        static SqlConnection con;

        public static List<SoThuDangPhi_DTO> LaySoThuDangPhi()
        {
            string truyvan = @"SELECT stdp.*, dv.HoTen FROM SoThuDangPhi stdp JOIN DangVien dv ON stdp.MaDangVien = dv.MaDangVien";
            con = DataProvider.KetNoi();
            DataTable tb = DataProvider.LayDuLieu(truyvan, con);
            List<SoThuDangPhi_DTO> lst = new List<SoThuDangPhi_DTO>();
            for (int i = 0; i < tb.Rows.Count; i++)
            {
                SoThuDangPhi_DTO dto = new SoThuDangPhi_DTO();
                dto.MaPhieu = tb.Rows[i]["MaPhieu"].ToString();
                dto.MaDangVien = tb.Rows[i]["MaDangVien"].ToString();
                dto.SoTien = tb.Rows[i]["SoTien"].ToString();
                dto.NgayDong = tb.Rows[i]["NgayDong"].ToString();
                dto.KyDong = tb.Rows[i]["KyDong"].ToString();
                dto.NhanVienLap = tb.Rows[i]["NhanVienLap"].ToString();
                dto.HoTenDangVien = tb.Rows[i]["HoTen"].ToString();
                lst.Add(dto);
            }
            return lst;
        }

        public static bool ThemSoThu(SoThuDangPhi_DTO dto)
        {
            string truyvan = string.Format(@"INSERT INTO SoThuDangPhi VALUES (N'{0}', N'{1}', N'{2}', N'{3}', N'{4}', N'{5}')",
                dto.MaPhieu, dto.MaDangVien, dto.SoTien, dto.NgayDong, dto.KyDong, dto.NhanVienLap);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool SuaSoThu(SoThuDangPhi_DTO dto)
        {
            string truyvan = string.Format(@"UPDATE SoThuDangPhi SET MaDangVien=N'{1}', SoTien=N'{2}', NgayDong=N'{3}', KyDong=N'{4}', NhanVienLap=N'{5}' WHERE MaPhieu=N'{0}'",
                dto.MaPhieu, dto.MaDangVien, dto.SoTien, dto.NgayDong, dto.KyDong, dto.NhanVienLap);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool XoaSoThu(SoThuDangPhi_DTO dto)
        {
            string truyvan = string.Format(@"DELETE FROM SoThuDangPhi WHERE MaPhieu=N'{0}'", dto.MaPhieu);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
    }
}
