using DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class ChucVu_DAO
    {
        static SqlConnection con;
        public static List<ChucVu_DTO> LayChucVu()
        {
            string truyvan = @"select* from Chuc_vu";
            con = DataProvider.KetNoi();
            DataTable tb = DataProvider.LayDuLieu(truyvan, con);
            List<ChucVu_DTO> lstchucvu = new List<ChucVu_DTO>();
            for (int i = 0; i < tb.Rows.Count; i++)
            {
                ChucVu_DTO cv = new ChucVu_DTO();
                cv.Ma_chuc_vu1 = tb.Rows[i]["Ma_chuc_vu"].ToString();
                cv.Ten_chuc_vu1 = tb.Rows[i]["Ten_chuc_vu"].ToString();
                lstchucvu.Add(cv);
            }
            return lstchucvu;
        }

        public static bool ThemChucVu(ChucVu_DTO cv)
        {
            string truyvan = string.Format(@"INSERT INTO Chuc_vu VALUES (N'{0}', N'{1}')",
                cv.Ma_chuc_vu1, cv.Ten_chuc_vu1);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool SuaChucVu(ChucVu_DTO cv)
        {
            string truyvan = string.Format(@"UPDATE Chuc_vu SET Ten_chuc_vu=N'{1}' WHERE Ma_chuc_vu=N'{0}'",
                cv.Ma_chuc_vu1, cv.Ten_chuc_vu1);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool XoaChucVu(ChucVu_DTO cv)
        {
            string truyvan = string.Format(@"DELETE FROM Chuc_vu WHERE Ma_chuc_vu=N'{0}'", cv.Ma_chuc_vu1);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
    }
}
