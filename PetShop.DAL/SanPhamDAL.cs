using PetShop.DTO;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using static PetShop.DAL.SanPhamDAL;

namespace PetShop.DAL
{
    public class SanPhamDAL
    {
        public string connectionString;

        public int ThemSanPham(SanPhamDTO sp)
        {
                string sql = @"INSERT INTO SanPham(MaSanPham, TenSanPham, LoaiSanPham, Gia, SoLuong) VALUES (@MaSP, @TenSP, @Loai, @Gia, @SoLuong)";

                SqlConnection conn = DatabaseConnection.Instance.GetDatabaseConnection();
                conn.Open();

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.Add("@MaSP", SqlDbType.NVarChar).Value = sp.MaSanPham;
                cmd.Parameters.Add("@TenSP", SqlDbType.NVarChar).Value = sp.TenSanPham;
                cmd.Parameters.Add("@Loai", SqlDbType.NVarChar).Value = sp.LoaiSanPham;
                cmd.Parameters.Add("@Gia", SqlDbType.Int).Value = sp.Gia;
                cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = sp.SoLuong;

                int result = cmd.ExecuteNonQuery();

                conn.Close();

                return result;
        }

        public int XoaSanPham(string maSP)
        {
            string sql = "DELETE FROM SanPham WHERE MaSanPham=@MaSP";

            SqlConnection conn = DatabaseConnection.Instance.GetDatabaseConnection();
            conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaSP", maSP);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        public int SuaSanPham(SanPhamDTO sp)
        {
            string sql = "UPDATE SanPham SET TenSanPham=@TenSP, Gia=@Gia, SoLuong=@SoLuong, LoaiSanPham=@Loai WHERE MaSanPham=@MaSP";

            SqlConnection conn = DatabaseConnection.Instance.GetDatabaseConnection();
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }

            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@MaSP", sp.MaSanPham);
            cmd.Parameters.AddWithValue("@TenSP", sp.TenSanPham);
            cmd.Parameters.AddWithValue("@Gia", sp.Gia);
            cmd.Parameters.AddWithValue("@SoLuong", sp.SoLuong);
            cmd.Parameters.AddWithValue("@Loai", sp.LoaiSanPham);

            int result = cmd.ExecuteNonQuery();

            conn.Close();

            return result;
        }

        public DataTable GetAllSanPham()
        {
            string query = "SELECT * FROM SanPham";

            SqlDataAdapter da = new SqlDataAdapter(query, DatabaseConnection.Instance.GetDatabaseConnection());

            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }

        public static DataTable GetAll()
        {
            string sql = @"SELECT 
                        MaSanPham, 
                        TenSanPham + ' - ' + CAST(Gia AS NVARCHAR) + ' VND' AS TenSanPham,
                        Gia
                   FROM SanPham
                   WHERE SoLuong > 0";

            SqlConnection conn = DatabaseConnection.Instance.GetDatabaseConnection();
            conn.Open();

            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);

            conn.Close();

            return dt;
        }
    }
    }
