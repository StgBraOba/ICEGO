using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Infrastructure.Database
{
    public class DBICEGO
    {
        private readonly string _connectionstring;

        public DBICEGO(string connectionstring)
        {
            _connectionstring = connectionstring;
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionstring);
        }
    }
}
