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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

   

        private void btnSign_Click(object sender, EventArgs e)
        {
            Add_Account add_Account = new Add_Account();
            add_Account.Show();
            this.Hide();
           
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            txtUserName.Text = "";
            txtPassword.Text = "";
            comboBox1.SelectedIndex = -1;
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            String sql = @"Data Source=DESKTOP-FK4L0LQ\SQLEXPRESS;Initial Catalog = Spa_Project_Finalize; Integrated Security = True";
            SqlConnection conn = new SqlConnection(sql);
            try
            {
                if (comboBox1.SelectedIndex == 0) // check if the user selecet receptionist
                {
                    conn.Open();
                    // we create a proc in sql server with name receptionistlogin which select * when username and password which we pass from here mach
                    SqlCommand cmd = new SqlCommand("ReceptionistLogin", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    // we pass parameter values to our stored procedure
                    cmd.Parameters.AddWithValue("@userName", txtUserName.Text);
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                    // we create adapter to fill our datatable based on the stored procedure output
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    //  return true if the data table filed base on the condition  
                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show(" Correct Password And User Name ");
                        Reception receptionistHome = new Reception();
                        receptionistHome.Show();
                        this.Hide();
                        conn.Close();
                    }
                    else
                    {
                        MessageBox.Show(" Wrong User Name or Password ");
                        conn.Close();
                    }

                }


                else if (comboBox1.SelectedIndex == 1)
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SalesLogin", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@userName", txtUserName.Text);
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    //  return true if the data table filed base on the condition  
                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show(" Correct Password And User Name ");
                        Sales salesHome = new Sales();
                        salesHome.Show();
                        this.Hide();
                        conn.Close();
                    }
                    else
                    {
                        MessageBox.Show(" Wrong User Name Or Password ");
                        conn.Close();
                    }

                }

                else if (comboBox1.SelectedIndex == 2)
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("HRLogin", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@userName", txtUserName.Text);
                    cmd.Parameters.AddWithValue("@pass", txtPassword.Text);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    //  return true if the data table filed base on the condition  
                    if (dt.Rows.Count > 0)
                    {
                        MessageBox.Show(" Correct Password And User Name ");
                        HR hrHome = new HR();
                        hrHome.Show();
                        this.Hide();
                        conn.Close();
                    }
                    else
                    {
                        MessageBox.Show(" Wrong User Name Or Password ");
                        conn.Close();
                    }

                }

                else
                {
                    MessageBox.Show(" Enter Correct Value First ");
                    conn.Close();
                }
            }
            catch
            {
                MessageBox.Show(" Enter  User Name ANd PAssword ");
                conn.Close();
            }
        }
    }
}
