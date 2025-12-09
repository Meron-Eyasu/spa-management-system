using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Spa_Project_Final
{
    public partial class Non_Member_Update : Form
    {
        public Non_Member_Update()
        {
            InitializeComponent();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SpaContext spaContext = new SpaContext();
            dataGridView1.ReadOnly = true;
            DataGridViewImageColumn picCol = new DataGridViewImageColumn();
            dataGridView1.RowTemplate.Height = 80;
            var temps = from t in spaContext.NonMembers
                        select new { Id = t.Id, FirstName = t.First_Name, MiddleName = t.Middle_Name, LastName = t.Last_Name, HealthCondition = t.HealthCondition, Number = t.PhoneNum, Email = t.Email, Dob = t.Dob,ServiceId=t.ServiceId,Payment=t.Payment  };

            dataGridView1.DataSource = temps.ToList();

            dataGridView1.AllowUserToAddRows = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(txtFName.Text == "" || txtMinit.Text == "" || txtLName.Text == ""
                  || txtPhone.Text == "" || txtEmail.Text == ""
                  || txtAddress.Text == ""  || txtPhone.Text == ""
                  || txtEmail.Text == ""
                  || txtAddress.Text == ""
                  || textBoxHealth.Text == " "
                  || txtServiceID.Text == ""
                  || txtPayment.Text == ""
                  )
            {
                MessageBox.Show("Insert Data First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

                SpaContext spaContext = new SpaContext();
                var updateList = spaContext.NonMembers.Find(dataGridView1.SelectedCells[0].Value);
                if (updateList != null)
                {
                    updateList.First_Name = txtFName.Text;
                    updateList.Last_Name = txtLName.Text;
                    updateList.Middle_Name = txtMinit.Text;
                  updateList.Address = txtAddress.Text;
                    updateList.HealthCondition = textBoxHealth.Text;
                    updateList.PhoneNum = txtPhone.Text;
                    updateList.Email = txtEmail.Text;
                    
                  
                    updateList.Dob = dateTimePicker1.Value;
                    updateList.Payment = Convert.ToInt32(txtPayment.Text);
                    updateList.ServiceId = Convert.ToInt32(txtServiceID.Text);



                    spaContext.SaveChanges();
                    MessageBox.Show(" Data Updated");
                }





            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                SpaContext spaContext = new SpaContext();
                var updateList = spaContext.NonMembers.Find(dataGridView1.SelectedCells[0].Value);
                if (updateList != null)
                {

                    spaContext.NonMembers.Remove(updateList);
                    spaContext.SaveChanges();
                    MessageBox.Show(" Data delated ");
                }
            }
           catch
            {
                MessageBox.Show("Select Data First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Non_Member_Update_Load(object sender, EventArgs e)
        {
            SpaContext spaContext = new SpaContext();
            dataGridView1.ReadOnly = true;
            DataGridViewImageColumn picCol = new DataGridViewImageColumn();
            dataGridView1.RowTemplate.Height = 80;
            var temps = from t in spaContext.NonMembers
                        select new { Id = t.Id, FirstName = t.First_Name, MiddleName = t.Middle_Name, LastName = t.Last_Name, HealthCondition = t.HealthCondition, Number = t.PhoneNum, Email = t.Email, Dob = t.Dob, ServiceId = t.ServiceId, Payment = t.Payment };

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
            dateTimePicker1.Text = "";
            textBoxHealth.Text = "";
            txtServiceID.Text = "";
            txtPayment.Text = "";
            dateTimePicker1.Value = DateTime.Now;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Reception re = new Reception();
            re.Show();
            this.Hide();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtFName.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtMinit.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtLName.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            textBoxHealth.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            txtPhone.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            txtEmail.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            txtServiceID.Text = dataGridView1.CurrentRow.Cells[8].Value.ToString();
            txtPayment.Text = dataGridView1.CurrentRow.Cells[8].Value.ToString();

            DateTime dt = DateTime.Parse(dataGridView1.CurrentRow.Cells[7].Value.ToString(), CultureInfo.InvariantCulture);
            dateTimePicker1.Value = dt;
        }
    }
}
