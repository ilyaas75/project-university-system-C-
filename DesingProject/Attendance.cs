using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.ApplicationServices;
using System.Data.SqlClient;


namespace DesingProject
{
    public partial class Attendance : Form
    {
        private bool okay;
        public Attendance()
        {
            InitializeComponent();
            AttDGV.Columns["Column1"].Visible=false;
            AttDGV.Columns["Column5"].Visible = false;
            


        }

        SqlConnection con = new SqlConnection("Data Source=DESKTOP-H62SVIR\\SQLEXPRESS;Initial Catalog=unDB;Integrated Security=True;");
        
        private void guna2HtmlLabel33_Click(object sender, EventArgs e)
        {
            Examination exFrom = new Examination();
            exFrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel32_Click(object sender, EventArgs e)
        {
           Class clFrom = new Class();
            clFrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel8_Click(object sender, EventArgs e)
        {
            College collFrom = new College();
            collFrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel5_Click(object sender, EventArgs e)
        {
            Fees feefrom = new Fees();
            feefrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {
            Courses coursefrom = new Courses();
            coursefrom.Show(); 
            this.Hide();
        }

        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {
            Proferssore profrom = new Proferssore();
            profrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {
            Departments departmentsfrom = new Departments();
            departmentsfrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {
            Students studentfrom = new Students();
            studentfrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {
            Homes homesfrom = new Homes();
            homesfrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel35_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Attendance_Load(object sender, EventArgs e)
        {

        }

        private void comClasName_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }
        //private void ConfigureDataGridView()
        //{
        //    // Set DataGridView properties for better user experience
        //    AttDGV.AutoGenerateColumns = false;

        //    // Add columns programmatically
        //    AttDGV.Columns.Clear();
        //    AttDGV.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        HeaderText = "Student Number",
        //        Name = "StNum",
        //        DataPropertyName = "StNum",
        //        ReadOnly = true
        //    });

        //    AttDGV.Columns.Add(new DataGridViewTextBoxColumn
        //    {
        //        HeaderText = "Student Name",
        //        Name = "StName",
        //        DataPropertyName = "StName",
        //        ReadOnly = true
        //    });

        //    AttDGV.Columns.Add(new DataGridViewCheckBoxColumn
        //    {
        //        HeaderText = "Present",
        //        Name = "Present",
        //        DataPropertyName = "Present"
        //    });
        //}


        //private void comClasName_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    if (Attendance.Attendance.IsMarkAttendance(AttDate.Text, comClasName.SelectedItem.ToString(), con))
        //    {
        //        Attendance.Attendance.DisplayAndSearchAllData("'SELECT StudentTbl.StNum,StName,Status from StudentTbl INNER JOIN AttendanceTbl no StudentTbl.StNum =AttendanceTbl.StNum INNER JOIN ClassTbl ON ClassTbl.ClNum = StudentTbl.ClNum where Date'" + AttDate.Text + "'AND clsName = '" + comClasName.SelectedItem.ToString() + "';'", AttDGV, con);
        //        okay = true;
        //    }
        //    else
        //    {
        //        Attendance.Attendance.DisplayAndSearchAllData("'SELECT StudentTbl.StNum,StName,Status from StudentTbl INNER JOIN AttendanceTbl no StudentTbl.StNum =AttendanceTbl.StNum INNER JOIN ClassTbl ON ClassTbl.ClNum = StudentTbl.ClNum where Date'" + AttDate.Text + "'AND clsName = '" + comClasName.SelectedItem.ToString() + "';'", AttDGV, con);
        //        okay = false;
        //    }
        //}

        //private void Attendance_Leave(object sender, EventArgs e)
        //{
        //    if (comClasName.SelectedIndex != -1)
        //    {
        //        String status;
        //        if (Attendance.Attendance.IsMarkAttendance(AttDate.Text, comClasName.SelectedItem.ToString(), con))
        //        {
        //            foreach (DataGridViewRow row in AttDGV.Rows)
        //            {
        //                if (Convert.ToBoolean(row.Cells["Column4"].EditedFormattedValue) == true)
        //                    status = "persent";

        //                else
        //                    status = "Absent";
        //                Attendance.Attendance.UpdateAttendance(row.Cells["Column1"].Value.ToString(), AttDate.Text, status, con);
        //            }
        //        }
        //        else
        //        {
        //            foreach (DataGridViewRow row in AttDGV.Rows)
        //            {
        //                if (Convert.ToBoolean(row.Cells["Column4"].EditedFormattedValue) == true)
        //                    status = "persent";

        //                else
        //                    status = "Absent";
        //                Attendance.Attendance.UpdateAttendance(row.Cells["Column1"].Value.ToString(), AttDate.Text, status, con);
        //            }

        //        }

        //    }
        //}

        //private void AttDGV_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        //{
        //    if (comClasName.SelectedIndex != -1)
        //    {

        //        if (Attendance.Attendance.IsMarkAttendance(AttDate.Text, comClasName.SelectedItem.ToString(), con) && okay)
        //        {
        //            foreach (DataGridViewRow row in AttDGV.Rows)
        //            {
        //                if (row.Cells["column5"].Value.ToString() == "persent")
        //                    row.Cells["column4"].Value = true;
        //                else
        //                    row.Cells["column4"].Value = false;
        //            }
        //        }


        //    }
        //}

        private void comClasName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Attendance.IsMarkAttendance(AttDate.Text, comClasName.SelectedItem.ToString(), con))
            {
                Attendance.DisplayAndSearchAllData("SELECT StudentTbl.StNum, StName, Status FROM StudentTbl INNER JOIN AttendanceTbl ON StudentTbl.StNum = AttendanceTbl.StNum INNER JOIN ClassTbl ON ClassTbl.ClNum = StudentTbl.ClNum WHERE Date = '" + AttDate.Text + "' AND clsName = '" + comClasName.SelectedItem.ToString() + "';", AttDGV, con);
                okay = true;
            }
            else
            {
                Attendance.DisplayAndSearchAllData("SELECT StudentTbl.StNum, StName, Status FROM StudentTbl INNER JOIN AttendanceTbl ON StudentTbl.StNum = AttendanceTbl.StNum INNER JOIN ClassTbl ON ClassTbl.ClNum = StudentTbl.ClNum WHERE Date = '" + AttDate.Text + "' AND clsName = '" + comClasName.SelectedItem.ToString() + "';", AttDGV, con);
                okay = false;
            }
        }

        private void Attendance_Leave(object sender, EventArgs e)
        {
            if (comClasName.SelectedIndex != -1)
            {
                string status;
                if (Attendance.IsMarkAttendance(AttDate.Text, comClasName.SelectedItem.ToString(), con))
                {
                    foreach (DataGridViewRow row in AttDGV.Rows)
                    {
                        status = Convert.ToBoolean(row.Cells["Column4"].EditedFormattedValue) ? "Present" : "Absent";
                        Attendance.UpdateAttendance(row.Cells["Column1"].Value.ToString(), AttDate.Text, status, con);
                    }
                }
                else
                {
                    foreach (DataGridViewRow row in AttDGV.Rows)
                    {
                        status = Convert.ToBoolean(row.Cells["Column4"].EditedFormattedValue) ? "Present" : "Absent";
                        Attendance.UpdateAttendance(row.Cells["Column1"].Value.ToString(), AttDate.Text, status, con);
                    }
                }
            }
        }

        private void AttDGV_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (comClasName.SelectedIndex != -1)
            {
                if (Attendance.IsMarkAttendance(AttDate.Text, comClasName.SelectedItem.ToString(), con) && okay)
                {
                    foreach (DataGridViewRow row in AttDGV.Rows)
                    {
                        if (row.Cells["Status"].Value.ToString() == "Present")
                            row.Cells["Attendance"].Value = true;
                        else
                            row.Cells["Attendance"].Value = false;
                    }
                }
            }
        }
       
            public static bool IsMarkAttendance(string date, string className, SqlConnection connection)
            {
                // Your implementation for IsMarkAttendance method
                return true; // Placeholder return value
            }

            public static void DisplayAndSearchAllData(string query, DataGridView dataGridView, SqlConnection connection)
            {
                // Your implementation for DisplayAndSearchAllData method
            }

            public static void UpdateAttendance(string studentID, string date, string status, SqlConnection connection)
            {
                // Your implementation for UpdateAttendance method
            }

        private void comClasName_Click(object sender, EventArgs e)
        {
            comClasName.Items.Clear();
            //Attendance.Attendance.FillComBox("Select Distinct(className) from ClassTbl;", comClasName);
            FillComBox("Select Distinct(className) from ClassTbl;", comClasName);
        }
        public static void FillComBox(string query, ComboBox comboBox)
        {
            // Your implementation for FillComBox method
        }

        private void guna2HtmlLabel7_Click(object sender, EventArgs e)
        {
            user lblfrom = new user();
            lblfrom.Show();
            this.Hide();


        }

        private void AttDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2HtmlLabel13_Click(object sender, EventArgs e)
        {

        }

        private void AttDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel11_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel34_Click(object sender, EventArgs e)
        {

        }
    }


}
