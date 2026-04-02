using System.Data;
using System.Data.SqlClient;
using PetShop.DTO;

namespace PetShop.DAL
{
    public class ThuCungDAL
    {
        public string connectionString;
        

        public int ThemThuCung(ThuCungDTO tc)
        {
            string sql = @"INSERT INTO ThuCung(MaThuCung, TenThuCung, Loai, Tuoi, GiaBan, TinhTrang, MaSanPham) VALUES (@MaTC, @TenTC, @Loai, @Tuoi, @Gia, @TinhTrang, @MaSP)";

            SqlConnection conn = DatabaseConnection.Instance.GetDatabaseConnection();
            conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.Add("@MaTC", SqlDbType.NVarChar).Value = tc.maTC;
            cmd.Parameters.Add("@TenTC", SqlDbType.NVarChar).Value = tc.tenTC;
            cmd.Parameters.Add("@Loai", SqlDbType.NVarChar).Value = tc.loai;
            cmd.Parameters.Add("@Tuoi", SqlDbType.Int).Value = tc.tuoi;
            cmd.Parameters.Add("@Gia", SqlDbType.Float).Value = tc.gia;
            cmd.Parameters.Add("@TinhTrang", SqlDbType.NVarChar).Value = tc.tinhtrang;
            cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar).Value = tc.MaSanPham;

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        public int XoaThuCung(string maTC)
        {
            string sql = "DELETE FROM ThuCung WHERE MaThuCung=@MaTC";

            SqlConnection conn = DatabaseConnection.Instance.GetDatabaseConnection();
            conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaTC", maTC);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        public int SuaThuCung(ThuCungDTO tc)
        {
            string sql = "UPDATE ThuCung SET TenThuCung=@Tentc, Loai=@Loai, tuoi= @Tuoi, GiaBan=@Gia, TinhTrang = @tinhtrang, MaSanPham = @MaSanPham  WHERE MaThuCung=@Matc";

            SqlConnection conn = DatabaseConnection.Instance.GetDatabaseConnection();
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Matc", tc.maTC);
            cmd.Parameters.AddWithValue("@Tentc", tc.tenTC);
            cmd.Parameters.AddWithValue("@loai", tc.loai);
            cmd.Parameters.AddWithValue("@tuoi", tc.tuoi);
            cmd.Parameters.AddWithValue("@gia", tc.gia);
            cmd.Parameters.AddWithValue("@tinhtrang", tc.tinhtrang);
            cmd.Parameters.AddWithValue("@MaSanPham", tc.MaSanPham);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        public DataTable GetAllThuCung()
        {
            string query = "SELECT * FROM ThuCung";

            SqlDataAdapter da = new SqlDataAdapter(query, DatabaseConnection.Instance.GetDatabaseConnection());

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }

        }
}