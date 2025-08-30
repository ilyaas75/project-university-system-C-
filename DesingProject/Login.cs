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
using System.Data.SqlClient;


namespace DesingProject
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-H62SVIR\\SQLEXPRESS;Initial Catalog=unDB;Integrated Security=True;");
        SqlCommand cmd;
        SqlDataReader dr;
        //private void loginbtt_Click(object sender, EventArgs e)
        //{
        //    cmd = new SqlCommand("Select * from  users  name =@name and password=@Password", con);
        //    cmd.Parameters.AddWithValue("@name", userName.Text);
        //    cmd.Parameters.AddWithValue("@name", Password.Text);
        //    con.Open();
        //    dr = cmd.ExecuteReader();
        //    if (dr.HasRows)
        //    {
        //        MessageBox.Show("Enter both user Name and Passord");
        //        Homes obj = new Homes();
        //        obj.Show();
        //        this.Hide();
        //    }


        //    else
        //    {
        //        MessageBox.Show("Inccorrect userName & password ");
        //        userName.Text = "";
        //        Password.Text = "";
        //        userName.Focus();
        //    }
        //    con.Close();
        //}
        private void loginbtt_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand("SELECT * FROM users WHERE name = @name AND password = @Password", con);
            cmd.Parameters.AddWithValue("@name", userName.Text);
            cmd.Parameters.AddWithValue("@Password", Password.Text); // Changed parameter name to @Password
            con.Open();
            dr = cmd.ExecuteReader();
            if (dr.HasRows)
            {
                userName.ForeColor = Color.Green;
                Password.ForeColor = Color.Green;
                MessageBox.Show("Successeful");
                Homes obj = new Homes();
                obj.Show();
                this.Hide();
            }
            else
            {

                MessageBox.Show("Incorrect userName & password faild");

                userName.Text = "";
                Password.Text = "";
                userName.Focus();
            }
            con.Close();
        }
        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {
            userName.Text = "";
            Password.Text = "";
            userName.Focus();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {

                Password.UseSystemPasswordChar = false;
            }
            else
            {
                Password.UseSystemPasswordChar = true;
            }


        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {

        }
    }

}

