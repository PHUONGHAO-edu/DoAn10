using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class KhenThuong_DAO
    {
        static SqlConnection con;
        public static List<KhenThuong_DTO> LayKhenThuong()
        {
            string truyvan = "SELECT * FROM KhenThuong"; 
            con = DataProvider.KetNoi();
            DataTable tb = DataProvider.LayDuLieu(truyvan, con);
            List<KhenThuong_DTO> lst = new List<KhenThuong_DTO>();
            for (int i = 0; i < tb.Rows.Count; i++)
            {
                KhenThuong_DTO kt = new KhenThuong_DTO();
                kt.MaKhenThuong = tb.Rows[i]["MaKhenThuong"].ToString();
                kt.HinhThuc = tb.Rows[i]["HinhThuc"].ToString();
                kt.SoLuong = tb.Rows[i]["SoLuong"].ToString();
                kt.TienThuong = tb.Rows[i]["TienThuong"].ToString();
                lst.Add(kt);
            }
            return lst;
        }

        public static bool ThemKhenThuong(KhenThuong_DTO kt)
        {
            string truyvan = string.Format(@"INSERT INTO KhenThuong VALUES (N'{0}', N'{1}', N'{2}', N'{3}')",
                kt.MaKhenThuong, kt.HinhThuc, kt.SoLuong, kt.TienThuong);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool SuaKhenThuong(KhenThuong_DTO kt)
        {
            string truyvan = string.Format(@"UPDATE KhenThuong SET HinhThuc=N'{1}', SoLuong=N'{2}', TienThuong=N'{3}' WHERE MaKhenThuong=N'{0}'",
                kt.MaKhenThuong, kt.HinhThuc, kt.SoLuong, kt.TienThuong);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool XoaKhenThuong(KhenThuong_DTO kt)
        {
            string truyvan = string.Format(@"DELETE FROM KhenThuong WHERE MaKhenThuong=N'{0}'", kt.MaKhenThuong);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
    }
}