using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Asproto
{
    public class RefundStatusManager
    {
        private string _connectionString = DBHelper.ConnectionString;

        public DataTable GetRefundStatusForCustomer(int customerPK)
        {
            DataTable table = new DataTable();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string query = @"
                    SELECT 
                        r.RefundID,
                        r.OrderID,
                        FORMAT(r.RequestDate, 'yyyy-MM-dd HH:mm') AS RequestDate,
                        r.Status,
                        r.Reason
                    FROM RefundRequests r
                    WHERE r.CustomerPK = @CustomerPK
                    ORDER BY r.RequestDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerPK", customerPK);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(table);
            }

            return table;
        }
    }
}
