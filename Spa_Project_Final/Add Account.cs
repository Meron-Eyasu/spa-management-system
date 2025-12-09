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
    public partial class Add_Account : Form
    {
        public Add_Account()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if(comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Choose  Occupation First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (comboBox1.SelectedIndex == 0)
            {
                string conStr = @"server=DESKTOP-FK4L0LQ\SQLEXPRESS; database= Spa_Project_Finalize; integrated security = true";
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    SqlCommand cmd = new SqlCommand("Receptionist_Select", con);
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

            else if (comboBox1.SelectedIndex == 1)
            {
                string conStr = @"server=DESKTOP-FK4L0LQ\SQLEXPRESS; database= Spa_Project_Finalize; integrated security = true";
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    SqlCommand cmd = new SqlCommand("HR_Select", con);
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

            else if (comboBox1.SelectedIndex == 2)
            {
                string conStr = @"server=DESKTOP-FK4L0LQ\SQLEXPRESS; database= Spa_Project_Finalize; integrated security = true";
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    SqlCommand cmd = new SqlCommand("Sales_Select", con);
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
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string conStr = @"server=DESKTOP-FK4L0LQ\SQLEXPRESS; database= Spa_Project_Finalize; integrated security = true";
            if (textBoxId.Text == "" || textBoxPassword.Text == "" || textBoxUserName.Text == ""||comboBox1.SelectedIndex==-1)
            {
                MessageBox.Show("Enter all Data First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(conStr))
                    {

                        if (comboBox1.SelectedIndex == 0)
                        {
                            SqlCommand cmd = new SqlCommand("Receptionist_Proc_Insert", con);

                            cmd.CommandType = System.Data.CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@empid", textBoxId.Text);
                            cmd.Parameters.AddWithValue("@User_name", textBoxUserName.Text);
                            cmd.Parameters.AddWithValue("@Password", textBoxPassword.Text);
                            cmd.Parameters.AddWithValue("@occupation", "Reception");

                            con.Open();
                            int rowAffected = cmd.ExecuteNonQuery();
                            if (rowAffected > 0)
                            {
                                System.Windows.Forms.MessageBox.Show("Saved successfully ");
                            }
                            else
                            {
                                MessageBox.Show("Occupation And Id  Must Be Correct", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }

                        else if (comboBox1.SelectedIndex == 1)
                        {
                            SqlCommand cmd = new SqlCommand("HR_Proc_Insert", con);

                            cmd.CommandType = System.Data.CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@empid", textBoxId.Text);
                            cmd.Parameters.AddWithValue("@User_name", textBoxUserName.Text);
                            cmd.Parameters.AddWithValue("@Password", textBoxPassword.Text);
                            cmd.Parameters.AddWithValue("@occupation", "HR");
                            con.Open();
                            int rowAffected = cmd.ExecuteNonQuery();
                            if (rowAffected > 0)
                            {
                                System.Windows.Forms.MessageBox.Show("Saved successfully ");
                            }
                            else
                            {
                                MessageBox.Show("Occupation And Id  Must Be Correct", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else if (comboBox1.SelectedIndex == 2)
                        {
                            SqlCommand cmd = new SqlCommand("sales_Proc_Insert", con);

                            cmd.CommandType = System.Data.CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@empid", textBoxId.Text);
                            cmd.Parameters.AddWithValue("@User_name", textBoxUserName.Text);
                            cmd.Parameters.AddWithValue("@Password", textBoxPassword.Text);
                            cmd.Parameters.AddWithValue("@occupation", "Sales");
                            con.Open();
                            int rowAffected = cmd.ExecuteNonQuery();
                            if (rowAffected > 0)
                            {
                                System.Windows.Forms.MessageBox.Show("Saved successfully ");
                            }
                            else
                            {
                                MessageBox.Show("Occupation And Id  Must Be Correct", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (SqlException ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.Message);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string conStr = @"server=DESKTOP-FK4L0LQ\SQLEXPRESS; database= Spa_Project_Finalize; integrated security = true";
            if (textBoxId.Text == "" || textBoxPassword.Text == "" || textBoxUserName.Text == "" || comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Enter all Data First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

                try
                {

                    using (SqlConnection con = new SqlConnection(conStr))
                    {

                        if (comboBox1.SelectedIndex == 0)
                        {
                            SqlCommand cmd = new SqlCommand("Receptionist_Update", con);

                            cmd.CommandType = System.Data.CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@empid", textBoxId.Text);
                            cmd.Parameters.AddWithValue("@User_name", textBoxUserName.Text);
                            cmd.Parameters.AddWithValue("@Password", textBoxPassword.Text);

                            con.Open();
                            int rowAffected = cmd.ExecuteNonQuery();
                            if (rowAffected > 0)
                            {
                                System.Windows.Forms.MessageBox.Show("Updated successfully ");
                            }
                            else
                            {
                                MessageBox.Show("Occupation And Id  Must Be Correct", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }

                        else if (comboBox1.SelectedIndex == 1)
                        {
                            SqlCommand cmd = new SqlCommand("Hr_Update", con);

                            cmd.CommandType = System.Data.CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@empid", textBoxId.Text);
                            cmd.Parameters.AddWithValue("@User_name", textBoxUserName.Text);
                            cmd.Parameters.AddWithValue("@Password", textBoxPassword.Text);
                            con.Open();
                            int rowAffected = cmd.ExecuteNonQuery();
                            if (rowAffected > 0)
                            {
                                System.Windows.Forms.MessageBox.Show("Updated successfully ");
                            }
                            else
                            {
                                MessageBox.Show("Occupation And Id  Must Be Correct", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        else if (comboBox1.SelectedIndex == 2)
                        {
                            SqlCommand cmd = new SqlCommand("Sales_Update", con);

                            cmd.CommandType = System.Data.CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@empid", textBoxId.Text);
                            cmd.Parameters.AddWithValue("@User_name", textBoxUserName.Text);
                            cmd.Parameters.AddWithValue("@Password", textBoxPassword.Text);
                            con.Open();
                            int rowAffected = cmd.ExecuteNonQuery();
                            if (rowAffected > 0)
                            {
                                System.Windows.Forms.MessageBox.Show("Updated successfully ");
                            }
                            else
                            {
                                MessageBox.Show("Occupation And Id  Must Be Correct", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (SqlException ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBoxId.Text == "" || textBoxPassword.Text == "" || textBoxUserName.Text == "" || comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Enter all Data First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                textBoxId.Text = "";
                textBoxUserName.Text = "";
                textBoxPassword.Text = "";
            }
          
        }

        private void label12_Click(object sender, EventArgs e)
        {

            Application.Exit();
        }

        private void textBoxId_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void textBoxId_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBoxUserName.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            textBoxPassword.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            textBoxId.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }
    }
    }
