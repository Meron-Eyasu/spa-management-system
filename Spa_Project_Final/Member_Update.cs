using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Spa_Project_Final
{
    public partial class Member_Update : Form
    {
        public Member_Update()
        {
            InitializeComponent();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtFName.Text == "" || txtMinit.Text == "" || txtLName.Text == ""
                 || txtPhone.Text == "" || txtEmail.Text == ""
                 || txtAddress.Text == "" && (radioBtnMale.Checked = false)
                 || (radioBtnFemale.Checked = false) && txtPhone.Text == ""
                 || txtEmail.Text == ""
                 || txtAddress.Text == ""
                 || textBoxHealth.Text == " "
                 || picMember.Image == null
                 || cmPackPax.SelectedIndex == -1
                 || cmPackType.SelectedIndex == -1
                 )
            {
                MessageBox.Show("Insert All Values", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

                SpaContext spaContext = new SpaContext();
                var updateList = spaContext.Members.Find(dataGridView1.SelectedCells[0].Value);
                if (updateList != null)
                {
                    updateList.First_Name = txtFName.Text;
                    updateList.Last_Name = txtLName.Text;
                    updateList.Middle_Name = txtMinit.Text;
                    if (radioBtnFemale.Checked)
                    {
                        String str = "Female";
                        updateList.Gender = str;
                    }
                    else if (radioBtnMale.Checked)
                    {
                        String str = "Male";
                        updateList.Gender = str;
                    }

                    if (cmPackType.SelectedIndex == 0)
                    {
                        updateList.Package_Type = "Annual";
                    }

                    else if (cmPackType.SelectedIndex == 1)
                    {
                        updateList.Package_Type = "Half-Year";
                    }

                    else if (cmPackType.SelectedIndex == 2)
                    {
                        updateList.Package_Type = "Monthly";
                    }

                    if (cmPackPax.SelectedIndex == 0)
                    {
                        updateList.Package_Pax = "Single";
                    }

                    else if (cmPackPax.SelectedIndex == 1)
                    {
                        updateList.Package_Pax = "Couple";
                    }

                    else if (cmPackPax.SelectedIndex == 2)
                    {
                        updateList.Package_Pax = "Familly";
                    }

                    updateList.Address = txtAddress.Text;
                    updateList.HealthCondition = textBoxHealth.Text;
                    updateList.PhoneNum = txtPhone.Text;
                    updateList.Email = txtEmail.Text;
                    MemoryStream pic = new MemoryStream();
                    picMember.Image.Save(pic, picMember.Image.RawFormat);
                    updateList.picture = pic.ToArray();
                    updateList.Dob = dateTimePicker1.Value;
                    updateList.Package_Start_date = dateTimePickerStartdate.Value;



                    spaContext.SaveChanges();
                    MessageBox.Show(" Data Updated");
                }





            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SpaContext spaContext = new SpaContext();
            dataGridView1.ReadOnly = true;
            DataGridViewImageColumn picCol = new DataGridViewImageColumn();
            dataGridView1.RowTemplate.Height = 80;
            var temps = from t in spaContext.Members
                        select new { Id = t.Id, FirstName = t.First_Name, MiddleName = t.Middle_Name, LastName = t.Last_Name, Gender = t.Gender, PackType = t.Package_Type,packPax=t.Package_Pax,StartDate=t.Package_Start_date,HealthCondition=t.HealthCondition,Number=t.PhoneNum,Email=t.Email ,Dob=t.Dob,Address=t.Address,PackId=t.PackId,picture=t.picture};

            dataGridView1.DataSource = temps.ToList();

            dataGridView1.AllowUserToAddRows = false;
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Select Image(*.jpg;*.png;*.gif)|*.jpg;*.png;*gif";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                picMember.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                SpaContext spaContext = new SpaContext();
                var updateList = spaContext.Members.Find(dataGridView1.SelectedCells[0].Value);
                if (updateList != null)
                {

                    spaContext.Members.Remove(updateList);
                    spaContext.SaveChanges();
                    MessageBox.Show(" Data Delated ");
                }
            }
            catch
            {
                MessageBox.Show("Select First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
          
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtFName.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtMinit.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtLName.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            if (dataGridView1.CurrentRow.Cells[4].Value.ToString() == "F" )
            {
                radioBtnFemale.Checked = true;
            }
            else
            {
                radioBtnMale.Checked = true;
            }
           

            DateTime dt = DateTime.Parse(dataGridView1.CurrentRow.Cells[7].Value.ToString(), CultureInfo.InvariantCulture);
            dateTimePickerStartdate.Value = dt;
            DateTime dt1 = DateTime.Parse(dataGridView1.CurrentRow.Cells[11].Value.ToString(), CultureInfo.InvariantCulture);
            dateTimePickerStartdate.Value = dt1;
            textBoxHealth.Text = dataGridView1.CurrentRow.Cells[8].Value.ToString();
            txtPhone.Text = dataGridView1.CurrentRow.Cells[9].Value.ToString();
            txtEmail.Text = dataGridView1.CurrentRow.Cells[10].Value.ToString();
            byte[] imgData = (byte[])dataGridView1.CurrentRow.Cells[14].Value;
            MemoryStream picture = new MemoryStream(imgData);
            picMember.Image = Image.FromStream(picture);
            txtAddress.Text= dataGridView1.CurrentRow.Cells[12].Value.ToString();
            PackId.Text = dataGridView1.CurrentRow.Cells[13].Value.ToString();
            if (dataGridView1.CurrentRow.Cells[5].Value.ToString() == "Annual")
            {
                cmPackType.SelectedIndex = 0;
            }
            else if (dataGridView1.CurrentRow.Cells[5].Value.ToString() == "Quartely")
            {
                cmPackType.SelectedIndex = 1;
            }
            else if (dataGridView1.CurrentRow.Cells[5].Value.ToString() == "Monthly")
            {
                cmPackType.SelectedIndex = 2;
            }

            if (dataGridView1.CurrentRow.Cells[6].Value.ToString() == "Single")
            {
                cmPackPax.SelectedIndex = 0;
            }
            else if (dataGridView1.CurrentRow.Cells[6].Value.ToString() == "Couple")
            {
                cmPackPax.SelectedIndex = 1;
            }
            else if (dataGridView1.CurrentRow.Cells[6].Value.ToString() == "Family")
            {
                cmPackPax.SelectedIndex = 2;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Reception re = new Reception();
            re.Show();
            this.Hide();
        }

        private void Member_Update_Load(object sender, EventArgs e)
        {
            SpaContext spaContext = new SpaContext();
            dataGridView1.ReadOnly = true;
            DataGridViewImageColumn picCol = new DataGridViewImageColumn();
            dataGridView1.RowTemplate.Height = 80;
            var temps = from t in spaContext.Members
                        select new { Id = t.Id, FirstName = t.First_Name, MiddleName = t.Middle_Name, LastName = t.Last_Name, Gender = t.Gender, PackType = t.Package_Type, packPax = t.Package_Pax, StartDate = t.Package_Start_date, HealthCondition = t.HealthCondition, Number = t.PhoneNum, Email = t.Email, Dob = t.Dob, Address = t.Address, PackId = t.PackId, picture = t.picture };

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
            radioBtnMale.Checked = false;
            radioBtnFemale.Checked = false;
            picMember.Image = null;
            cmPackPax.SelectedIndex = -1;
            cmPackType.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
            textBoxHealth.Text = "";
            PackId.Text = "";
            dateTimePickerStartdate.Value = DateTime.Now;
        }
    }
}
