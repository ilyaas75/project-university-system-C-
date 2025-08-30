using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DesingProject
{
    public partial class Students : Form
    {
        public Students()
        {
            InitializeComponent();
            Showstudent();
            GetDepId();
            
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-H62SVIR\\SQLEXPRESS;Initial Catalog=unDB;Integrated Security=True;");
       // get Depid 
        private void GetDepId()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select DepNum from DepartmentTbl", con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("DepNum", typeof(int));
            dt.Load(Rdr);
            stdDepId.ValueMember = "DepNum";
            stdDepId.DataSource = dt;
            con.Close();
        }
        //private void GetDepName()
        //{
        //    con.Open();
        //    String Query = "Select * from DepartmentTb where DepNum " + stdDepId.SelectedValue.ToString() + "";
        //    SqlCommand cmd = new SqlCommand(Query, con);
        //    DataTable dt = new DataTable();
        //    SqlDataAdapter sda = new SqlDataAdapter(cmd);
        //    sda.Fill(dt);
        //    foreach (DataRow dr in dt.Rows)
        //    {
        //        stdDepName.Text = dr["DepName"].ToString();
        //    }
        //    con.Close();
        //}
        //

        //GetName
        private void GetDepName()
        {
            con.Open();
            string Query = "SELECT DepName FROM DepartmentTbl WHERE DepNum = @DepNum";
            SqlCommand cmd = new SqlCommand(Query, con);
            cmd.Parameters.AddWithValue("@DepNum", stdDepId.SelectedValue);

            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);

            sda.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                stdDepName.Text = dt.Rows[0]["DepName"].ToString();
            }

            con.Close();
        }


        //private void GetDepName()
        //{
        //    try
        //    {
        //        con.Open();

        //        string query = "SELECT * FROM DepartmentTb WHERE DepNum = @DepNum";
        //        Console.WriteLine("Query: " + query);

        //        SqlCommand cmd = new SqlCommand(query, con);
        //        cmd.Parameters.AddWithValue("@DepNum", stdDepId.SelectedValue);

        //        DataTable dt = new DataTable();
        //        SqlDataAdapter sda = new SqlDataAdapter(cmd);
        //        sda.Fill(dt);

        //        foreach (DataRow dr in dt.Rows)
        //        {
        //            stdDepName.Text = dr["DepName"].ToString();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine("Error: " + ex.Message);
        //    }
        //    finally
        //    {
        //        con.Close();
        //    }
        //}

        private void Showstudent()
        {
            con.Open();
            String Query = "select * from StudentTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            stdDGV.DataSource = ds.Tables[0];
            con.Close();


        }
        private void Reset()
        {
            stdDepName.Text = " ";
            Std.Text = " ";
            stdGender.SelectedIndex = -1;
            stdPhone.Text = "";
            stdAddress.Text = "";
            stdDepId.SelectedIndex = -1;
        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void Students_Load(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel11_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel8_Click(object sender, EventArgs e)
        {
            College obj = new College();
            obj.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void savebtt_Click(object sender, EventArgs e)
        {
            int currentYear = DateTime.Now.Year;
            if (stdDOB.Value.Year != currentYear)
            {
                MessageBox.Show($"Order date must be within the current year: {currentYear}");
                return;
            }
            
            if (string.IsNullOrWhiteSpace(Std.Text) || string.IsNullOrWhiteSpace(stdAddress.Text) || string.IsNullOrWhiteSpace(stdDepName.Text)|| stdDepId.SelectedIndex ==-1||stdPhone.Text =="" || stdsem.SelectedIndex==-1 ||stdGender.SelectedIndex ==-1)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();
                   
                    SqlCommand cmd = new SqlCommand(@"Insert into StudentTbl(StName,StDOB,StGen,StAddress,StDepID,StDepName,StPhone,Stsem) Values(@SN, @SD, @SG, @SA, @SDI, @SDN, @SP, @SS)", con);
                    cmd.Parameters.AddWithValue("@SN", Std.Text);
                    cmd.Parameters.AddWithValue("@SD", stdDOB.Value.Date);
                    cmd.Parameters.AddWithValue("@SG", stdGender.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@SA", stdAddress.Text);
                    cmd.Parameters.AddWithValue("@SDI", stdDepId.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@SDN", stdDepName.Text);
                    cmd.Parameters.AddWithValue("@SP", stdPhone.Text);
                    cmd.Parameters.AddWithValue("@SS", stdsem.SelectedItem.ToString());
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Student Added Successful");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    Showstudent();
                    Reset();
                }


            }
        }

        private void stdDepId_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetDepName();
        }
        int key = 0;
        private void stdDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Std.Text = stdDGV.SelectedRows[0].Cells[1].Value.ToString();
            stdDOB.Text = stdDGV.SelectedRows[0].Cells[2].Value.ToString();
            stdGender.SelectedItem = stdDGV.SelectedRows[0].Cells[3].Value.ToString();
            stdAddress.Text = stdDGV.SelectedRows[0].Cells[4].Value.ToString();
            stdDepId.SelectedValue = stdDGV.SelectedRows[0].Cells[5].Value.ToString();
            stdDepName.Text = stdDGV.SelectedRows[0].Cells[6].Value.ToString();
            stdPhone.Text = stdDGV.SelectedRows[0].Cells[7].Value.ToString();
            stdsem.SelectedItem = stdDGV.SelectedRows[0].Cells[8].Value.ToString();
            if (Std.Text == "")
            {
                key = 0;
              
            }
            else
            {
                key = Convert.ToInt32(stdDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        //private void Deletebtt_Click(object sender, EventArgs e)
        //{
        //    if (key == 0)
        //    {
        //        MessageBox.Show("Select The Student");
        //    }
        //    else
        //    {
        //        try
        //        {
        //            con.Open();
        //            SqlCommand cmd = new SqlCommand(@"Delete From StudentTbl where StNum=@Skey", con);

        //            cmd.Parameters.AddWithValue("@Skey", key);

        //            cmd.ExecuteNonQuery();
        //            MessageBox.Show("Student Deleted");
        //            con.Close();

        //        }
        //        catch (Exception EX)
        //        {
        //            MessageBox.Show(EX.Message);
        //        }
        //        finally
        //        {
        //            con.Close();
        //            Showstudent();
        //            Reset();
        //        }


        //    }
        //}
        private void Deletebtt_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("Select The Student");
            }
            else
            {
                try
                {
                    con.Open();

                    // Delete related records in FeesTbl first
                    SqlCommand cmdDeleteFees = new SqlCommand(@"DELETE FROM FeesTbl WHERE StNum = @Skey", con);
                    cmdDeleteFees.Parameters.AddWithValue("@Skey", key);
                    cmdDeleteFees.ExecuteNonQuery();

                    // Then delete the student record from StudentTbl
                    SqlCommand cmdDeleteStudent = new SqlCommand(@"DELETE FROM StudentTbl WHERE StNum = @Skey", con);
                    cmdDeleteStudent.Parameters.AddWithValue("@Skey", key);
                    cmdDeleteStudent.ExecuteNonQuery();

                    MessageBox.Show("Student and related fee records deleted successfully");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                    Showstudent();
                    Reset();
                }
            }
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Editbtt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Std.Text) || string.IsNullOrWhiteSpace(stdAddress.Text) || string.IsNullOrWhiteSpace(stdDepName.Text) || stdDepId.SelectedIndex == -1 || stdPhone.Text == "" || stdsem.SelectedIndex == -1 || stdGender.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(@"Update StudentTbl Set StName =@SN,StDOB=@SD,StGen=@SG,StAddress=@SA,StDepID=@SDI,StDepName=@SDN,StPhone= @SP,Stsem=@SS where StNum=@Skey", con);
                    cmd.Parameters.AddWithValue("@SN", Std.Text);
                    cmd.Parameters.AddWithValue("@SD", stdDOB.Value.Date);
                    cmd.Parameters.AddWithValue("@SG", stdGender.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@SA", stdAddress.Text);
                    cmd.Parameters.AddWithValue("@SDI", stdDepId.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@SDN", stdDepName.Text);
                    cmd.Parameters.AddWithValue("@SP", stdPhone.Text);
                    cmd.Parameters.AddWithValue("@SS", stdsem.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@Skey", key);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Student update Successful");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    Showstudent();
                    Reset();
                }


            }
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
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

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {
            Departments obj = new Departments();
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
            user lblf = new user();
            lblf.Show();
            this.Hide();
        }

        private void guna2HtmlLabel32_Click(object sender, EventArgs e)
        {
            Class obj = new Class();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel33_Click(object sender, EventArgs e)
        {
            Examination examForm = new Examination();
            examForm.Show();
            this.Hide();
        }

        private void guna2HtmlLabel34_Click(object sender, EventArgs e)
        {
            Fees AttFrom= new Fees();
            AttFrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {
            Homes obj = new Homes();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel17_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void stdDepId_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void stdDepId_SelectedValueChanged(object sender, EventArgs e)
        {
           
        }
    }
}
