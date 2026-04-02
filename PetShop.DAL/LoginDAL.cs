using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetShop.DAL
{
    public class Login
    {
        public bool CheckLogin(string username, string password)
        {
            string query = "SELECT COUNT(*) FROM [USERS] WHERE Username=@user AND Password=@pass";

            SqlParameter[] param =
            {
        new SqlParameter("@user", username),
        new SqlParameter("@pass", password)
    };

            object result = DatabaseConnection.Instance.ExecuteScalar(query, param);

            int count = Convert.ToInt32(result);

            return count > 0;
        }
    }
}
