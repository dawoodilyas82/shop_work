using System;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Inventory_Management_System.Utilities
{
    static class DatabaseUtil
    {
        private static readonly string connectionString = ResolveConnectionString();

        private static string ResolveConnectionString()
        {
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["InventoryDb"];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new InvalidOperationException("Missing InventoryDb connection string configuration.");
            }

            return settings.ConnectionString;
        }

        public static DataTable fetchDataQuery(string query)
        {
            return fetchDataQuery(query, Array.Empty<MySqlParameter>());
        }

        public static DataTable fetchDataQuery(string query, params MySqlParameter[] parameters)
        {
            try
            {
                using (MySqlConnection databaseConnection = new MySqlConnection(connectionString))
                using (MySqlCommand commandDatabase = new MySqlCommand(query, databaseConnection))
                {
                    commandDatabase.CommandTimeout = 60;
                    commandDatabase.Parameters.AddRange(parameters);
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(commandDatabase))
                    {
                        DataTable adapter_DataTable = new DataTable();
                        adapter.Fill(adapter_DataTable);
                        return adapter_DataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                MessageBox.Show("Unable to load data from the database.");
                return null;
            }
        }

        public static bool CommandExecutionQuery(string query)
        {
            return CommandExecutionQuery(query, Array.Empty<MySqlParameter>());
        }

        public static bool CommandExecutionQuery(string query, params MySqlParameter[] parameters)
        {
            try
            {
                using (MySqlConnection databaseConnection = new MySqlConnection(connectionString))
                using (MySqlCommand commandDatabase = new MySqlCommand(query, databaseConnection))
                {
                    commandDatabase.CommandTimeout = 60;
                    commandDatabase.Parameters.AddRange(parameters);
                    databaseConnection.Open();
                    commandDatabase.ExecuteNonQuery();
                    return true;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                MessageBox.Show("Unable to save changes to the database.");
                return false;
            }
        }

        public static bool doesRecordExistAgainstQuery(string query)
        {
            return doesRecordExistAgainstQuery(query, Array.Empty<MySqlParameter>());
        }

        public static bool doesRecordExistAgainstQuery(string query, params MySqlParameter[] parameters)
        {
            try
            {
                using (MySqlConnection databaseConnection = new MySqlConnection(connectionString))
                using (MySqlCommand commandDatabase = new MySqlCommand(query, databaseConnection))
                {
                    commandDatabase.CommandTimeout = 60;
                    commandDatabase.Parameters.AddRange(parameters);
                    databaseConnection.Open();
                    using (MySqlDataReader reader = commandDatabase.ExecuteReader())
                    {
                        return reader.HasRows;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                MessageBox.Show("Unable to read data from the database.");
                return false;
            }
        }
    }
}
