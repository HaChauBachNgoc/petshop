using PetShop.DAL;

namespace PetShop.BLL
{
    public class LoginBLL
    {
        Login dal = new Login();

        public bool Login(string username, string password)
        {
            return dal.CheckLogin(username, password);
        }
    }
}
