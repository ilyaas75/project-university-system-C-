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
using System.Xml.Linq;
using Microsoft.VisualBasic.ApplicationServices;

namespace DesingProject
{
    public partial class user : Form
    {
        public user()
        {
            InitializeComponent();
            Showuser();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-H62SVIR\\SQLEXPRESS;Initial Catalog=unDB;Integrated Security=True;");
        private void Showuser()
        {
            con.Open();
            String Query = "select * from users";
            SqlDataAdapter sda = new SqlDataAdapter(Query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            userDGV.DataSource = ds.Tables[0];
            con.Close();


        }
        private void Reset()
        {
            userID.Text = " ";
            userName.Text = " ";
            userPassword.Text = " ";
        }
        private void guna2HtmlLabel7_Click(object sender, EventArgs e)
        {
            user fromuse = new user();
            fromuse.Show();
            this.Hide();
        }

        private void ExSavebtt_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(userName.Text) || string.IsNullOrWhiteSpace(userPassword.Text))
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"Insert into users(name,password)Values(@N,@P)", con);
                    cmd.Parameters.AddWithValue("@N", userName.Text);
                    cmd.Parameters.AddWithValue("@P", userPassword.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("user Added");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    Showuser();
                    Reset();
                }
            }

        }
        int key = 0;
        private void ExEditbtt_Click(object sender, EventArgs e)
        {
            if ( string.IsNullOrWhiteSpace(userName.Text) || string.IsNullOrWhiteSpace(userPassword.Text))
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"update users set  name=@N,password =@P where   user_Id=@Ukey", con);
                    
                    cmd.Parameters.AddWithValue("@N", userName.Text);
                    cmd.Parameters.AddWithValue("@P", userPassword.Text);

                    cmd.Parameters.AddWithValue("@Ukey", key);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("user Updated");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    Showuser();
                    Reset();
                }


            }
        }

        private void ExDaletebtt_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("Select The users");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"Delete From users where user_Id=@Ukey", con);

                    cmd.Parameters.AddWithValue("@Ukey", key);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("user Deleted");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    Showuser();
                    Reset();
                }


            }
        }

        //    private void userDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //    {
        //        userID.Text = userDGV.SelectedRows[0].Cells[1].Value.ToString();
        //        userName.Text = userDGV.SelectedRows[0].Cells[2].Value.ToString();
        //        userPassword.Text = userDGV.SelectedRows[0].Cells[3].Value.ToString();

        //        if (userID.Text == "")
        //        {
        //            key = 0;

        //        }
        //        else
        //        {
        //            key = Convert.ToInt32(userDGV.SelectedRows[0].Cells[0].Value.ToString());
        //        }
        //    }
        //}

        private void userDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.RowIndex >= 0 && e.RowIndex < userDGV.Rows.Count)
            {
                DataGridViewRow selectedRow = userDGV.Rows[e.RowIndex];

                if (selectedRow != null && selectedRow.Cells.Count >= 3) // Ensure cells exist
                {
                    userID.Text = selectedRow.Cells[0].Value.ToString(); // user_Id
                    userName.Text = selectedRow.Cells[1].Value.ToString();
                    userPassword.Text = selectedRow.Cells[2].Value.ToString();

                    if (string.IsNullOrEmpty(userID.Text))
                    {
                        key = 0; // Default value
                    }
                    else
                    {
                        key = Convert.ToInt32(userID.Text); // Parse user_Id
                    }
                }
            }


        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {
            Departments lbl = new Departments();
            lbl.Show();
            this.Hide();
        }

        private void guna2HtmlLabel5_Click(object sender, EventArgs e)
        {
           Fees lbl = new Fees();
            lbl.Show(); 
            this.Hide();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {
            Homes lbl = new Homes();
            lbl.Show();
            this.Hide();
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {
            Students lblform = new Students();
            lblform.Show();
            this.Hide();
        }

        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {
            Proferssore profrom = new Proferssore();
            profrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {
            Courses lblform = new Courses();
            lblform.Show(); 
            this.Hide();
        }

        private void guna2HtmlLabel31_Click(object sender, EventArgs e)
        {
            College lbl = new College();
            lbl.Show();
            this.Hide();
        }

        private void guna2HtmlLabel32_Click(object sender, EventArgs e)
        {
            Class lblfrom = new Class();
            lblfrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel33_Click(object sender, EventArgs e)
        {
            Examination lblf = new Examination();
            lblf.Show();
            this.Hide();
        }

        private void guna2HtmlLabel34_Click(object sender, EventArgs e)
        {
            //Attendance lblf = new Attendance();
            //lblf.Show();
            //this.Hide();

            //Attendance lblf = new Attendance();
            //lblf.Show();
            //lblf.Hide(); // Hide the current 'Attendance' form
            Fees lblf = new Fees();
            lblf.Show();
            this.Hide();

        }

        private void guna2HtmlLabel35_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void userDGV_CellContextMenuStripNeeded(object sender, DataGridViewCellContextMenuStripNeededEventArgs e)
        {

        }

        private void user_Load(object sender, EventArgs e)
        {

        }
    }

    }
