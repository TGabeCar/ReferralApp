using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;



namespace ReferralApp129
{
    public class SQLHelper
    {
        //private readonly static string _connectionString = "Server=YOUR_SERVER;Database=Referrals;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;";
        private readonly static string _connectionString = "Server=YOUR_SERVER;Database=Referrals;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;";


        public SQLHelper()
        {

        }

        // Method to execute a query (SELECT) (technically can do stored procedures as well)
        public static async Task<List<Dictionary<string, object>>> ExecuteQueryAsync(string query, Dictionary<string, object>? parameters = null)
        {
            List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.AddWithValue(param.Key, param.Value);
                        }
                    }

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row[reader.GetName(i)] = reader.GetValue(i);
                            }
                            result.Add(row);
                        }
                    }
                }
            }

            return result;
        }

        // Method to execute non-query statements (INSERT, UPDATE, DELETE, ALTER, etc.)
        public static async Task<int> ExecuteNonQueryAsync(string query, Dictionary<string, object>? parameters = null)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.AddWithValue(param.Key, param.Value);
                        }
                    }

                    return await command.ExecuteNonQueryAsync();
                }
            }
        }

        // Method to execute a stored procedure
        public static async Task<List<Dictionary<string, object>>> ExecuteStoredProcedureAsync(string storedProcedureName, Dictionary<string, object>? parameters = null)
        {
            List<Dictionary<string, object>> result = new List<Dictionary<string, object>>();

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(storedProcedureName, connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            command.Parameters.AddWithValue(param.Key, param.Value);
                        }
                    }

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var row = new Dictionary<string, object>();
                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row[reader.GetName(i)] = reader.GetValue(i);
                            }
                            result.Add(row);
                        }
                    }
                }
            }

            return result;
        }

        //Specific methods using the above. (Only SQL calls which are called multiple times from different classes)
        public static async Task<string> GetUserTypeByEmail(string email)
        {
            string query = "SELECT UserType FROM Users WHERE Email = @Email";
            var parameters = new Dictionary<string, object>
                {
                    { "@Email", email }
                };

            List<Dictionary<string, object>> result = await ExecuteQueryAsync(query, parameters);

            // Check if the result has rows and extract UserType
            if (result.Count > 0 && result[0].ContainsKey("UserType"))
            {
                return result[0]["UserType"]?.ToString() ?? string.Empty;
            }

            throw new Exception("UserType not found for the given email.");
        }
        public static async Task AddFavoriteAsync(int userId, int companyId)
        {
            string query = @"IF NOT EXISTS (SELECT 1 FROM UserFavorites WHERE UserID = @UserID AND CompanyID = @CompanyID)
                        INSERT INTO UserFavorites (UserID, CompanyID) VALUES (@UserID, @CompanyID)";

            var parameters = new Dictionary<string, object>
        {
            { "@UserID", userId },
            { "@CompanyID", companyId }
        };

            await ExecuteNonQueryAsync(query, parameters);
        }

        public static async Task RemoveFavoriteAsync(int userId, int companyId)
        {
            string query = "DELETE FROM UserFavorites WHERE UserID = @UserID AND CompanyID = @CompanyID";

            var parameters = new Dictionary<string, object>
        {
            { "@UserID", userId },
            { "@CompanyID", companyId }
        };

            await ExecuteNonQueryAsync(query, parameters);
        }

        public static async Task<List<int>> GetFavoritesAsync(int userId)
        {
            string query = "SELECT CompanyID FROM UserFavorites WHERE UserID = @UserID";

            var parameters = new Dictionary<string, object>
        {
            { "@UserID", userId }
        };

            var result = await ExecuteQueryAsync(query, parameters);
            return result.Select(row => Convert.ToInt32(row["CompanyID"])).ToList();
        }

        public static async Task<bool> IsFavoriteAsync(int userId, int companyId)
        {
            string query = "SELECT 1 FROM UserFavorites WHERE UserID = @UserID AND CompanyID = @CompanyID";

            var parameters = new Dictionary<string, object>
        {
            { "@UserID", userId },
            { "@CompanyID", companyId }
        };

            var result = await ExecuteQueryAsync(query, parameters);
            return result.Count > 0;
        }
        public static async Task<List<int>> GetRecentsAsync(int userId)
        {
            string query = "SELECT TOP 10 ReferrantID FROM CouponUsage WHERE ReferreeID = @UserID GROUP BY ReferrantID";

            var parameters = new Dictionary<string, object>
        {
            { "@UserID", userId }
        };

            var result = await ExecuteQueryAsync(query, parameters);
            return result.Select(row => Convert.ToInt32(row["ReferrantID"])).ToList();
        }


    }
}
