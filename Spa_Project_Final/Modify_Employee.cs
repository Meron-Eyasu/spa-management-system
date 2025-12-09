using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Spa_Project_Final
{
    public partial class Modify_Employee : Form
    {
        public Modify_Employee()
        {
            InitializeComponent();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string conStr = @"server=DESKTOP-FK4L0LQ\SQLEXPRESS; database= Spa_Project_Finalize; integrated security = true";

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    char str;
                    string occ;

                    SqlCommand cmd = new SqlCommand("Employee_Update", con);
                    DateTime Sdate = dateTimePicker1.Value;
                    DateTime bdate = dobs.Value;
                    if (radioButton1.Checked)
                    {
                        str = 'F';
                        cmd.Parameters.AddWithValue("@Gender", str);

                    }
                    else if (radioBtnMale.Checked)
                    {
                        str = 'M';
                        cmd.Parameters.AddWithValue("@Gender", str);
                    }
                    if (comboBox1.SelectedIndex == 0)
                    {
                        occ = "Reception";
                        cmd.Parameters.AddWithValue("@Occupation", occ);
                    }
                    else if (comboBox1.SelectedIndex == 1)
                    {
                        occ = "HR";
                        cmd.Parameters.AddWithValue("@Occupation", occ);
                    }
                    else if (comboBox1.SelectedIndex == 2)
                    {
                        occ = "Sales";
                        cmd.Parameters.AddWithValue("@Occupation", occ);
                    }
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", textBoxId.Text);
                    cmd.Parameters.AddWithValue("@First_name", txtFName.Text);
                    cmd.Parameters.AddWithValue("@Minit", txtMinit.Text);
                    cmd.Parameters.AddWithValue("@Last_name", txtLName.Text);
                    cmd.Parameters.AddWithValue("@Dob", bdate);
                    cmd.Parameters.AddWithValue("@Phone_number", txtPhone.Text);
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                    cmd.Parameters.AddWithValue("@Experience", txtExperience.Text);
                    cmd.Parameters.AddWithValue("@Start_date", Sdate);
                    con.Open();
                    int rowAffected = cmd.ExecuteNonQuery();
                    if (rowAffected > 0)
                    {
                        System.Windows.Forms.MessageBox.Show("Updated successfully ");
                    }
                    else
                    {
                        System.Windows.Forms.MessageBox.Show("Errrr ");
                    }
                }
            }
            catch (SqlException ex)
            {
                //System.Windows.Forms.MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            txtFName.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtMinit.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtLName.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();

            DateTime dt = DateTime.Parse(dataGridView1.CurrentRow.Cells[4].Value.ToString(), CultureInfo.InvariantCulture);
            dobs.Value = dt;


            if (dataGridView1.CurrentRow.Cells[5].Value.ToString()== "F")
            {
                radioButton1.Checked = true;
            }
            else
            {
                radioBtnMale.Checked = true;
            }

            txtPhone.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            txtEmail.Text = dataGridView1.CurrentRow.Cells[7].Value.ToString();
            txtAddress.Text = dataGridView1.CurrentRow.Cells[8].Value.ToString();
            if(dataGridView1.CurrentRow.Cells[9].Value.ToString()=="Reception")
            {
                comboBox1.SelectedIndex = 0;
            }
           else if (dataGridView1.CurrentRow.Cells[9].Value.ToString() == "HR")
            {
                comboBox1.SelectedIndex = 1;
            }
            else
            {
                comboBox1.SelectedIndex = 2;
            }
            txtExperience.Text = dataGridView1.CurrentRow.Cells[10].Value.ToString();
            DateTime dt1 = DateTime.Parse(dataGridView1.CurrentRow.Cells[11].Value.ToString(), CultureInfo.InvariantCulture);
            dateTimePicker1.Value = dt1;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            string conStr = @"server=DESKTOP-FK4L0LQ\SQLEXPRESS; database= Spa_Project_Finalize; integrated security = true";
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string conStr = @"server=DESKTOP-FK4L0LQ\SQLEXPRESS; database= Spa_Project_Finalize; integrated security = true";

            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {

                    if (comboBox1.SelectedIndex == 0)
                    {
                        SqlCommand cmd = new SqlCommand("Employee_delete_Reception", con);

                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@id", textBoxId.Text);

                        con.Open();
                        int rowAffected = cmd.ExecuteNonQuery();
                        if (rowAffected > 0)
                        {
                            System.Windows.Forms.MessageBox.Show("Delated successfully ");
                        }
                        else
                        {
                            MessageBox.Show("Occupation And Id  Must Be Correct", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                    else if (comboBox1.SelectedIndex == 1)
                    {
                        SqlCommand cmd = new SqlCommand("Employee_delete_Hr", con);

                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@id", textBoxId.Text);
                        con.Open();
                        int rowAffected = cmd.ExecuteNonQuery();
                        if (rowAffected > 0)
                        {
                            System.Windows.Forms.MessageBox.Show("Delated successfully ");
                        }
                        else
                        {
                            MessageBox.Show("Occupation And Id  Must Be Correct", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else if (comboBox1.SelectedIndex == 2)
                    {
                        SqlCommand cmd = new SqlCommand("Employee_delete_Sales", con);

                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@id", textBoxId.Text);
                        con.Open();
                        int rowAffected = cmd.ExecuteNonQuery();
                        if (rowAffected > 0)
                        {
                            System.Windows.Forms.MessageBox.Show("Delated successfully ");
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

        private void btnBack_Click(object sender, EventArgs e)
        {
            HR hR = new HR();
            hR.Show();
            this.Hide();
        }
    }
}
