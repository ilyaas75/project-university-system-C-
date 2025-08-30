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
//using System.Data.SqlClient;

namespace DesingProject
{
    public partial class Examination : Form
    {
        public Examination()
        {
            InitializeComponent();
            GetExam();
            ShowExam();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-H62SVIR\\SQLEXPRESS;Initial Catalog=unDB;Integrated Security=True;");
        private void Departments_Load(object sender, EventArgs e)
        {

        }
        private void GetExam()
        {
            con.Open();
            String Query = "SELECT * FROM CourseTbl WHERE CName = @CName";
            SqlCommand cmd = new SqlCommand(Query, con);
            cmd.Parameters.AddWithValue("@CName", ExcName.Text);

            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                ExcName.Text = dt.Rows[0]["CName"].ToString();
            }

            con.Close();
        }
        private void ShowExam()
        {
            con.Open();
            String Query = "select * from ExamitionTbl";
            SqlDataAdapter sda = new SqlDataAdapter(Query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            ExDGV.DataSource = ds.Tables[0];
            con.Close();


        }
        private void Reset()
        {
            ExamID.Text = " ";
            ExcName.Text = " ";
            ExRom.Text = " ";
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Examination));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2HtmlLabel9 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2PictureBox10 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2HtmlLabel8 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2PictureBox9 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2HtmlLabel7 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2PictureBox8 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2HtmlLabel5 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel6 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2PictureBox6 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2PictureBox7 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2PictureBox5 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2PictureBox4 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2PictureBox3 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2PictureBox2 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.ExDaletebtt = new System.Windows.Forms.Button();
            this.guna2HtmlLabel11 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.ExEditbtt = new System.Windows.Forms.Button();
            this.ExSavebtt = new System.Windows.Forms.Button();
            this.guna2HtmlLabel13 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.ExcName = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel10 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel20 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.ExamID = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2HtmlLabel35 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2PictureBox18 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2HtmlLabel34 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel33 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.guna2HtmlLabel32 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.guna2HtmlLabel31 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2PictureBox11 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2Elipse2 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2Elipse3 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.ExDate = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.ExRom = new System.Windows.Forms.ComboBox();
            this.guna2HtmlLabel16 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.ExDGV = new Guna.UI2.WinForms.Guna2DataGridView();
            this.guna2Elipse4 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox18)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExDGV)).BeginInit();
            this.SuspendLayout();
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.BackColor = System.Drawing.Color.Gray;
            this.guna2Panel3.Location = new System.Drawing.Point(232, 338);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(787, 5);
            this.guna2Panel3.TabIndex = 88;
            // 
            // guna2HtmlLabel9
            // 
            this.guna2HtmlLabel9.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel9.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.guna2HtmlLabel9.Location = new System.Drawing.Point(98, 897);
            this.guna2HtmlLabel9.Name = "guna2HtmlLabel9";
            this.guna2HtmlLabel9.Size = new System.Drawing.Size(47, 17);
            this.guna2HtmlLabel9.TabIndex = 84;
            this.guna2HtmlLabel9.Text = "Logout";
            // 
            // guna2PictureBox10
            // 
            this.guna2PictureBox10.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox10.Image")));
            this.guna2PictureBox10.ImageRotate = 0F;
            this.guna2PictureBox10.Location = new System.Drawing.Point(11, 882);
            this.guna2PictureBox10.Name = "guna2PictureBox10";
            this.guna2PictureBox10.Size = new System.Drawing.Size(68, 64);
            this.guna2PictureBox10.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox10.TabIndex = 83;
            this.guna2PictureBox10.TabStop = false;
            // 
            // guna2HtmlLabel8
            // 
            this.guna2HtmlLabel8.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel8.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.guna2HtmlLabel8.Location = new System.Drawing.Point(98, 806);
            this.guna2HtmlLabel8.Name = "guna2HtmlLabel8";
            this.guna2HtmlLabel8.Size = new System.Drawing.Size(59, 17);
            this.guna2HtmlLabel8.TabIndex = 82;
            this.guna2HtmlLabel8.Text = "Collages";
            // 
            // guna2PictureBox9
            // 
            this.guna2PictureBox9.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox9.Image")));
            this.guna2PictureBox9.ImageRotate = 0F;
            this.guna2PictureBox9.Location = new System.Drawing.Point(11, 792);
            this.guna2PictureBox9.Name = "guna2PictureBox9";
            this.guna2PictureBox9.Size = new System.Drawing.Size(68, 64);
            this.guna2PictureBox9.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox9.TabIndex = 81;
            this.guna2PictureBox9.TabStop = false;
            // 
            // guna2HtmlLabel7
            // 
            this.guna2HtmlLabel7.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel7.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.guna2HtmlLabel7.Location = new System.Drawing.Point(78, 352);
            this.guna2HtmlLabel7.Name = "guna2HtmlLabel7";
            this.guna2HtmlLabel7.Size = new System.Drawing.Size(33, 17);
            this.guna2HtmlLabel7.TabIndex = 80;
            this.guna2HtmlLabel7.Text = "User";
            this.guna2HtmlLabel7.Click += new System.EventHandler(this.guna2HtmlLabel7_Click);
            // 
            // guna2PictureBox8
            // 
            this.guna2PictureBox8.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox8.Image")));
            this.guna2PictureBox8.ImageRotate = 0F;
            this.guna2PictureBox8.Location = new System.Drawing.Point(32, 335);
            this.guna2PictureBox8.Name = "guna2PictureBox8";
            this.guna2PictureBox8.Size = new System.Drawing.Size(28, 33);
            this.guna2PictureBox8.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox8.TabIndex = 79;
            this.guna2PictureBox8.TabStop = false;
            // 
            // guna2HtmlLabel5
            // 
            this.guna2HtmlLabel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel5.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.guna2HtmlLabel5.Location = new System.Drawing.Point(78, 306);
            this.guna2HtmlLabel5.Name = "guna2HtmlLabel5";
            this.guna2HtmlLabel5.Size = new System.Drawing.Size(42, 18);
            this.guna2HtmlLabel5.TabIndex = 78;
            this.guna2HtmlLabel5.Text = "Feels";
            this.guna2HtmlLabel5.Click += new System.EventHandler(this.guna2HtmlLabel5_Click);
            // 
            // guna2HtmlLabel6
            // 
            this.guna2HtmlLabel6.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel6.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.guna2HtmlLabel6.Location = new System.Drawing.Point(78, 265);
            this.guna2HtmlLabel6.Name = "guna2HtmlLabel6";
            this.guna2HtmlLabel6.Size = new System.Drawing.Size(52, 18);
            this.guna2HtmlLabel6.TabIndex = 77;
            this.guna2HtmlLabel6.Text = "Course\r\n";
            this.guna2HtmlLabel6.Click += new System.EventHandler(this.guna2HtmlLabel6_Click);
            // 
            // guna2PictureBox6
            // 
            this.guna2PictureBox6.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox6.Image")));
            this.guna2PictureBox6.ImageRotate = 0F;
            this.guna2PictureBox6.Location = new System.Drawing.Point(31, 296);
            this.guna2PictureBox6.Name = "guna2PictureBox6";
            this.guna2PictureBox6.Size = new System.Drawing.Size(35, 30);
            this.guna2PictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox6.TabIndex = 76;
            this.guna2PictureBox6.TabStop = false;
            // 
            // guna2PictureBox7
            // 
            this.guna2PictureBox7.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox7.Image")));
            this.guna2PictureBox7.ImageRotate = 0F;
            this.guna2PictureBox7.Location = new System.Drawing.Point(31, 248);
            this.guna2PictureBox7.Name = "guna2PictureBox7";
            this.guna2PictureBox7.Size = new System.Drawing.Size(33, 35);
            this.guna2PictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox7.TabIndex = 75;
            this.guna2PictureBox7.TabStop = false;
            // 
            // guna2HtmlLabel4
            // 
            this.guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel4.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.guna2HtmlLabel4.Location = new System.Drawing.Point(78, 225);
            this.guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            this.guna2HtmlLabel4.Size = new System.Drawing.Size(70, 18);
            this.guna2HtmlLabel4.TabIndex = 74;
            this.guna2HtmlLabel4.Text = "Professor";
            this.guna2HtmlLabel4.Click += new System.EventHandler(this.guna2HtmlLabel4_Click);
            // 
            // guna2HtmlLabel3
            // 
            this.guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.guna2HtmlLabel3.Location = new System.Drawing.Point(78, 180);
            this.guna2HtmlLabel3.Name = "guna2HtmlLabel3";
            this.guna2HtmlLabel3.Size = new System.Drawing.Size(83, 18);
            this.guna2HtmlLabel3.TabIndex = 73;
            this.guna2HtmlLabel3.Text = "Department";
            this.guna2HtmlLabel3.Click += new System.EventHandler(this.guna2HtmlLabel3_Click);
            // 
            // guna2PictureBox5
            // 
            this.guna2PictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox5.Image")));
            this.guna2PictureBox5.ImageRotate = 0F;
            this.guna2PictureBox5.Location = new System.Drawing.Point(31, 204);
            this.guna2PictureBox5.Name = "guna2PictureBox5";
            this.guna2PictureBox5.Size = new System.Drawing.Size(35, 38);
            this.guna2PictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox5.TabIndex = 72;
            this.guna2PictureBox5.TabStop = false;
            // 
            // guna2PictureBox4
            // 
            this.guna2PictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox4.Image")));
            this.guna2PictureBox4.ImageRotate = 0F;
            this.guna2PictureBox4.Location = new System.Drawing.Point(30, 166);
            this.guna2PictureBox4.Name = "guna2PictureBox4";
            this.guna2PictureBox4.Size = new System.Drawing.Size(35, 32);
            this.guna2PictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox4.TabIndex = 71;
            this.guna2PictureBox4.TabStop = false;
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(78, 141);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(55, 18);
            this.guna2HtmlLabel2.TabIndex = 70;
            this.guna2HtmlLabel2.Text = "Student";
            this.guna2HtmlLabel2.Click += new System.EventHandler(this.guna2HtmlLabel2_Click);
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(78, 102);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(41, 17);
            this.guna2HtmlLabel1.TabIndex = 69;
            this.guna2HtmlLabel1.Text = "Home\r\n";
            this.guna2HtmlLabel1.Click += new System.EventHandler(this.guna2HtmlLabel1_Click);
            // 
            // guna2PictureBox3
            // 
            this.guna2PictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox3.Image")));
            this.guna2PictureBox3.ImageRotate = 0F;
            this.guna2PictureBox3.Location = new System.Drawing.Point(32, 131);
            this.guna2PictureBox3.Name = "guna2PictureBox3";
            this.guna2PictureBox3.Size = new System.Drawing.Size(34, 30);
            this.guna2PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox3.TabIndex = 68;
            this.guna2PictureBox3.TabStop = false;
            this.guna2PictureBox3.Click += new System.EventHandler(this.guna2PictureBox3_Click);
            // 
            // guna2PictureBox2
            // 
            this.guna2PictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox2.Image")));
            this.guna2PictureBox2.ImageRotate = 0F;
            this.guna2PictureBox2.Location = new System.Drawing.Point(32, 89);
            this.guna2PictureBox2.Name = "guna2PictureBox2";
            this.guna2PictureBox2.Size = new System.Drawing.Size(35, 31);
            this.guna2PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox2.TabIndex = 67;
            this.guna2PictureBox2.TabStop = false;
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox1.Image")));
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(21, 10);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(90, 73);
            this.guna2PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox1.TabIndex = 66;
            this.guna2PictureBox1.TabStop = false;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(62)))), ((int)(((byte)(98)))));
            this.guna2Panel1.Location = new System.Drawing.Point(221, -48);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(11, 932);
            this.guna2Panel1.TabIndex = 65;
            // 
            // ExDaletebtt
            // 
            this.ExDaletebtt.BackColor = System.Drawing.Color.Blue;
            this.ExDaletebtt.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExDaletebtt.ForeColor = System.Drawing.Color.Snow;
            this.ExDaletebtt.Location = new System.Drawing.Point(725, 268);
            this.ExDaletebtt.Name = "ExDaletebtt";
            this.ExDaletebtt.Size = new System.Drawing.Size(185, 41);
            this.ExDaletebtt.TabIndex = 118;
            this.ExDaletebtt.Text = "Delete";
            this.ExDaletebtt.UseVisualStyleBackColor = false;
            this.ExDaletebtt.Click += new System.EventHandler(this.ExDaletebtt_Click);
            // 
            // guna2HtmlLabel11
            // 
            this.guna2HtmlLabel11.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(11)))), ((int)(((byte)(88)))));
            this.guna2HtmlLabel11.Location = new System.Drawing.Point(585, 140);
            this.guna2HtmlLabel11.Name = "guna2HtmlLabel11";
            this.guna2HtmlLabel11.Size = new System.Drawing.Size(42, 22);
            this.guna2HtmlLabel11.TabIndex = 115;
            this.guna2HtmlLabel11.Text = "Date\r\n";
            // 
            // ExEditbtt
            // 
            this.ExEditbtt.BackColor = System.Drawing.Color.Blue;
            this.ExEditbtt.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExEditbtt.ForeColor = System.Drawing.Color.Snow;
            this.ExEditbtt.Location = new System.Drawing.Point(514, 270);
            this.ExEditbtt.Name = "ExEditbtt";
            this.ExEditbtt.Size = new System.Drawing.Size(185, 41);
            this.ExEditbtt.TabIndex = 113;
            this.ExEditbtt.Text = "Update";
            this.ExEditbtt.UseVisualStyleBackColor = false;
            this.ExEditbtt.Click += new System.EventHandler(this.ExEditbtt_Click);
            // 
            // ExSavebtt
            // 
            this.ExSavebtt.BackColor = System.Drawing.Color.Blue;
            this.ExSavebtt.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExSavebtt.ForeColor = System.Drawing.Color.Snow;
            this.ExSavebtt.Location = new System.Drawing.Point(266, 270);
            this.ExSavebtt.Name = "ExSavebtt";
            this.ExSavebtt.Size = new System.Drawing.Size(182, 41);
            this.ExSavebtt.TabIndex = 112;
            this.ExSavebtt.Text = "Insert";
            this.ExSavebtt.UseVisualStyleBackColor = false;
            this.ExSavebtt.Click += new System.EventHandler(this.ExSavebtt_Click);
            // 
            // guna2HtmlLabel13
            // 
            this.guna2HtmlLabel13.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel13.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(11)))), ((int)(((byte)(88)))));
            this.guna2HtmlLabel13.Location = new System.Drawing.Point(398, 145);
            this.guna2HtmlLabel13.Name = "guna2HtmlLabel13";
            this.guna2HtmlLabel13.Size = new System.Drawing.Size(102, 20);
            this.guna2HtmlLabel13.TabIndex = 111;
            this.guna2HtmlLabel13.Text = "CourseName";
            // 
            // ExcName
            // 
            this.ExcName.Animated = true;
            this.ExcName.BackColor = System.Drawing.Color.White;
            this.ExcName.BorderColor = System.Drawing.Color.Blue;
            this.ExcName.BorderRadius = 10;
            this.ExcName.BorderThickness = 2;
            this.ExcName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.ExcName.DefaultText = "";
            this.ExcName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.ExcName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.ExcName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.ExcName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.ExcName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ExcName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExcName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ExcName.Location = new System.Drawing.Point(398, 171);
            this.ExcName.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ExcName.Name = "ExcName";
            this.ExcName.PasswordChar = '\0';
            this.ExcName.PlaceholderText = "Enter CourseName";
            this.ExcName.SelectedText = "";
            this.ExcName.Size = new System.Drawing.Size(155, 34);
            this.ExcName.TabIndex = 110;
            // 
            // guna2HtmlLabel10
            // 
            this.guna2HtmlLabel10.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(11)))), ((int)(((byte)(88)))));
            this.guna2HtmlLabel10.Location = new System.Drawing.Point(243, 140);
            this.guna2HtmlLabel10.Name = "guna2HtmlLabel10";
            this.guna2HtmlLabel10.Size = new System.Drawing.Size(66, 22);
            this.guna2HtmlLabel10.TabIndex = 108;
            this.guna2HtmlLabel10.Text = "ExamID\r\n";
            // 
            // guna2HtmlLabel20
            // 
            this.guna2HtmlLabel20.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel20.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel20.ForeColor = System.Drawing.Color.Blue;
            this.guna2HtmlLabel20.Location = new System.Drawing.Point(337, 23);
            this.guna2HtmlLabel20.Name = "guna2HtmlLabel20";
            this.guna2HtmlLabel20.Size = new System.Drawing.Size(481, 24);
            this.guna2HtmlLabel20.TabIndex = 106;
            this.guna2HtmlLabel20.Text = "IRAAXA UNIVERSITY  TECHNOLOGICAL  & SCIENCE";
            // 
            // ExamID
            // 
            this.ExamID.Animated = true;
            this.ExamID.BackColor = System.Drawing.Color.Transparent;
            this.ExamID.BorderColor = System.Drawing.Color.Blue;
            this.ExamID.BorderRadius = 10;
            this.ExamID.BorderThickness = 3;
            this.ExamID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.ExamID.DefaultText = "";
            this.ExamID.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.ExamID.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.ExamID.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.ExamID.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.ExamID.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ExamID.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExamID.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.ExamID.Location = new System.Drawing.Point(243, 168);
            this.ExamID.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.ExamID.Name = "ExamID";
            this.ExamID.PasswordChar = '\0';
            this.ExamID.PlaceholderText = "Enter ExamID";
            this.ExamID.SelectedText = "";
            this.ExamID.Size = new System.Drawing.Size(142, 34);
            this.ExamID.TabIndex = 105;
            // 
            // guna2HtmlLabel35
            // 
            this.guna2HtmlLabel35.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel35.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel35.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.guna2HtmlLabel35.Location = new System.Drawing.Point(78, 549);
            this.guna2HtmlLabel35.Margin = new System.Windows.Forms.Padding(2);
            this.guna2HtmlLabel35.Name = "guna2HtmlLabel35";
            this.guna2HtmlLabel35.Size = new System.Drawing.Size(50, 18);
            this.guna2HtmlLabel35.TabIndex = 155;
            this.guna2HtmlLabel35.Text = "Logout";
            this.guna2HtmlLabel35.Click += new System.EventHandler(this.guna2HtmlLabel35_Click);
            // 
            // guna2PictureBox18
            // 
            this.guna2PictureBox18.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox18.Image")));
            this.guna2PictureBox18.ImageRotate = 0F;
            this.guna2PictureBox18.Location = new System.Drawing.Point(29, 538);
            this.guna2PictureBox18.Margin = new System.Windows.Forms.Padding(2);
            this.guna2PictureBox18.Name = "guna2PictureBox18";
            this.guna2PictureBox18.Size = new System.Drawing.Size(38, 29);
            this.guna2PictureBox18.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox18.TabIndex = 154;
            this.guna2PictureBox18.TabStop = false;
            // 
            // guna2HtmlLabel34
            // 
            this.guna2HtmlLabel34.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel34.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel34.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.guna2HtmlLabel34.Location = new System.Drawing.Point(78, 508);
            this.guna2HtmlLabel34.Name = "guna2HtmlLabel34";
            this.guna2HtmlLabel34.Size = new System.Drawing.Size(48, 18);
            this.guna2HtmlLabel34.TabIndex = 153;
            this.guna2HtmlLabel34.Text = "Salary";
            this.guna2HtmlLabel34.Click += new System.EventHandler(this.guna2HtmlLabel34_Click);
            // 
            // guna2HtmlLabel33
            // 
            this.guna2HtmlLabel33.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel33.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel33.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.guna2HtmlLabel33.Location = new System.Drawing.Point(78, 467);
            this.guna2HtmlLabel33.Name = "guna2HtmlLabel33";
            this.guna2HtmlLabel33.Size = new System.Drawing.Size(87, 18);
            this.guna2HtmlLabel33.TabIndex = 152;
            this.guna2HtmlLabel33.Text = "Examination";
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::DesingProject.Properties.Resources.icons8_fingerprint_attendance_53;
            this.pictureBox3.Location = new System.Drawing.Point(32, 496);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(30, 29);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 151;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::DesingProject.Properties.Resources.icons8_examination_64;
            this.pictureBox2.Location = new System.Drawing.Point(32, 453);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(28, 32);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 150;
            this.pictureBox2.TabStop = false;
            // 
            // guna2HtmlLabel32
            // 
            this.guna2HtmlLabel32.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel32.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel32.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.guna2HtmlLabel32.Location = new System.Drawing.Point(78, 426);
            this.guna2HtmlLabel32.Name = "guna2HtmlLabel32";
            this.guna2HtmlLabel32.Size = new System.Drawing.Size(59, 18);
            this.guna2HtmlLabel32.TabIndex = 149;
            this.guna2HtmlLabel32.Text = "Classes";
            this.guna2HtmlLabel32.Click += new System.EventHandler(this.guna2HtmlLabel32_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DesingProject.Properties.Resources.icons8_class_48;
            this.pictureBox1.Location = new System.Drawing.Point(32, 410);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(28, 37);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 148;
            this.pictureBox1.TabStop = false;
            // 
            // guna2HtmlLabel31
            // 
            this.guna2HtmlLabel31.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel31.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel31.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.guna2HtmlLabel31.Location = new System.Drawing.Point(78, 389);
            this.guna2HtmlLabel31.Name = "guna2HtmlLabel31";
            this.guna2HtmlLabel31.Size = new System.Drawing.Size(65, 18);
            this.guna2HtmlLabel31.TabIndex = 147;
            this.guna2HtmlLabel31.Text = "Colleges";
            this.guna2HtmlLabel31.Click += new System.EventHandler(this.guna2HtmlLabel31_Click);
            // 
            // guna2PictureBox11
            // 
            this.guna2PictureBox11.Image = ((System.Drawing.Image)(resources.GetObject("guna2PictureBox11.Image")));
            this.guna2PictureBox11.ImageRotate = 0F;
            this.guna2PictureBox11.Location = new System.Drawing.Point(31, 376);
            this.guna2PictureBox11.Name = "guna2PictureBox11";
            this.guna2PictureBox11.Size = new System.Drawing.Size(31, 27);
            this.guna2PictureBox11.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox11.TabIndex = 146;
            this.guna2PictureBox11.TabStop = false;
            // 
            // guna2Elipse1
            // 
            this.guna2Elipse1.BorderRadius = 50;
            this.guna2Elipse1.TargetControl = this.ExSavebtt;
            // 
            // guna2Elipse2
            // 
            this.guna2Elipse2.BorderRadius = 50;
            this.guna2Elipse2.TargetControl = this.ExEditbtt;
            // 
            // guna2Elipse3
            // 
            this.guna2Elipse3.BorderRadius = 50;
            this.guna2Elipse3.TargetControl = this.ExDaletebtt;
            // 
            // ExDate
            // 
            this.ExDate.BorderColor = System.Drawing.Color.White;
            this.ExDate.BorderRadius = 5;
            this.ExDate.BorderThickness = 2;
            this.ExDate.Checked = true;
            this.ExDate.FillColor = System.Drawing.Color.Blue;
            this.ExDate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExDate.ForeColor = System.Drawing.Color.White;
            this.ExDate.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.ExDate.Location = new System.Drawing.Point(585, 169);
            this.ExDate.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.ExDate.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.ExDate.Name = "ExDate";
            this.ExDate.Size = new System.Drawing.Size(177, 36);
            this.ExDate.TabIndex = 156;
            this.ExDate.Value = new System.DateTime(2024, 12, 6, 17, 4, 44, 348);
            // 
            // ExRom
            // 
            this.ExRom.BackColor = System.Drawing.Color.Blue;
            this.ExRom.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExRom.ForeColor = System.Drawing.Color.White;
            this.ExRom.FormattingEnabled = true;
            this.ExRom.Items.AddRange(new object[] {
            "Halle1",
            "Halle2",
            "Halle3",
            "Halle4",
            "Halle5",
            "Halle6",
            "Halle7"});
            this.ExRom.Location = new System.Drawing.Point(779, 169);
            this.ExRom.Name = "ExRom";
            this.ExRom.Size = new System.Drawing.Size(168, 32);
            this.ExRom.TabIndex = 166;
            // 
            // guna2HtmlLabel16
            // 
            this.guna2HtmlLabel16.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel16.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2HtmlLabel16.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(11)))), ((int)(((byte)(88)))));
            this.guna2HtmlLabel16.Location = new System.Drawing.Point(782, 146);
            this.guna2HtmlLabel16.Margin = new System.Windows.Forms.Padding(2);
            this.guna2HtmlLabel16.Name = "guna2HtmlLabel16";
            this.guna2HtmlLabel16.Size = new System.Drawing.Size(117, 22);
            this.guna2HtmlLabel16.TabIndex = 165;
            this.guna2HtmlLabel16.Text = "Room Number\r\n";
            // 
            // ExDGV
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.ExDGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ExDGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.ExDGV.ColumnHeadersHeight = 27;
            this.ExDGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Red;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.ExDGV.DefaultCellStyle = dataGridViewCellStyle3;
            this.ExDGV.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ExDGV.Location = new System.Drawing.Point(231, 352);
            this.ExDGV.Margin = new System.Windows.Forms.Padding(2);
            this.ExDGV.Name = "ExDGV";
            this.ExDGV.RowHeadersVisible = false;
            this.ExDGV.RowHeadersWidth = 51;
            this.ExDGV.RowTemplate.Height = 24;
            this.ExDGV.Size = new System.Drawing.Size(874, 378);
            this.ExDGV.TabIndex = 167;
            this.ExDGV.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.ExDGV.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.ExDGV.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.ExDGV.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.ExDGV.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.ExDGV.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.ExDGV.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ExDGV.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.Black;
            this.ExDGV.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.ExDGV.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExDGV.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.ExDGV.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.ExDGV.ThemeStyle.HeaderStyle.Height = 27;
            this.ExDGV.ThemeStyle.ReadOnly = false;
            this.ExDGV.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.ExDGV.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.ExDGV.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Sitka Banner", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExDGV.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.DarkMagenta;
            this.ExDGV.ThemeStyle.RowsStyle.Height = 24;
            this.ExDGV.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.ExDGV.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.ExDGV.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ExDGV_CellContentClick);
            // 
            // guna2Elipse4
            // 
            this.guna2Elipse4.BorderRadius = 50;
            this.guna2Elipse4.TargetControl = this;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BackColor = System.Drawing.Color.Gray;
            this.guna2Panel2.Location = new System.Drawing.Point(91, 484);
            this.guna2Panel2.Margin = new System.Windows.Forms.Padding(2);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(56, 2);
            this.guna2Panel2.TabIndex = 171;
            // 
            // Examination
            // 
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ClientSize = new System.Drawing.Size(1012, 697);
            this.Controls.Add(this.guna2Panel2);
            this.Controls.Add(this.ExDGV);
            this.Controls.Add(this.ExRom);
            this.Controls.Add(this.guna2HtmlLabel16);
            this.Controls.Add(this.ExDate);
            this.Controls.Add(this.guna2HtmlLabel35);
            this.Controls.Add(this.guna2PictureBox18);
            this.Controls.Add(this.guna2HtmlLabel34);
            this.Controls.Add(this.guna2HtmlLabel33);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.guna2HtmlLabel32);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.guna2HtmlLabel31);
            this.Controls.Add(this.guna2PictureBox11);
            this.Controls.Add(this.ExDaletebtt);
            this.Controls.Add(this.guna2HtmlLabel11);
            this.Controls.Add(this.ExEditbtt);
            this.Controls.Add(this.ExSavebtt);
            this.Controls.Add(this.guna2HtmlLabel13);
            this.Controls.Add(this.ExcName);
            this.Controls.Add(this.guna2HtmlLabel10);
            this.Controls.Add(this.guna2HtmlLabel20);
            this.Controls.Add(this.ExamID);
            this.Controls.Add(this.guna2Panel3);
            this.Controls.Add(this.guna2HtmlLabel9);
            this.Controls.Add(this.guna2PictureBox10);
            this.Controls.Add(this.guna2HtmlLabel8);
            this.Controls.Add(this.guna2PictureBox9);
            this.Controls.Add(this.guna2HtmlLabel7);
            this.Controls.Add(this.guna2PictureBox8);
            this.Controls.Add(this.guna2HtmlLabel5);
            this.Controls.Add(this.guna2HtmlLabel6);
            this.Controls.Add(this.guna2PictureBox6);
            this.Controls.Add(this.guna2PictureBox7);
            this.Controls.Add(this.guna2HtmlLabel4);
            this.Controls.Add(this.guna2HtmlLabel3);
            this.Controls.Add(this.guna2PictureBox5);
            this.Controls.Add(this.guna2PictureBox4);
            this.Controls.Add(this.guna2HtmlLabel2);
            this.Controls.Add(this.guna2HtmlLabel1);
            this.Controls.Add(this.guna2PictureBox3);
            this.Controls.Add(this.guna2PictureBox2);
            this.Controls.Add(this.guna2PictureBox1);
            this.Controls.Add(this.guna2Panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Examination";
            this.Load += new System.EventHandler(this.Examination_Load);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox18)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExDGV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {
            Students stForm = new Students();
            stForm.Show();
            this.Hide(); // Hide the current form after showing the Students form
        }

        private void ExSavebtt_Click(object sender, EventArgs e)
        {
            int currentYear = DateTime.Now.Year;
            if (ExDate.Value.Year != currentYear)
            {
                MessageBox.Show($"Order date must be within the current year: {currentYear}");
                return;
            }
            if (ExamID.Text == "" || ExcName.Text == "" || ExRom.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"Insert into ExamitionTbl  (CourName,Date ,RoomNUm) Values(@CN,@ED,@RN)", con);
                    //cmd.Parameters.AddWithValue("@CLN", clasId.Text);
                    cmd.Parameters.AddWithValue("@CN", ExcName.Text);
                    cmd.Parameters.AddWithValue("@ED", ExDate.Value.Date);
                    cmd.Parameters.AddWithValue("@RN", ExRom.SelectedItem);



                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Examantion Added");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    ShowExam();
                    Reset();
                }
            }
        }
        int key = 0;

        private void ExDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (int.TryParse(ExDGV.SelectedRows[0].Cells[0].Value?.ToString(), out int result))
            {
                key = result;
            }
            else
            {
                MessageBox.Show("Invalid key value in the selected row.");
                // Handle the scenario where the key value is invalid according to your requirements
            }
            ExamID.Text = ExDGV.SelectedRows[0].Cells[1].Value?.ToString();
            ExcName.Text = ExDGV.SelectedRows[0].Cells[2].Value?.ToString();
            ExRom.Text = ExDGV.SelectedRows[0].Cells[3].Value?.ToString();

            if (string.IsNullOrEmpty(ExamID.Text))
            {
                key = 0;
            }
            else
            {


            }
        }

        private void ExEditbtt_Click(object sender, EventArgs e)
        {
            if (ExamID.Text == "" || ExcName.Text == "" || ExRom.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"update ExamitionTbl set CourName=@CN,Date=@ED,RoomNUm=@RN  where ExamID=@Exkey ", con);

                    cmd.Parameters.AddWithValue("@CN", ExcName.Text);
                    cmd.Parameters.AddWithValue("@ED", ExDate.Value.Date);
                    cmd.Parameters.AddWithValue("@RN", ExRom.SelectedItem);
                    cmd.Parameters.AddWithValue("@Exkey", key);



                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Examantion Added");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    ShowExam();
                    Reset();
                }
            }
        }

        private void ExDaletebtt_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("Select The Examantion");
            }
            else
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(@"Delete From ExamitionTbl where ExamID=@Exkey", con);

                    cmd.Parameters.AddWithValue("@Exkey", key);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Examantion Deleted");
                    con.Close();

                }
                catch (Exception EX)
                {
                    MessageBox.Show(EX.Message);
                }
                finally
                {
                    con.Close();
                    ShowExam();
                    Reset();
                }
            }
        }

        private void guna2HtmlLabel32_Click(object sender, EventArgs e)
        {
            Class classForm = new Class(); // Rename your form class to something like MyClass
            classForm.Show();
            this.Hide();
        }

        private void guna2HtmlLabel31_Click(object sender, EventArgs e)
        {
            College collegefrom = new College();
            collegefrom.Show();
            this.Hide();
        }

        private void guna2HtmlLabel5_Click(object sender, EventArgs e)
        {
            Fees feesForm = new Fees();
            feesForm.Show();
            this.Hide();
        }

        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {
            Courses courseform = new Courses();
            courseform.Show();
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
            Departments departmentsform = new Departments();
            departmentsform.Show();
                this.Hide();
        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {
            Homes homesform = new Homes();
            homesform.Show();
            this.Hide();
        }

        private void guna2HtmlLabel34_Click(object sender, EventArgs e)
        {
            Fees AttFrom = new Fees();
            AttFrom.Show();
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

        private void Examination_Load(object sender, EventArgs e)
        {

        }
    }
}
