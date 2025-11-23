using System;
using System.Data.SqlClient;

namespace ConnectedDisconnected
{
    public class Connected
    {
        public static void Run()
        {
            Console.WriteLine("=== Connected Architecture ===");

            string conStr = "Server=;Database=;Trusted_Connection=True;";

            using (SqlConnection conn = new SqlConnection(conStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM People", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Console.WriteLine($"{reader["Id"]} - {reader["Name"]} ({reader["Age"]})");
                }
            }

            Console.WriteLine(); // Blank line for separation
        }
    }
}
