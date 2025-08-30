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
using System.Xml.Linq;

namespace DesingProject
{
    public partial class Courses : Form
    {
        public Courses()
        {
            InitializeComponent();
            Showcourses();
            GetProfId();
            GetDepId();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-H62SVIR\\SQLEXPRESS;Initial Catalog=unDB;Integrated Security=True;");
        private void GetProfId()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select PrNum from ProfessorTbl ", con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("PrNum", typeof(int));
            dt.Load(Rdr);
            cPfId.ValueMember = "PrNum";
            cPfId.DataSource = dt;
            con.Close();
        }
        
        private void GetprofName()
        {
            con.Open();
            String Query = "SELECT * FROM ProfessorTbl WHERE PrNum = @PrNum";
            SqlCommand cmd = new SqlCommand(Query, con);
            cmd.Parameters.AddWithValue("@PrNum", cPfId.SelectedValue.ToString());
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                cProfessor.Text = dt.Rows[0]["PrName"].ToString();
            }

            con.Close();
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
            cDepId.ValueMember = "DepNum";
            cDepId.DataSource = dt;
            con.Close();
        }
        
        private void GetDepName()
        {
            con.Open();
            String Query = "SELECT * FROM DepartmentTbl WHERE DepNum = @DepNum";
            SqlCommand cmd = new SqlCommand(Query, con);
            cmd.Parameters.AddWithValue("@DepNum", cDepId.SelectedValue.ToString());
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                DepName.Text = dt.Rows[0]["DepName"].ToString();
            }

