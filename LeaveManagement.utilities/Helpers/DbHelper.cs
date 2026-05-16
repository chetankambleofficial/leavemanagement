using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace LeaveManagement.Utilities.Helper
{
    public class DbHelper
    {
        private readonly IConfiguration _configuration;

        public DbHelper(
            IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IDbConnection Connection
        {
            get
            {
                return new SqlConnection(
                    _configuration.GetConnectionString(
                        "DefaultConnection")!);
            }
        }
    }
}