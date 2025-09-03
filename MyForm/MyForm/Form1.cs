using System.Data;
using System.Drawing;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace MyForm
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection(
           "Server=LAPTOP-K80BMT9V;Database=practiceDb;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;");
        public Form1()
        {
            InitializeComponent();
        }

        private bool IsTextBoxEmpty(TextBox tb, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                MessageBox.Show($"{fieldName} cannot be empty.");
                tb.Focus();
                return true;
            }
            return false;
        }

        private bool IsNumber(string input, string fieldName)
        {
            if (!int.TryParse(input, out _))
            {
                MessageBox.Show($"{fieldName} must be a valid number.");
                return false;
            }
            return true;
        }


        private void LoadAllStudents()
        {
            SqlCommand cmd = new SqlCommand("GetAllStudents", con);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadAllStudents();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("GetStudentCount", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            int count = (int)cmd.ExecuteScalar();
            con.Close();

            MessageBox.Show($"Total number of students: {count}");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (IsTextBoxEmpty(textBox1, "ID"))
                return;

            if (!IsNumber(textBox1.Text, "ID"))
                return;

            SqlCommand cmd = new SqlCommand("GetStudentById", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", int.Parse(textBox1.Text));

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                textBox2.Text = dt.Rows[0]["name"].ToString();
                textBox3.Text = dt.Rows[0]["age"].ToString();
            }
            else
            {
                MessageBox.Show("Student not found.");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("GetAllStudents", con);
            cmd.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (IsTextBoxEmpty(textBox2, "Name") || IsTextBoxEmpty(textBox3, "Age"))
                return;

            if (!IsNumber(textBox3.Text, "Age"))
                return;

            SqlCommand cmd = new SqlCommand("AddStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", textBox2.Text);
            cmd.Parameters.AddWithValue("@Age", int.Parse(textBox3.Text));

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Student inserted successfully.");
            LoadAllStudents();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (IsTextBoxEmpty(textBox1, "ID") || IsTextBoxEmpty(textBox2, "Name") || IsTextBoxEmpty(textBox3, "Age"))
                return;

            if (!IsNumber(textBox1.Text, "ID") || !IsNumber(textBox3.Text, "Age"))
                return;

            SqlCommand cmd = new SqlCommand("UpdateStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", int.Parse(textBox1.Text));
            cmd.Parameters.AddWithValue("@Name", textBox2.Text);
            cmd.Parameters.AddWithValue("@Age", int.Parse(textBox3.Text));

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Student updated successfully.");
            LoadAllStudents();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (IsTextBoxEmpty(textBox1, "ID"))
                return;

            if (!IsNumber(textBox1.Text, "ID"))
                return;

            SqlCommand cmd = new SqlCommand("DeleteStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Id", int.Parse(textBox1.Text));

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Student deleted successfully.");
            LoadAllStudents();
        }

        
    }
}
