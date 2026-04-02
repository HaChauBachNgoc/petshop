using PetShop.DAL;
using PetShop.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetShop.BLL
{
    public class HoaDonBLL
    {
        

        public static int TaoHoaDon(int maKH, decimal tongTien)
        {
            HoaDonDTO hd = new HoaDonDTO
            {
                NgayLap = DateTime.Now,
                MaKhachHang = maKH,
                TongTien = tongTien
            };

            return HoaDonDAL.Insert(hd);
        }
    }
}
