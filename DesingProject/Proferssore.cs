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
    public partial class Proferssore : Form
    {
        public Proferssore()
        {
            InitializeComponent();
            Showprofer();
            GetDepId();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-H62SVIR\\SQLEXPRESS;Initial Catalog=unDB;Integrated Security=True;");
        private void Departments_Load(object sender, EventArgs e)
        {

        }
        private void GetDepId()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select DepNum from DepartmentTbl", con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("DepNum", typeof(int));
            dt.Load(Rdr);
            ProID.ValueMember = "DepNum";
            ProID.DataSource = dt;
            con.Close();
        }
        
        private void GetDepName()
        {
            con.Open();
            string Query = "SELECT DepName FROM DepartmentTbl WHERE DepNum = @DepNum";
            SqlCommand cmd = new SqlCommand(Query, con);
            cmd.Parameters.AddWithValue("@DepNum", ProID.SelectedValue);

            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);

            sda.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                DepartmentName.Text = dt.Rows[0]["DepName"].ToString();
            }

            con.Close();
        }
        private void Showprofer()
        {
            con.Open();
            String Query = "select * from ProfessorTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            proDGV.DataSource = ds.Tables[0];
            con.Close();


        }
        private void Reset()
        {
            DepartmentName.Text = " ";
            proAddress.Text = " ";
            proGender.SelectedIndex = -1;
            proExperice.Text = "";
            proSalary.Text = "";
            ProID.SelectedIndex = -1;
            proQuali.SelectedIndex = -1;
            proName.Text = "";
        }

        private void Proferssore_Load(object sender, EventArgs e)
        {

        }

        private void prosavebt_Click(object sender, EventArgs e)
        {
            int currentYear = DateTime.Now.Year;
            if (proDOB.Value.Year != currentYear)
            {
                MessageBox.Show($"Order date must be within the current year: {currentYear}");
                return;
            }
            if (string.IsNullOrWhiteSpace(proName.Text) || string.IsNullOrWhiteSpace(proAddress.Text) || string.IsNullOrWhiteSpace(DepartmentName.Text) || ProID.SelectedIndex == -1 || proSalary.Text == "" || proQuali.SelectedIndex == -1 || proGender.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"Insert into ProfessorTbl(PrName,PrDOB,PrGen,PrAdd,PrQual,PrExp,PrDepId,PrDepName,PrSalary) Values(@PN, @PD, @PG, @PA, @PQ, @PE, @PDI, @PDN,@PS)", con);
                    cmd.Parameters.AddWithValue("@PN", proName.Text);
                    cmd.Parameters.AddWithValue("@PD", proDOB.Value.Date);
                    cmd.Parameters.AddWithValue("@PG", proGender.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@PA", proAddress.Text);
                    cmd.Parameters.AddWithValue("@PQ", proQuali.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@PE", proExperice.Text);
                    cmd.Parameters.AddWithValue("@PDI", ProID.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@PDN", DepartmentName.Text);
                    cmd.Parameters.AddWithValue("@PS", proSalary.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show(" Professor Added");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    Showprofer();
                    Reset();
                }


            }
        }

        private void ProID_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetDepName();
        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {
            Departments obj = new Departments();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {
            Students obj = new Students();
            obj.Show();
            this.Hide();
        }
        int key = 0;
        private void proDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            proName.Text = proDGV.SelectedRows[0].Cells[1].Value.ToString();
            proDOB.Text = proDGV.SelectedRows[0].Cells[2].Value.ToString();
            proGender.SelectedItem = proDGV.SelectedRows[0].Cells[3].Value.ToString();
            proAddress.Text = proDGV.SelectedRows[0].Cells[4].Value.ToString();
            proQuali.SelectedItem = proDGV.SelectedRows[0].Cells[5].Value.ToString();
            proExperice.Text = proDGV.SelectedRows[0].Cells[6].Value.ToString();
            ProID.SelectedValue = proDGV.SelectedRows[0].Cells[7].Value.ToString();
            DepartmentName.Text = proDGV.SelectedRows[0].Cells[8].Value.ToString();
            proSalary.Text = proDGV.SelectedRows[0].Cells[9].Value.ToString();
            if (proName.Text == "")
            {
                key = 0;

            }
            else
            {
                key = Convert.ToInt32(proDGV.SelectedRows[0].Cells[0].Value.ToString());
            }
        }

        private void proEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(proName.Text) || string.IsNullOrWhiteSpace(proAddress.Text) || string.IsNullOrWhiteSpace(DepartmentName.Text) || ProID.SelectedIndex == -1 || proSalary.Text == "" || proQuali.SelectedIndex == -1 || proGender.SelectedIndex == -1)
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();
                  
                    SqlCommand cmd = new SqlCommand(@"Update ProfessorTbl Set PrName=@PN,PrDOB=@PD,PrGen= @PG,PrAdd =@PA,PrQual =@PQ,PrExp =@PE,PrDepId =@PDI,PrDepName =@PDN,PrSalary=@PS where PrNum = @Pkey", con);
                    cmd.Parameters.AddWithValue("@PN", proName.Text);
                    cmd.Parameters.AddWithValue("@PD", proDOB.Value.Date);
                    cmd.Parameters.AddWithValue("@PG", proGender.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@PA", proAddress.Text);
                    cmd.Parameters.AddWithValue("@PQ", proQuali.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@PE", proExperice.Text);
                    cmd.Parameters.AddWithValue("@PDI", ProID.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@PDN", DepartmentName.Text);
                    cmd.Parameters.AddWithValue("@PS", proSalary.Text);
                    cmd.Parameters.AddWithValue("@Pkey", key);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show(" Professor Update");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    Showprofer();
                    Reset();
                }


            }

        }

      
        private void proDalete_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("Select The Proferssore");
            }
            else
            {
                try
                {
                    con.Open();

                    // Delete related records in SalaryTbl first
                    SqlCommand cmdDeleteSalary = new SqlCommand(@"DELETE FROM SalaryTbl WHERE PrNum = @Pkey", con);
                    cmdDeleteSalary.Parameters.AddWithValue("@Pkey", key);
                    cmdDeleteSalary.ExecuteNonQuery();

                    // Then delete the professor record from ProfessorTbl
                    SqlCommand cmdDeleteProfessor = new SqlCommand(@"DELETE FROM ProfessorTbl WHERE PrNum = @Pkey", con);
                    cmdDeleteProfessor.Parameters.AddWithValue("@Pkey", key);
                    cmdDeleteProfessor.ExecuteNonQuery();

                    MessageBox.Show("Professor and related salary records deleted successfully");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                    Showprofer();
                    Reset();
                }
            }
        }
        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {
           
            Courses coursesForm = new Courses();
            coursesForm.Show();
            this.Hide();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {
            Homes obj = new Homes();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {
            Courses obj = new Courses();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel5_Click(object sender, EventArgs e)
        {
            Fees feesForm = new Fees();
            feesForm.Show();
            this.Hide(); // Hide the current form after showing the Fees form
        }

        private void guna2HtmlLabel8_Click(object sender, EventArgs e)
        {
            College coll = new College();
            coll.Show();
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
            Examination examfrom = new Examination();
            examfrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel34_Click(object sender, EventArgs e)
        {
           Fees Attfrom = new Fees();
            Attfrom.Show(); 
            this.Hide();
        }

        private void guna2HtmlLabel17_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2HtmlLabel7_Click(object sender, EventArgs e)
        {
            user lblff = new user();
            lblff.Show();
            this.Hide();
        }
    }
}