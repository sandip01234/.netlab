using System;
using System.Data;
using System.Data.SqlClient;

namespace ConnectedDisconnected
{
    public class Disconnected
    {
        public static void Run()
        {
            Console.WriteLine("=== Disconnected Architecture ===");

            string conStr = "Server=;Database=;Trusted_Connection=True;";

            using (SqlConnection conn = new SqlConnection(conStr))
            {
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM People", conn);
                DataTable table = new DataTable();

                // Fill DataTable from database (connection opens and closes internally)
                adapter.Fill(table);

                foreach (DataRow row in table.Rows)
                {
                    Console.WriteLine($"{row["Id"]} - {row["Name"]} ({row["Age"]})");
                }
            }

            Console.WriteLine(); // Blank line for separation
        }
    }
}
