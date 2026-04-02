using PetShop.DTO;
using System.Data;
using System.Data.SqlClient;

namespace PetShop.DAL
{
    public class KhachHangDAL
    {
        public DataTable GetAllKhachHang()
        {
            string query = "SELECT * FROM KhachHang";

            SqlDataAdapter da = new SqlDataAdapter(query, DatabaseConnection.Instance.GetDatabaseConnection());

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }

        public int ThemKhachHang(KhachHangDTO kh)
        {
            string sql = "INSERT INTO KhachHang(MaKhachHang, TenKhachHang, SoDienThoai, DiaChi) VALUES(@MaKH, @TenKH, @Sdt, @DiaChi)";

            SqlConnection conn = DatabaseConnection.Instance.GetDatabaseConnection();
            conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@MaKH", kh.MaKH);
            cmd.Parameters.AddWithValue("@TenKH", kh.TenKH);
            cmd.Parameters.AddWithValue("@Sdt", kh.Sdt);
            cmd.Parameters.AddWithValue("@DiaChi", kh.DiaChi);
            
            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        public int XoaKhachHang(string maKH)
        {
            string sql = "DELETE FROM KhachHang WHERE MaKhachHang=@MaKH";

            SqlConnection conn = DatabaseConnection.Instance.GetDatabaseConnection();
            conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaKH", maKH);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        public int SuaKhachHang(KhachHangDTO kh)
        {
            string sql = "UPDATE KhachHang SET TenKhachHang=@TenKH, SoDienThoai=@Sdt, DiaChi=@DiaChi WHERE MaKhachHang=@MaKH";

            SqlConnection conn = DatabaseConnection.Instance.GetDatabaseConnection();
            conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@MaKH", kh.MaKH);
            cmd.Parameters.AddWithValue("@TenKH", kh.TenKH);
            cmd.Parameters.AddWithValue("@Sdt", kh.Sdt);
            cmd.Parameters.AddWithValue("@DiaChi", kh.DiaChi);
            
            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        
    }
}
