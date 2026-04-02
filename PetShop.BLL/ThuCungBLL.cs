using PetShop.DAL;
using PetShop.DTO;
using System;
using System.Data;

namespace PetShop.BLL
{
    public class ThuCungBLL
    {
        ThuCungDAL dal = new ThuCungDAL();
        public DataTable GetAllThuCung()
        {
            return dal.GetAllThuCung();
        }

        public int ThemThuCung(ThuCungDTO tc)
        {
            return dal.ThemThuCung(tc);
        }

        public int XoaThuCung(string matc)
        {
            return dal.XoaThuCung(matc);
        }

        public int SuaThuCung(ThuCungDTO tc)
        {
            return dal.SuaThuCung(tc);
        }

    }
}