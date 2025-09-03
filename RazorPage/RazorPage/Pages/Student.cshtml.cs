using Microsoft.AspNetCore.Mvc.RazorPages;
using RazorPage.Models;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using System.Data;

namespace RazorPage.Pages
{
    public class StudentModel : PageModel
    {
        public List<Student> Students { get; set; } = new List<Student>();

        [BindProperty]
        public int Id { get; set; }
        [BindProperty]
        public string Name { get; set; }
        [BindProperty]
        public int Age { get; set; }

        [BindProperty]
        public string Message { get; set; }

        private readonly string connectionString =
            "Server=LAPTOP-K80BMT9V;Database=practiceDb;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;";

        public void Load()
        {
            Students.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, Name, Age FROM Students";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Students.Add(new Student
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["Name"].ToString(),
                            Age = Convert.ToInt32(reader["Age"])
                        });
                    }
                }
            }
        }

        public void OnGet()
        {
            Load();
        }

        public void OnPost()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("AddStudent", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@name", Name);
                    cmd.Parameters.AddWithValue("@age", Age);

                    int rows = cmd.ExecuteNonQuery();
                    Message = rows > 0 ? "Record Inserted" : "Insert failed";
                }
            }

            Load();
        }
    }
}
