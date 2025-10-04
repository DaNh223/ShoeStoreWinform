using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Btl_BanGiay
{
    public class ConnectDB
    {
        private string chuoiKN = @"Data Source=DESKTOP-NVTIEUU\SQLEXPRESS;Initial Catalog=QLGiay;Integrated Security=True;Encrypt=False";

        public SqlConnection connectDB() { 
            SqlConnection conn = new SqlConnection(chuoiKN);
            return conn;
        }
    }
}
