using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Spa_Project_Final
{
    public partial class NonMembers : Form
    {
        public NonMembers()
        {
            InitializeComponent();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SpaContext spaContext = new SpaContext();
            dataGridView1.ReadOnly = true;
            DataGridViewImageColumn picCol = new DataGridViewImageColumn();
            dataGridView1.RowTemplate.Height = 80;
            var temps = from t in spaContext.Non_mem_service
                        select new { t.Id, PackAgeName = t.Name, Duration = t.Duration, Price = t.price };

            dataGridView1.DataSource = temps.ToList();

            dataGridView1.AllowUserToAddRows = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtAddress.Text = "";
            txtEmail.Text = "";
            txtFName.Text = "";
            txtMinit.Text = "";
            txtLName.Text = "";
            txtPhone.Text = "";
            radioBtnMale.Checked = false;
            radioBtnFemale.Checked = false;
            dateTimePicker1.Text = "";
            textBoxHealth.Text = "";
            txtServiceID.Text = "";
            txtPayment.Text = "";
            dateTimePicker1.Value = DateTime.Now;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(txtFName.Text == "" || txtMinit.Text == "" || txtLName.Text == ""
                 || txtPhone.Text == "" || txtEmail.Text == ""
                 || txtAddress.Text == "" && (radioBtnMale.Checked = false)
                 || (radioBtnFemale.Checked = false) && txtPhone.Text == ""
                 || txtEmail.Text == ""
                 || txtAddress.Text == ""
                 || textBoxHealth.Text == " "
                 || txtServiceID.Text ==""
                 || txtPayment.Text==""
                 )
            {
                MessageBox.Show("Insert Data First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

                SpaContext spaContext = new SpaContext();
                TBNonMembers membersTable = new TBNonMembers();
                membersTable.First_Name = txtFName.Text;
                membersTable.Middle_Name = txtMinit.Text;
                if (radioBtnFemale.Checked)
                {
                    char str = 'F';
                    membersTable.Gender = str;
                }
                else if (radioBtnMale.Checked)
                {
                    char str = 'M';
                    membersTable.Gender = str;
                }
                membersTable.Last_Name = txtLName.Text;
                

                membersTable.Address = txtAddress.Text;
                membersTable.HealthCondition = textBoxHealth.Text;
                membersTable.PhoneNum = txtPhone.Text;
                membersTable.Email = txtEmail.Text;
                
                membersTable.Dob = dateTimePicker1.Value;

                membersTable.Payment = Convert.ToDouble(txtPayment.Text);
                membersTable.ServiceId = Convert.ToInt32(txtServiceID.Text);
                //obj (membersTable inserted to our table)

                spaContext.NonMembers.Add(membersTable);
                try
                {
                    spaContext.SaveChanges();
                    MessageBox.Show("New Row Inseerted");

                }
                catch
                {
                    MessageBox.Show("Error", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }



            }
        }

        private void NonMembers_Load(object sender, EventArgs e)
        {
            SpaContext spaContext = new SpaContext();
            dataGridView1.ReadOnly = true;
            DataGridViewImageColumn picCol = new DataGridViewImageColumn();
            dataGridView1.RowTemplate.Height = 80;
            var temps = from t in spaContext.Non_mem_service
                        select new { t.Id, PackAgeName = t.Name, Duration = t.Duration, Price = t.price };

            dataGridView1.DataSource = temps.ToList();

            dataGridView1.AllowUserToAddRows = false;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Reception re = new Reception();
            re.Show();
            this.Hide();
        }
    }
}
