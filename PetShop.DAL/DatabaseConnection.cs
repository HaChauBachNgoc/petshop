using System.Data.SqlClient;
using System.Data;

namespace PetShop.DAL
{
    public class DatabaseConnection
    {
        private static readonly DatabaseConnection instance = new DatabaseConnection();
        private readonly string strConn = "Data Source=.;Initial Catalog=petshop;Integrated Security=True";
        private SqlConnection connection;
        private SqlConnection databaseConnection;



        private DatabaseConnection()
        {
            connection = new SqlConnection(strConn);
        }
        public static DatabaseConnection Instance
        {
            get { return instance; }
        }

        public SqlConnection GetDatabaseConnection()
        {
            return connection;
        }

        internal void SetDatabaseConnection(SqlConnection value)
        {
            databaseConnection = value;
        }

        public DatabaseConnection(SqlConnection databaseConnection)
        {
            SetDatabaseConnection(databaseConnection);
        }

        public SqlConnection Connection { get; internal set; }

        private void Connect()
        {
            if (connection.State == ConnectionState.Closed)
            {
                connection.Open();
            }
        }
        private void Disconnect()
        {
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }

        public DataTable ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            DataTable data = new DataTable();
            try
            {
                Connect();
                using (SqlCommand cmd = new SqlCommand(query,
                connection))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    using (SqlDataAdapter adapter = new
                    SqlDataAdapter(cmd))
                    {
                        adapter.Fill(data);
                    }
                }
            }
            finally
            {
                Disconnect();
            }
            return data;
        }

        public int ExecuteNonQuery(string query, params SqlParameter[]
        parameters)
        {
            int data = 0;
            try
            {
                Connect();
                using (SqlCommand cmd = new SqlCommand(query,
                connection))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    data = cmd.ExecuteNonQuery();
                }
            }
            finally
            {
                Disconnect();
            }
            return data;
        }
        public object ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            object data = null;
            try
            {
                Connect();
                using (SqlCommand cmd = new SqlCommand(query,
                connection))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    data = cmd.ExecuteScalar();
                }
            }
            finally
            {
                Disconnect();
            }
            return data;
        }
    }
}