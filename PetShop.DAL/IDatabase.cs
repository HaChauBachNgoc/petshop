using System.Data.SqlClient;

namespace PetShop.DAL
{
    public interface IDatabase
    {
        SqlConnection GetConnection();
    }
}