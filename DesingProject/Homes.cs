using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesingProject
{
    public partial class Homes : Form
    {
        public Homes()
        {
            InitializeComponent();
            countStudent();
            countProfessor();
            counDepartmet();
            countCollege();
            SumIncome();
            Sumsalary();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-H62SVIR\\SQLEXPRESS;Initial Catalog=unDB;Integrated Security=True;");
     
        private void SumIncome()
        {
            con.Open();
            try
            {
                SqlDataAdapter sda = new SqlDataAdapter("SELECT SUM(FAmount) FROM FeesTbl", con);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                {
                    Feelbl.Text = "RS "+ dt.Rows[0][0].ToString();
                }
                else
                {
                    // Handle the case where no sum is returned
                    Feelbl.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
        private void Sumsalary()
        {
            con.Open();
            try
            {
                SqlDataAdapter sda = new SqlDataAdapter("SELECT SUM(PrSalary) FROM SalaryTbl", con);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
                {
                    sallbl.Text = "RS " + dt.Rows[0][0].ToString();
                }
                else
                {
                    // Handle the case where no sum is returned
                    sallbl.Text = "0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
        private void countStudent()
        {
            con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select Count(*) from StudentTbl ", con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            stdlbl.Text = dt.Rows[0][0].ToString();
            con.Close();
        }

        private void countProfessor()
        {
            con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select Count(*) from ProfessorTbl ", con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            faculbl.Text = dt.Rows[0][0].ToString();
            con.Close();
        }
        private void counDepartmet()
        {
            con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select Count(*) from DepartmentTbl ", con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            deplbl.Text = dt.Rows[0][0].ToString();
            con.Close();
        }
        private void countCollege()
        {
            con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("Select Count(*) from CollegeTbl ", con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            colglbl.Text = dt.Rows[0][0].ToString();
            con.Close();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2HtmlLabel32_Click(object sender, EventArgs e)
        {
            Class obj = new Class();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel34_Click(object sender, EventArgs e)
        {
           Fees obj = new Fees();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {
            Students obj = new Students();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {
            Departments obj = new Departments();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {
            Proferssore obj = new Proferssore();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {
            Courses obj = new Courses();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel5_Click(object sender, EventArgs e)
        {
            
            Fees feesForm = new Fees();
            feesForm.Show();
            this.Hide();
        }

        private void guna2HtmlLabel7_Click(object sender, EventArgs e)
        {
            user lblfro = new user();
            lblfro.Show();
            this.Hide();
        }

        private void guna2HtmlLabel31_Click(object sender, EventArgs e)
        {
            College obj = new College();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel33_Click(object sender, EventArgs e)
        {
            Examination ExamFrom = new Examination();
            ExamFrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel35_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {
            Homes obj = new Homes();
            obj.Show();
            this.Hide();
        }

        private void Feelbl_Click(object sender, EventArgs e)
        {
           
        }

        private void Homes_Load(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel29_Click(object sender, EventArgs e)
        {
            Fees obj = new Fees();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel30_Click(object sender, EventArgs e)
        {
            Fees obj = new Fees();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel11_Click(object sender, EventArgs e)
        {
            Students obj = new Students();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel14_Click(object sender, EventArgs e)
        {
            Departments obj = new Departments();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel16_Click(object sender, EventArgs e)
        {
            College obj = new College();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel18_Click(object sender, EventArgs e)
        {

        }

        private void faculbl_Click(object sender, EventArgs e)
        {

        }
    }
}