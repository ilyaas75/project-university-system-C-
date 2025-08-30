using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesingProject
{
    public partial class College : Form
    {
        public College()
        {
            InitializeComponent();
            ShowCollege();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-H62SVIR\\SQLEXPRESS;Initial Catalog=unDB;Integrated Security=True;");
        private void Departments_Load(object sender, EventArgs e)
        {

        }
        private void ShowCollege()
        {
            con.Open();
            String Query = "select * from CollegeTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            colDGV.DataSource = ds.Tables[0];
            con.Close();


        }
        private void Reset()
        {
            colName.Text = " ";
            colCity.SelectedIndex = -1;
            colPrinciple.Text = " ";
            key = 0;
        }

        private void gunaComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void colSavebtt_Click(object sender, EventArgs e)
        {
            int currentYear = DateTime.Now.Year;
            if (colDate.Value.Year != currentYear)
            {
                MessageBox.Show($"Order date must be within the current year: {currentYear}");
                return;
            }
            if (colName.Text == "" || colPrinciple.Text == "" || colCity.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"Insert into CollegeTbl(CoName,CoCity,CoDate,CPrinciple)Values(@COLN,@CoCi,@CDATE,@CPRIC)", con);
                    cmd.Parameters.AddWithValue("@COLN", colName.Text);
                    cmd.Parameters.AddWithValue("@CoCi", colCity.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@CDATE", colDate.Value.Date);
                    cmd.Parameters.AddWithValue("@CPRIC", colPrinciple.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("College Added");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    ShowCollege();
                    Reset();
                }
            }
        }
        int key = 0;
        private void colDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            colName.Text = colDGV.SelectedRows[0].Cells[1].Value.ToString();
            colCity.SelectedItem = colDGV.SelectedRows[0].Cells[2].Value.ToString();
            colPrinciple.Text = colDGV.SelectedRows[0].Cells[3].Value.ToString();
            //colDate.Text = colDGV.SelectedRows[0].Cells[4].Value.ToString();
            if (colName.Text == "")
            {
                key = 0;

            }
            else
            {
                key = Convert.ToInt32(colDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void colDeletebtt_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("Select The College");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"Delete From CollegeTbl where CoNum=@Dkey", con);

                    cmd.Parameters.AddWithValue("@Dkey", key);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("College Deleted");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    ShowCollege();
                    Reset();
                }

            }
        }

        private void colEditbtt_Click(object sender, EventArgs e)
        {
            if (colName.Text == "" || colPrinciple.Text == "" || colCity.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@" update CollegeTbl set CoName=@COLN,CoCity=@CoCi,CoDate=@CDATE,CPrinciple=@CPRIC where CoNum=@key", con);
                    cmd.Parameters.AddWithValue("@COLN", colName.Text);
                    cmd.Parameters.AddWithValue("@CoCi", colCity.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@CDATE", colDate.Value.Date);
                    cmd.Parameters.AddWithValue("@CPRIC", colPrinciple.Text);
                    cmd.Parameters.AddWithValue("@key", key);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("College update");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    ShowCollege();
                    Reset();
                }
            }
        }

        private void guna2HtmlLabel5_Click(object sender, EventArgs e)
        {
            //Fees obj = new Fees();
            //obj.Show();
            //this.Hide();
            Fees feesForm = new Fees();
            feesForm.Show();
            this.Hide(); // Hide the current form after showing the Fees form
        }

        private void guna2HtmlLabel8_Click(object sender, EventArgs e)
        {
            Fees obj = new Fees();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {
            //Courses obj = new Courses();
            //obj.Show();
            //this.Hide();
            Courses coursesForm = new Courses();
            coursesForm.Show();
            this.Hide(); // Hide the current form after showing the Courses form
        }

        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {
            Proferssore pro = new Proferssore();
            pro.Show();
            this.Hide();
        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {
            Departments departmentsForm = new Departments();
            departmentsForm.Show();
            this.Hide();
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {
            Students studentsForm = new Students();
            studentsForm.Show();
            this.Hide();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {
            Homes homesForm = new Homes();
            homesForm.Show();
            this.Hide();
        }

        private void guna2HtmlLabel32_Click(object sender, EventArgs e)
        {
            Class @class = new Class();
            @class.Show();
            this.Hide();
        }

        private void guna2HtmlLabel33_Click(object sender, EventArgs e)
        {
            Examination examinationForm = new Examination();
            examinationForm.Show();
            this.Hide();
        }

        private void guna2HtmlLabel34_Click(object sender, EventArgs e)
        {
            Fees AttFrom = new Fees();
            AttFrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel17_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2HtmlLabel7_Click(object sender, EventArgs e)
        {
            user lblfrom = new user(); 
            lblfrom.Show();
            this.Hide();
        }

        private void College_Load(object sender, EventArgs e)
        {

        }
    }
}
