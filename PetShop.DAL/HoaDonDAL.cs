using PetShop.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetShop.DAL
{
    public class HoaDonDAL
    {
        public static int Insert(HoaDonDTO hd)
        {
            string sql = @"INSERT INTO HoaDon(NgayLap, MaKhachHang, TongTien) VALUES(@NgayLap, @MaKH, @TongTien);
                       SELECT SCOPE_IDENTITY();";

            SqlConnection conn = DatabaseConnection.Instance.GetDatabaseConnection();
            conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@NgayLap", hd.NgayLap);
            cmd.Parameters.AddWithValue("@MaKH", hd.MaKhachHang);
            cmd.Parameters.AddWithValue("@TongTien", hd.TongTien);

            int maHD = Convert.ToInt32(cmd.ExecuteScalar());

            conn.Close();
            return maHD;
        }
    }
}
