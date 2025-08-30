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
    public partial class Fees : Form
    {
        public Fees()
        {
            InitializeComponent();
            ShowFees();
            GetstdId();
            ShowSalary();
            GetProfId();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-H62SVIR\\SQLEXPRESS;Initial Catalog=unDB;Integrated Security=True;");
        private void Departments_Load(object sender, EventArgs e)
        {

        }
        private void ShowFees()
        {
            con.Open();
            String Query = "select * from FeesTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            FeesDGV.DataSource = ds.Tables[0];
            con.Close();


        }
        private void ShowSalary()
        {
            con.Open();
            String Query = "select * from SalaryTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            SalarDVG.DataSource = ds.Tables[0];
            con.Close();


        }
        private void Reset()
        {
            SalAmount.Text = " ";
            ProfId.SelectedIndex = -1;
            ProfName.Text = " ";
        }
        private void ResetSalary()
        {
            stName.Text = " ";
            stId.SelectedIndex = -1;
            stdDepName.Text = " ";
        }
        private void GetstdId()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select StNum from StudentTbl", con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("StNum", typeof(int));
            dt.Load(Rdr);
            stId.ValueMember = "StNum";
            stId.DataSource = dt;
            con.Close();
        }
        private void GetstName()
        {
            {
                con.Open();
                try
                {
                    String Query = "SELECT * FROM StudentTbl WHERE StNum = @StNum";
                    SqlCommand cmd = new SqlCommand(Query, con);
                    cmd.Parameters.AddWithValue("@StNum", stId.SelectedValue);

                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        DataRow dr = dt.Rows[0];
                        stdDepName.Text = dr["stDepName"].ToString();
                        stName.Text = dr["StName"].ToString();
                    }
                    else
                    {
                        // Handle the case where no records are found for the selected student ID
                        MessageBox.Show("No student found for the selected ID.");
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
        }
        private void GetProfId()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select PrNum from ProfessorTbl", con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("PrNum", typeof(int));
            dt.Load(Rdr);
            ProfId.ValueMember = "PrNum";
            ProfId.DataSource = dt;
            con.Close();
        }
        private void GetProfName()
        {
            {
                con.Open();
                try
                {
                    String Query = "SELECT * FROM ProfessorTbl WHERE PrNum = @PrNum";
                    SqlCommand cmd = new SqlCommand(Query, con);
                    cmd.Parameters.AddWithValue("@PrNum", ProfId.SelectedValue);

                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        DataRow dr = dt.Rows[0];
                        ProfName.Text = dr["PrName"].ToString();
                        SalAmount.Text = dr["PrSalary"].ToString();
                    }
                    else
                    {
                        // Handle the case where no records are found for the selected student ID
                        MessageBox.Show("No student found for the selected ID.");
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
        }
        private void Fees_Load(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel14_Click(object sender, EventArgs e)
        {

        }

        private void stdPaybttn_Click(object sender, EventArgs e)
        {
            if (stName.Text == "" || feeAmount.Text == "" || stdDepName.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"Insert into FeesTbl(StNum,StName,StDep,FPeriod,FAmount,PayDate )Values(@SNU,@SNA,@SD,@FP,@FA,@PD)", con);
                    cmd.Parameters.AddWithValue("@SNU", stId.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@SNA", stName.Text);
                    cmd.Parameters.AddWithValue("@SD", stdDepName.Text);
                    cmd.Parameters.AddWithValue("@FP", feesSm.SelectedItem);
                    cmd.Parameters.AddWithValue("@FA", feeAmount.Text);
                    cmd.Parameters.AddWithValue("@PD", DateTime.Today.Date);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Fees Paye");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    ShowFees();
                    Reset();
                }
            }
        }

        private void stId_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetstName();
        }
        int key = 0;
        private void FeesDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            stName.Text = FeesDGV.SelectedRows[0].Cells[1].Value.ToString();
            feeAmount.Text = FeesDGV.SelectedRows[0].Cells[2].Value.ToString();
            stdDepName.Text = FeesDGV.SelectedRows[0].Cells[3].Value.ToString();
            if (stName.Text == "")
            {
                key = 0;

            }
            else
            {
                key = Convert.ToInt32(FeesDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private string connectionString = ("Data Source=DESKTOP-H62SVIR\\SQLEXPRESS;Initial Catalog=unDB;Integrated Security=True;");


        private int GetNextSNum()
        {
            int nextSNum = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand cmd = new SqlCommand("SELECT MAX(SNum) FROM SalaryTbl", connection);
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                    {
                        nextSNum = Convert.ToInt32(result) + 1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while retrieving next SNum: " + ex.Message);
            }

            return nextSNum;
        }

        private void salPaybtt_Click(object sender, EventArgs e)
        {
            int currentYear = DateTime.Now.Year;
            if (salDate.Value.Year != currentYear)
            {
                MessageBox.Show($"Order date must be within the current year: {currentYear}");
                return;
            }
            if (SalAmount.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                int sNumValue = GetNextSNum();
                String Period = salDate.Value.Date.Month.ToString() + "/" + salDate.Value.Date.Year.ToString();

                try
                {
                    using (SqlConnection con = new SqlConnection(connectionString))
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand(@"Insert into SalaryTbl(SNum, PrNum, PrName, PrSalary, SPeriod, SPDate) 
                                                        Values(@SNum, @PNU, @PN, @PSLry, @SPR, @SPD)", con);
                        cmd.Parameters.AddWithValue("@SNum", sNumValue);
                        cmd.Parameters.AddWithValue("@PNU", ProfId.SelectedValue.ToString());
                        cmd.Parameters.AddWithValue("@PN", ProfName.Text);
                        cmd.Parameters.AddWithValue("@PSLry", SalAmount.Text);
                        cmd.Parameters.AddWithValue("@SPR", Period);
                        cmd.Parameters.AddWithValue("@SPD", DateTime.Today.Date);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Salary Paid");
                        ShowSalary();
                        ResetSalary();
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("SQL Server Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }


        //private void salPaybtt_Click(object sender, EventArgs e)
        //{

        //    if (SalAmount.Text == "")
        //    {
        //        MessageBox.Show("Missing Information");
        //    }
        //    else

        //    {
        //        String Period = salDate.Value.Date.Month.ToString() + "/" + salDate.Value.Date.Year.ToString();

        //        try
        //        {
        //            con.Open();
        //            SqlCommand cmd = new SqlCommand(@"Insert into SalaryTbl(PrNum,PrName,PrSalary,SPeriod,SPDate )Values(@PNU,@PN,@PSLry,@SPR,@SPD)", con);

        //            cmd.Parameters.AddWithValue("@PNU", ProfId.SelectedValue.ToString());
        //            cmd.Parameters.AddWithValue("@PN", ProfName.Text);
        //            cmd.Parameters.AddWithValue("@PSLry", SalAmount.Text);
        //            cmd.Parameters.AddWithValue("@SPR", Period);
        //            cmd.Parameters.AddWithValue("@SPD", DateTime.Today.Date);

        //            cmd.ExecuteNonQuery();
        //            MessageBox.Show("Salary Paye");
        //            con.Close();

        //        }
        //        catch (Exception EX)
        //        {
        //            MessageBox.Show(EX.Message);
        //        }
        //        finally
        //        {
        //            con.Close();
        //            ShowSalary();
        //            ResetSalary();
        //        }
        //    }
        //}






        private void ProfId_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetProfName();
        }

        private void salResetbtt_Click(object sender, EventArgs e)
        {
            ResetSalary();
        }

        private void stdbttnReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {
            //Students obj = new Students();
            //obj.Show();
            //obj.Hide();
            Students studentsForm = new Students();
            studentsForm.Show();
            this.Hide();

        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {
            //Departments obj = new Departments();
            //obj.Show();
            //obj.Hide();
            Departments departmentsForm = new Departments();
            departmentsForm.Show();
            this.Hide(); // Hide the current form after showing the Departments form
        }

        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {
            //Proferssore obj = new Proferssore();
            //obj.Show();
            //obj.Hide();
            Proferssore professorForm = new Proferssore();
            professorForm.Show();
            this.Hide();
        }

        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {
            //Courses obj = new Courses();
            //obj.Show();
            //obj.Hide();
            // Open the Courses form
            Courses coursesForm = new Courses();
            coursesForm.Show();
            this.Hide(); // Hide the current form after showing the Courses form
        }

        private void guna2HtmlLabel5_Click(object sender, EventArgs e)
        {
            Students obj = new Students();
            obj.Show(); 
            obj.Hide();
        }

        private void guna2HtmlLabel8_Click(object sender, EventArgs e)
        {
            //College obj = new College();
            //obj.Show();
            //obj.Hide();
            College collegeForm = new College();
            collegeForm.Show();
            this.Hide();
        }

        private void guna2HtmlLabel32_Click(object sender, EventArgs e)
        {
           
            Class classForm = new Class(); // Rename your form class to something like MyClass
            classForm.Show();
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
            Fees AttFrom = new Fees();
            AttFrom.Show();
           this.Hide();
        }

        private void SalarDVG_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < SalarDVG.Rows.Count)
            {
                ProfId.Text = SalarDVG.Rows[e.RowIndex].Cells["PrNum"].Value?.ToString();
                ProfName.Text = SalarDVG.Rows[e.RowIndex].Cells["PrName"].Value?.ToString();
                SalAmount.Text = SalarDVG.Rows[e.RowIndex].Cells["PrSalary"].Value?.ToString();

                if (ProfId.Text == "")
                {
                    key = 0;
                }
                else
                {
                    key = Convert.ToInt32(SalarDVG.Rows[e.RowIndex].Cells["Id"].Value);
                }
            }
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {
            //Homes obj = new Homes();
            //obj.Show();
            //obj.Hide();
        }

        private void guna2HtmlLabel1_Click_1(object sender, EventArgs e)
        {
            
            Homes homesForm = new Homes();
            homesForm.Show();
            this.Hide();
        }

        private void guna2HtmlLabel7_Click(object sender, EventArgs e)
        {
          user lbl = new user();
            lbl.Show();
            this.Hide();
        }

        private void guna2HtmlLabel35_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox7_Click(object sender, EventArgs e)
        {

        }
    }
    }

