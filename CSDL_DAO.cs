using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAO
{
    public class CSDL_DAO
    {
        static SqlConnection con;
        // Backup
        public static bool SaoLuuDuLieu(string sDuongDan)
        {
            string sql = "BACKUP DATABASE QuanLyDangVien TO DISK = N'" + sDuongDan + "'";
            con = DataProvider.KetNoi();
            bool kq = DataProvider.TruyVanKhongLayDuLieu(sql, con);
            return kq;

        }
        public static bool PhucHoiDuLieu(string sDuongDan)
        {
            try
            {
                // Mở kết nối đến cơ sở dữ liệu
                con = DataProvider.KetNoi();

                // Tạo lệnh SQL để phục hồi cơ sở dữ liệu từ tệp sao lưu
                string restoreQuery = "USE master RESTORE DATABASE QuanLyDangVien FROM DISK = N'" + sDuongDan + "' WITH REPLACE";

                // Thực thi lệnh phục hồi
                SqlCommand command = new SqlCommand(restoreQuery, con);
                command.ExecuteNonQuery();

                // Đóng kết nối
                con.Close();

                // Phục hồi thành công
                return true;
            }
            catch (Exception ex)
            {
                // Xử lý ngoại lệ nếu có
                Console.WriteLine("Lỗi khi phục hồi dữ liệu: " + ex.Message);
                return false;
            }
        }
    }
}
