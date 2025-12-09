using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace Spa_Project_Final
{
    public partial class Food_and_Drinks : Form
    {
        public Food_and_Drinks()
        {
            InitializeComponent();
        }
        string conStr = @"server=DESKTOP-FK4L0LQ\SQLEXPRESS; database= Spa_Project_Finalize; integrated security = true";

       

        private void txtSearch_MouseClick(object sender, MouseEventArgs e)
        {
            if (txtSearch.Text == "Search by Name")
                txtSearch.Text = "";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();
                    //SqlCommand cmd = new SqlCommand("Employee_Search", con);
                    //cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    //cmd.Parameters.AddWithValue("@fname", "%" + txtSearch.Text + "%");
                    SqlDataAdapter da = new SqlDataAdapter("Select * from Groceries where Name like '%" +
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

        private void Food_and_Drinks_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("Groceries_Select", con);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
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
                        SqlCommand cmd2 = new SqlCommand("Groceries_Select", conn);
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
    }
}
