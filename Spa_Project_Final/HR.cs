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

namespace Spa_Project_Final
{
    public partial class HR : Form
    {
        public HR()
        {
            InitializeComponent();
        }
        string conStr = @"server=DESKTOP-FK4L0LQ\SQLEXPRESS; database= Spa_Project_Finalize; integrated security = true";

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAddEmployee_Click(object sender, EventArgs e)
        {
            Add_Employee ae = new Add_Employee();
            ae.Show();
            this.Hide();
        }

        private void HR_Load(object sender, EventArgs e)
        {

            
            using (SqlConnection con = new SqlConnection(conStr))
            {
                SqlCommand cmd = new SqlCommand("Employee_Select_all", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                con.Open();
                SqlDataAdapter dr = new SqlDataAdapter(cmd);

                var ds = new DataSet();
                dr.Fill(ds);

                dataGridView1.ReadOnly = true;
                dataGridView1.DataSource = ds.Tables[0];
                con.Close();

            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Hide();
        }

        private void btnModifyEmployee_Click(object sender, EventArgs e)
        {
            Modify_Employee modify_Employee = new Modify_Employee();
            modify_Employee.Show();
            this.Hide();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("Employee_Search", con);
                    //cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    //cmd.Parameters.AddWithValue("@fname", "%" + txtSearch.Text + "%");
                    SqlDataAdapter da = new SqlDataAdapter("Select * from Tb1Employee where First_name like '%" +
                        txtSearch.Text + "%'", con);
                    //da.SelectCommand.CommandType = System.Data.CommandType.StoredProcedure;
                    //da.SelectCommand.Parameters.AddWithValue("@fname", txtSearch.Text);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (SqlException ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
            }
        }
      
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            this.txtSearch.ForeColor = System.Drawing.SystemColors.MenuText;
            if (txtSearch.Text == "")
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(conStr))
                    {
                        conn.Open();
                        SqlCommand cmd2 = new SqlCommand("Employee_Select_all", conn);
                        cmd2.CommandType = System.Data.CommandType.StoredProcedure;
                        SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
                        DataTable dt2 = new DataTable();
                        da2.Fill(dt2);

                        dataGridView1.DataSource = dt2;
                    }
                }
                catch (SqlException ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.Message);
                }
            }
        }

        private void txtSearch_MouseClick(object sender, MouseEventArgs e)
        {

            if (txtSearch.Text == "Search by First Name")
                txtSearch.Text = "";
        }
        //if (txtSearch.Text == "")
        //{
        //    try
        //    {
        //        using (SqlConnection conn = new SqlConnection(conStr))
        //        {
        //            conn.Open();
        //            SqlCommand cmd2 = new SqlCommand("select_all_employees", conn);
        //            cmd2.CommandType = System.Data.CommandType.StoredProcedure;
        //            SqlDataAdapter da2 = new SqlDataAdapter(cmd2);
        //            DataTable dt2 = new DataTable();
        //            da2.Fill(dt2);

        //            dgvEmployees.DataSource = dt2;
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        System.Windows.Forms.MessageBox.Show(ex.Message);
        //    }
        //}

    }
}
        
