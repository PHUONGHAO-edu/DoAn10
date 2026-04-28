using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
namespace DAO
{
    public class DangNhap_DAO
    {
        static SqlConnection con;
        public static List<DangNhap_DTO> DangNhap(string truyvan)
        {
            List<DangNhap_DTO> tk = new List<DangNhap_DTO>();
            using (con = DataProvider.LayKetNoi())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(truyvan, con);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    tk.Add(new DangNhap_DTO(dr.GetString(0), dr.GetString(1), dr.GetString(2)));
                }
                con.Close();
            }
            return tk;
        }
    }
}
