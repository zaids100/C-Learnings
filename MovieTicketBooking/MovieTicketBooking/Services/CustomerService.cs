using System.Data;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using MovieTicketBooking.Models;
using MovieTicketBooking.Repository;

namespace MovieTicketBooking.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly string _connectionString;
        public CustomerService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        public async Task<bool> SignupAsync(Customer cust)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                using (SqlCommand cmd = new SqlCommand("InsertUser", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@user_id", cust.UserId);
                    cmd.Parameters.AddWithValue("@user_name", cust.Username);
                    cmd.Parameters.AddWithValue("@email", cust.Email);
                    cmd.Parameters.AddWithValue("@password_hash", HashPassword(cust.Password));

                    int rowsAffected = await cmd.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }

        public async Task<Customer?> LoginAsync(string email, string password)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                using (SqlCommand cmd = new SqlCommand("GetAllUsers", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            string storedEmail = reader["email"].ToString()!;
                            string storedPassword = reader["password_hash"].ToString()!;

                            if (storedEmail == email && storedPassword == HashPassword(password))
                            {
                                return new Customer
                                {
                                    UserId = reader["user_id"].ToString()!,
                                    Username = reader["name"].ToString()!,
                                    Email = reader["email"].ToString()!,
                                    Password = storedPassword
                                };
                            }
                        }
                    }
                }
            }
            return null;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