            con.Close();
        }
        private void Showcourses()
        {
            con.Open();
            String Query = "select * from CourseTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            cDGV.DataSource = ds.Tables[0];
            con.Close();


        }
        private void Reset()
        {
            cName.Text = " ";
            cDH.Text = " ";
            cDepId.SelectedIndex = -1;
            DepName.Text = "";
            cPfId.SelectedIndex = -1;
            cProfessor.Text ="";
            
        }

        private void Courses_Load(object sender, EventArgs e)
        {

        }

        //private void csavebtt_Click(object sender, EventArgs e)
        //{
        //    if (string.IsNullOrWhiteSpace(cName.Text) || string.IsNullOrWhiteSpace(cDH.Text) || string.IsNullOrWhiteSpace(DepName.Text) || cDepId.SelectedIndex == -1 || cPfId.SelectedIndex == -1 || cProfessor.Text==""  )
        //    {
        //        MessageBox.Show("Missing Information");
        //    }
        //    else
        //    {
        //        try
        //        {
        //            con.Open();

        //            SqlCommand cmd = new SqlCommand(@"Insert into CourseTbl(CName,CDuration,CDepId,CDepName,Cprofid,CPrName) Values(@CN, @CDU, @CDID, @CDN, @CPI, @CPN )", con);
        //            cmd.Parameters.AddWithValue("@CN", cName.Text);
        //            cmd.Parameters.AddWithValue("@CDU",cDH.Text );
        //            cmd.Parameters.AddWithValue("@CDID",cDepId.SelectedValue.ToString());
        //            cmd.Parameters.AddWithValue("@CDN", DepName.Text);
        //            cmd.Parameters.AddWithValue("@CPI", cPfId.SelectedValue.ToString());
        //            cmd.Parameters.AddWithValue("@CPN", cProfessor.Text);

        //            cmd.ExecuteNonQuery();
        //            MessageBox.Show("Courses Added");
        //            con.Close();

        //        }
        //        catch (Exception EX)
        //        {
        //            MessageBox.Show(EX.Message);
        //        }
        //        finally
        //        {
        //            con.Close();
        //            Showcourses();
        //            Reset();
        //        }


        //    }
        //}
        private void csavebtt_Click(object sender, EventArgs e)
        {

            if (cName.Text == "" || cDH.Text == "" || DepName.Text == "" ||cDepId.SelectedIndex == -1 || cPfId.SelectedIndex == -1 || cProfessor.Text == "" )
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"Insert into CourseTbl(CName,CDuration,CDepId,CDepName,Cprofid,CPrName)Values(@CN,@CD,@CDepId,@CDepN,@CPId,@CPn)", con);
                    cmd.Parameters.AddWithValue("@CN", cName.Text);
                    cmd.Parameters.AddWithValue("@CD", cDH.Text);
                    cmd.Parameters.AddWithValue("@CDepId", cDepId.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@CDepN", DepName.Text);
                    cmd.Parameters.AddWithValue("@CPId", cPfId.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("CPn", cProfessor.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Courses Added");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    Showcourses();
                    Reset();
                }
            }
        }

        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {
            
            Proferssore professorForm = new Proferssore();
            professorForm.Show();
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

        // Inside the Courses class
        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {
            // Your code logic here
            Proferssore obj = new Proferssore();
            obj.Show();
            this.Hide();

        }

        private void cDepId_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cDepId_SelectionChangeCommitted(object sender, EventArgs e)
        {
           
            GetDepName();
        }

        private void cPfId_SelectionChangeCommitted(object sender, EventArgs e)
        {
            GetprofName();
        }
      
        private void cEditbtt_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(cName.Text) || string.IsNullOrWhiteSpace(cDH.Text) || string.IsNullOrWhiteSpace(cDepId.Text) || cDepId.SelectedIndex == -1 || string.IsNullOrWhiteSpace(DepName.Text) || cPfId.SelectedIndex == -1 || string.IsNullOrWhiteSpace(cProfessor.Text))
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(@"UPDATE CourseTbl SET CName = @CN, CDuration = @CDU, CDepId = @CDID, CDepName = @CDN, Cprofid = @CPI, CPrName = @CPN WHERE CNum = @Ckey", con);
                    cmd.Parameters.AddWithValue("@CN", cName.Text);
                    cmd.Parameters.AddWithValue("@CDU", cDH.Text);
                    cmd.Parameters.AddWithValue("@CDID", cDepId.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@CDN", DepName.Text);
                    cmd.Parameters.AddWithValue("@CPI", cPfId.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@CPN", cProfessor.Text);
                    cmd.Parameters.AddWithValue("@Ckey", key);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Student update");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    Showcourses();
                    Reset();
                }


            }

        }

        private void cDeletebtt_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("Deleted The Courses ");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"Delete From CourseTbl where CNum=@Ckey", con);

                    cmd.Parameters.AddWithValue("@Ckey", key);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Courses Deleted");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    Showcourses();
                    Reset();
                }


            } 

        }
        //int key = 0;
        //private void cDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    cName.Text = cDGV.SelectedRows[0].Cells[1].Value.ToString();
        //    cDH.Text = cDGV.SelectedRows[0].Cells[2].Value.ToString();
        //    cDepId.SelectedValue = cDGV.SelectedRows[0].Cells[3].Value.ToString();
        //    DepName.Text = cDGV.SelectedRows[0].Cells[4].Value.ToString();
        //    cPfId.SelectedValue = cDGV.SelectedRows[0].Cells[5].Value.ToString();
        //    cProfessor.Text = cDGV.SelectedRows[0].Cells[6].Value.ToString();

        //    if (cName.Text == "")
        //    {
        //        key = 0;

        //    }
        //    else
        //    {
        //        key = Convert.ToInt32(cDGV.SelectedRows[0].Cells[0].Value.ToString());
        //    }
        //}
        int key = 0;

        //private void cDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (e.RowIndex >= 0 && e.RowIndex < cDGV.Rows.Count)
        //    {
        //        DataGridViewRow row = cDGV.Rows[e.RowIndex];

        //        cName.Text = row.Cells[1].Value.ToString();
        //        cDH.Text = row.Cells[2].Value.ToString();
        //        cDepId.Text = row.Cells[3].Value.ToString(); // Assuming this is a text field, not a combobox
        //        DepName.Text = row.Cells[4].Value.ToString();
        //        cPfId.Text = row.Cells[5].Value.ToString(); // Assuming this is a text field, not a combobox
        //        cProfessor.Text = row.Cells[6].Value.ToString();

        //        if (string.IsNullOrEmpty(cName.Text))
        //        {
        //            key = 0;
        //        }
        //        else
        //        {
        //            if (int.TryParse(row.Cells[0].Value.ToString(), out int parsedKey))
        //            {
        //                key = parsedKey;
        //            }
        //            else
        //            {
        //                key = 0; // Set a default value or handle the error as needed
        //                MessageBox.Show("Invalid key format. Setting key to 0.");
        //            }
        //        }
        //    }
        //}
        private void cDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < cDGV.Rows.Count)
            {
                DataGridViewRow row = cDGV.Rows[e.RowIndex];

                cName.Text = row.Cells[1].Value?.ToString() ?? "";
                cDH.Text = row.Cells[2].Value?.ToString() ?? "";
                cDepId.Text = row.Cells[3].Value?.ToString() ?? "";
                DepName.Text = row.Cells[4].Value?.ToString() ?? "";
                cPfId.Text = row.Cells[5].Value?.ToString() ?? "";
                cProfessor.Text = row.Cells[6].Value?.ToString() ?? "";

                if (string.IsNullOrEmpty(cName.Text))
                {
                    key = 0;
                }
                else
                {
                    if (int.TryParse(row.Cells[0].Value?.ToString(), out int parsedKey))
                    {
                        key = parsedKey;
                    }
                    else
                    {
                        key = 0; // Set a default value or handle the error as needed
                        MessageBox.Show("Invalid key format. Setting key to 0.");
                    }
                }
            }
        }

        private void guna2HtmlLabel5_Click(object sender, EventArgs e)
        {
          
            Fees feesForm = new Fees();
            feesForm.Show();
            this.Hide(); // Hide the current form after showing the Fees form
        }

        private void guna2HtmlLabel31_Click(object sender, EventArgs e)
        {
            //College obj = new College();
            //obj.Show();
            //this.Hide();
            College collegeForm = new College();
            collegeForm.Show();
            this.Hide(); // Hide the current form after showing the College form
        }

        private void guna2HtmlLabel32_Click(object sender, EventArgs e)
        {
            Class obj = new Class();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel33_Click(object sender, EventArgs e)
        {
            Examination obj = new Examination();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel34_Click(object sender, EventArgs e)
        {
            Fees obj = new Fees();
            obj.Show(); 
            this.Hide();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {
            Homes obj = new Homes();
            obj.Show();
            this.Hide();
        }

        private void guna2HtmlLabel35_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void guna2HtmlLabel7_Click(object sender, EventArgs e)
        {
            user lblf = new user();
            lblf.Show();
            this.Hide();
        }
    }
}
