using PetShop.DTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetShop.DAL
{
    public class ChiTietHoaDonDAL
    {
        public static void Insert(ChiTietHoaDonDTO ct)
        {
            string sql = @"INSERT INTO ChiTietHoaDon
                       (MaHoaDon, MaSanPham, SoLuong, DonGia, ThanhTien)
                       VALUES(@MaHD, @MaSP, @SL, @Gia, @ThanhTien)";

            SqlConnection conn = DatabaseConnection.Instance.GetDatabaseConnection();
            conn.Open();

            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@MaHD", ct.MaHoaDon);
            cmd.Parameters.AddWithValue("@MaSP", ct.MaSanPham);
            cmd.Parameters.AddWithValue("@SL", ct.SoLuong);
            cmd.Parameters.AddWithValue("@Gia", ct.DonGia);
            cmd.Parameters.AddWithValue("@ThanhTien", ct.ThanhTien);

            cmd.ExecuteNonQuery();
            conn.Close();
        }
    }
}
