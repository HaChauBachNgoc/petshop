using PetShop.DAL;
using PetShop.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetShop.BLL
{
    public class ChiTietHoaDonBLL
    {
        public static void Insert(int maHD, int maSP, int soLuong, decimal gia, decimal thanhTien)
        {
            ChiTietHoaDonDTO ct = new ChiTietHoaDonDTO
            {
                MaHoaDon = maHD,
                MaSanPham = maSP,
                SoLuong = soLuong,
                DonGia = gia,
                ThanhTien = soLuong * gia
            };

            ChiTietHoaDonDAL.Insert(ct);
        }

        
    }
}
