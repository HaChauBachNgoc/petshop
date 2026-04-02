using PetShop.DAL;
using PetShop.DTO;
using System.Data;

namespace PetShop.BLL
{
    public class KhachHangBLL
    {
        KhachHangDAL dal = new KhachHangDAL();

        public int ThemKhachHang(KhachHangDTO sp)
        {
            return dal.ThemKhachHang(sp);
        }

        public int XoaKhachHang(string maSP)
        {
            return dal.XoaKhachHang(maSP);
        }

        public int SuaKhachHang(KhachHangDTO sp)
        {
            return dal.SuaKhachHang(sp);
        }

        public DataTable GetAllKhachHang()
        {
            return dal.GetAllKhachHang();
        }
    }
}