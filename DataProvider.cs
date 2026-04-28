using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAO
{
    public class DataProvider
    {
        private static string truyvan = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLyDangVien;Integrated Security=True;Encrypt=False";

        public static SqlConnection LayKetNoi()
        {
            return new SqlConnection(truyvan);
        }
        public static SqlConnection KetNoi()
        {
            string s = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLyDangVien;Integrated Security=True;Encrypt=False";
            SqlConnection ketnoi = new SqlConnection(s);
            ketnoi.Open();
            return ketnoi;
        }
        public static void DongKetNoi(SqlConnection ketnoi)
        {
            ketnoi.Close();
        }
        public static DataTable LayDuLieu(string truyvan, SqlConnection ketnoi)
        {
            SqlDataAdapter da = new SqlDataAdapter(truyvan, ketnoi);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;

        }

        public static bool TruyVanKhongLayDuLieu(string truyvan, SqlConnection ketnoi)
        {
            try
            {
                SqlCommand cm = new SqlCommand(truyvan, ketnoi);
                cm.ExecuteNonQuery();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
