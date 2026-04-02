using PetShop.DAL;
using PetShop.DTO;
using System;
using System.Data;

namespace PetShop.BLL
{
    public class SanPhamBLL
    {
        SanPhamDAL dal = new SanPhamDAL();

        // Sửa int thành bool ở đây
        public int ThemSanPham(SanPhamDTO sp)
        {
            // Kiểm tra logic
            /*if (sp.Gia < 0) return false;
            if (string.IsNullOrEmpty(sp.TenSanPham)) return false;*/

            return dal.ThemSanPham(sp);
        }

        public int     XoaSanPham(string maSP)
        {
            return dal.XoaSanPham(maSP);
        }

        public int SuaSanPham(SanPhamDTO sp)
        {
            return dal.SuaSanPham(sp);
        }

        public DataTable GetAllSanPham()
        {
            return dal.GetAllSanPham();
        }

    }
}
