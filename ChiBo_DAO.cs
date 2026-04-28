using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAO
{
    public class ChiBo_DAO
    {
        // Khai báo biến kết nối (bạn bị thiếu dòng này nên báo lỗi 'con')
        static SqlConnection con;

        public static List<ChiBo_DTO> LayChiBo()
        {
            string truyvan = @"select * from ChiBo";
            con = DataProvider.KetNoi();
            DataTable tb = DataProvider.LayDuLieu(truyvan, con);
            List<ChiBo_DTO> lstChiBo = new List<ChiBo_DTO>();
            for (int i = 0; i < tb.Rows.Count; i++)
            {
                ChiBo_DTO chibo = new ChiBo_DTO();
                chibo.MaChiBo = tb.Rows[i]["MaChiBo"].ToString();
                chibo.TenChiBo = tb.Rows[i]["TenChiBo"].ToString();
                lstChiBo.Add(chibo);
            }
            return lstChiBo;
        }

        public static bool ThemChiBo(ChiBo_DTO chibo)
        {
            string truyvan = string.Format(@"INSERT INTO ChiBo (MaChiBo, TenChiBo) VALUES (N'{0}', N'{1}')", chibo.MaChiBo, chibo.TenChiBo);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        public static bool SuaChiBo(ChiBo_DTO chibo)
        {
            string truyvan = string.Format(@"UPDATE ChiBo SET TenChiBo = N'{0}' WHERE MaChiBo = N'{1}'", chibo.TenChiBo, chibo.MaChiBo);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }

        // Mình viết sẵn luôn hàm Xóa cho đủ bộ CRUD nhé
        public static bool XoaChiBo(ChiBo_DTO chibo)
        {
            string truyvan = string.Format(@"DELETE FROM ChiBo WHERE MaChiBo = N'{0}'", chibo.MaChiBo);
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(truyvan, con);
            DataProvider.DongKetNoi(con);
            return kq;
        }
    }
}