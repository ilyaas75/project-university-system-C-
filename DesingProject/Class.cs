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
using static System.ComponentModel.Design.ObjectSelectorEditor;
//using System.Data.SqlClient;

namespace DesingProject
{
    public partial class Class : Form
    {
        public Class()
        {
            InitializeComponent();
            ShowClass();
            GetclDepId();
            GetclProsfId();
            
        }

        SqlConnection con = new SqlConnection("Data Source=DESKTOP-H62SVIR\\SQLEXPRESS;Initial Catalog=unDB;Integrated Security=True;");

        private void ShowClass()
        {
            con.Open();
            String Query = "select * from ClassTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            classDGV.DataSource = ds.Tables[0];
            con.Close();


        }
        private void Reset()
        {

            clasId.Text = " ";
            clsName.Text = " ";
            classProfId.SelectedIndex = -1;
            clasDepId.SelectedIndex = -1;
            classRom.SelectedIndex = -1;
        }
        private void GetclDepId()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select DepNum from DepartmentTbl", con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("DepNum", typeof(int));
            dt.Load(Rdr);
            clasDepId.ValueMember = "DepNum";
            clasDepId.DataSource = dt;
            con.Close();
        }
       
        private void GetclProsfId()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Select PrNum from ProfessorTbl", con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Columns.Add("PrNum", typeof(int));
            dt.Load(Rdr);
            classProfId.ValueMember = "PrNum";
            classProfId.DataSource = dt;
            con.Close();
        }

        private void Class_Load(object sender, EventArgs e)
        {

        }

        private void claasSavebtt_Click(object sender, EventArgs e)
        {
            if (clasId.Text == "" || clsName.Text == "" || clasDepId.SelectedIndex == -1 || classProfId.SelectedIndex == -1 || classRom.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"Insert into ClassTbl  (clsName,DepNum,ProfNum ,RoomNum) Values(@clsN,@DN,@PN,@RN)", con);
                    cmd.Parameters.AddWithValue("@clsN", clsName.Text);
                    cmd.Parameters.AddWithValue("@DN", clasDepId.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@PN", classProfId.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@RN", classRom.SelectedItem);



                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Class Added");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    ShowClass();
                    Reset();
                }
            }
        }
        int key = 0;
        private void classDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (classDGV.SelectedRows.Count == 0 || classDGV.SelectedRows[0].Cells.Count < 5)
            {
                
                return;
            }

            clasId.Text = classDGV.SelectedRows[0].Cells[0].Value.ToString();
            clsName.Text = classDGV.SelectedRows[0].Cells[1].Value.ToString();
            clasDepId.SelectedValue = classDGV.SelectedRows[0].Cells[2].Value.ToString();
            classProfId.Text = classDGV.SelectedRows[0].Cells[3].Value.ToString();
            classRom.Text = classDGV.SelectedRows[0].Cells[4].Value.ToString();

            if (string.IsNullOrEmpty(clasId.Text))
            {
                key = 0;
            }
            else
            {
                if (int.TryParse(classDGV.SelectedRows[0].Cells[0].Value?.ToString(), out int result))
                {
                    key = result;
                }
                else
                {
                    MessageBox.Show("Invalid key value. Unable to convert to integer.");
                    key = 0;
                }
            }

            // Set the selected value of classProfId (ComboBox) based on the cell value
            string cellValue = classDGV.SelectedRows[0].Cells[1].Value?.ToString();
            if (cellValue != null)
            {
                foreach (var item in classProfId.Items)
                {
                    if ((item as DataRowView)?.Row[0].ToString() == cellValue)
                    {
                        classProfId.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void classEditbtt_Click(object sender, EventArgs e)
        {
           
           

            if (string.IsNullOrEmpty(clasId.Text) || string.IsNullOrEmpty(clsName.Text) || clasDepId.SelectedIndex == -1 || classProfId.SelectedIndex == -1 || string.IsNullOrEmpty(classRom.Text))
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(@"UPDATE ClassTbl SET clsName=@clsN,DepNum = @DN, ProfNum = @PN, RoomNum = @RN WHERE ClNum = @CLkey", con);

                    // Assuming ClNum is the primary key of the ClassTbl table
                    cmd.Parameters.AddWithValue("@clsN", clsName.Text);
                    cmd.Parameters.AddWithValue("@DN", clasDepId.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@PN", classProfId.SelectedValue.ToString());
                    cmd.Parameters.AddWithValue("@RN", classRom.Text); // Corrected to use classRom.Text
                    cmd.Parameters.AddWithValue("@CLkey", clasId.Text); // Corrected parameter name

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Class updated");
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                    ShowClass(); // Assuming this method shows the updated class data
                    Reset();     // Assuming this method resets the form for new input
                }
            }
        }

        //    private void classDeletedbtt_Click(object sender, EventArgs e)
        //{
        //    if (key == 0)
        //    {
        //        MessageBox.Show("Select The a Class to delete");

        //    }
        //    else
        //    {
        //        try
        //        {
        //            con.Open();
        //            SqlCommand cmd = new SqlCommand(@"Delete From ClassTbl where ClNum=@CLkey", con);

        //            cmd.Parameters.AddWithValue("@CLkey", key);

        //            cmd.ExecuteNonQuery();
        //            MessageBox.Show("Class Deleted");
        //            con.Close();

        //        }
        //        catch (Exception EX)
        //        {
        //            MessageBox.Show(EX.Message);
        //        }
        //        finally
        //        {
        //            con.Close();
        //            ShowClass();
        //            Reset();
        //        }
        //    }
        //}
        private void classDeletedbtt_Click(object sender, EventArgs e)
        {
            
            if (key == 0)
            {
                MessageBox.Show("Select The class");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"DELETE FROM ClassTbl WHERE ClNum = @CLkey", con);

                    cmd.Parameters.AddWithValue("@CLkey", key);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("class Deleted");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    ShowClass();
                    Reset();
                }
            }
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

        private void guna2HtmlLabel8_Click(object sender, EventArgs e)
        {
            College obj = new College();
            obj.Show();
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
            Fees AttFrom = new Fees();
            AttFrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {
            Homes homes = new Homes();
            homes.Show();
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
