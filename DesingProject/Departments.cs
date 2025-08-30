using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace DesingProject
{
    public partial class Departments : Form
    {
        public Departments()
        {
            InitializeComponent();
            ShowDep();
        }

        SqlConnection con = new SqlConnection("Data Source=DESKTOP-H62SVIR\\SQLEXPRESS;Initial Catalog=unDB;Integrated Security=True;");
        private void Departments_Load(object sender, EventArgs e)
        {

        }
        private void ShowDep()
        {
            con.Open();
            String Query = "select * from DepartmentTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            DepDGV.DataSource = ds.Tables[0];
            con.Close();
           

        }
        private void Reset()
        {
            DepartmentName.Text = " ";
            DepIntake.Text = " ";
            DepFees.Text = " ";
        }
        private void Savebtt_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(DepartmentName.Text) || string.IsNullOrWhiteSpace(DepIntake.Text) || string.IsNullOrWhiteSpace(DepFees.Text))
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"Insert into DepartmentTbl(DepName,DepIntake,DepFees)Values(@DN,@DI,@DF)", con);
                    cmd.Parameters.AddWithValue("@DN", DepartmentName.Text);
                    cmd.Parameters.AddWithValue("@DI", DepIntake.Text);
                    cmd.Parameters.AddWithValue("@DF", DepFees.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Department Added");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    ShowDep();
                    Reset();
                }

                
            }
        }
        int key = 0;
        private void DepDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DepartmentName.Text = DepDGV.SelectedRows[0].Cells[1].Value.ToString();
            DepIntake.Text = DepDGV.SelectedRows[0].Cells[2].Value.ToString();
            DepFees.Text = DepDGV.SelectedRows[0].Cells[3].Value.ToString();
            if(DepartmentName.Text == "") {
                key = 0;
                
            }
            else
            {
                key = Convert.ToInt32(DepDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void Editbtt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(DepartmentName.Text) || string.IsNullOrWhiteSpace(DepIntake.Text) || string.IsNullOrWhiteSpace(DepFees.Text))
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"update DepartmentTbl set DepName=@DN,DepIntake=@DI,DepFees=@DF where DepNum=@Dkey", con);
                    cmd.Parameters.AddWithValue("@DN", DepartmentName.Text);
                    cmd.Parameters.AddWithValue("@DI", DepIntake.Text);
                    cmd.Parameters.AddWithValue("@DF", DepFees.Text);
                    cmd.Parameters.AddWithValue("@Dkey", key);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Department Updated");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    ShowDep();
                    Reset();
                }


            }
        
    }

        private void Deletebtt_Click(object sender, EventArgs e)
        {
            
            if (key == 0)
            {
                MessageBox.Show("Select a Department to delete");
            }
            else
            {
                try
                {
                    con.Open();

                    // Delete related records in the StudentTbl table first
                    SqlCommand deleteRelatedStudentsCmd = new SqlCommand(@"DELETE FROM StudentTbl WHERE StDepID = @Dkey", con);
                    deleteRelatedStudentsCmd.Parameters.AddWithValue("@Dkey", key);
                    deleteRelatedStudentsCmd.ExecuteNonQuery();

                    // Delete related records in the ClassTbl table
                    SqlCommand deleteRelatedClassesCmd = new SqlCommand(@"DELETE FROM ClassTbl WHERE DepNum = @Dkey", con);
                    deleteRelatedClassesCmd.Parameters.AddWithValue("@Dkey", key);
                    deleteRelatedClassesCmd.ExecuteNonQuery();

                    // Delete related records in the CourseTbl table
                    SqlCommand deleteRelatedCoursesCmd = new SqlCommand(@"DELETE FROM CourseTbl WHERE CDepId = @Dkey", con);
                    deleteRelatedCoursesCmd.Parameters.AddWithValue("@Dkey", key);
                    deleteRelatedCoursesCmd.ExecuteNonQuery();

                    // Then delete the department from DepartmentTbl
                    SqlCommand deleteDepartmentCmd = new SqlCommand(@"DELETE FROM DepartmentTbl WHERE DepNum = @Dkey", con);
                    deleteDepartmentCmd.Parameters.AddWithValue("@Dkey", key);
                    deleteDepartmentCmd.ExecuteNonQuery();

                    MessageBox.Show("Department Deleted");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                    ShowDep();
                    Reset();
                }
            }}

            private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {
            Students obj = new Students();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {
            Students obj = new Students();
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

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {
            Homes obj = new Homes();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel5_Click(object sender, EventArgs e)
        {
           
            Fees feesForm = new Fees();
            feesForm.Show();
            this.Hide();
        }

        private void guna2HtmlLabel8_Click(object sender, EventArgs e)
        {
            College obj = new College();
            obj.Show();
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
            Examination ExamFrom = new Examination();
            ExamFrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel34_Click(object sender, EventArgs e)
        {
            Fees Attfrom = new Fees();
            Attfrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel35_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2HtmlLabel7_Click(object sender, EventArgs e)
        {
            user lbb = new user();
            lbb.Show();
            this.Hide();
        }
    }
}
