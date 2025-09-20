using MySql.Data.MySqlClient;
using CarolABoutique.Data;

namespace CarolABoutique.Data
{
    public class DbConnection
    {
        private readonly IConfiguration _config;
        public DbConnection(IConfiguration config)
        {
            _config = config;
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_config.GetConnectionString("CarolABoutiqueDB"));
        }
    }
}