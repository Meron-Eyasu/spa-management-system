using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Spa_Project_Final
{
    public partial class Member : Form
    {
        public Member()
        {
            InitializeComponent();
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

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (txtFName.Text == "" || txtMinit.Text == "" || txtLName.Text == ""
                 || txtPhone.Text == "" || txtEmail.Text == ""
                 || txtAddress.Text == "" || (radioBtnMale.Checked = false)
                 || (radioBtnFemale.Checked = false) && txtPhone.Text == ""
                 || txtEmail.Text == ""
                 || txtAddress.Text == ""
                 || textBoxHealth.Text == " "
                 || picMember.Image == null
                 || cmPackPax.SelectedIndex == -1
                 || cmPackType.SelectedIndex == -1
                 )
            {
                MessageBox.Show("Insert Data First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

                SpaContext spaContext = new SpaContext();
                MembersTable membersTable = new MembersTable();
                membersTable.First_Name = txtFName.Text;
                membersTable.Middle_Name = txtMinit.Text;
                if (radioBtnFemale.Checked)
                {
                    String str = "Female";
                    membersTable.Gender = str;
                }
                else if (radioBtnMale.Checked)
                {
                    String str = "Male";
                    membersTable.Gender = str;
                }
                membersTable.Last_Name = txtLName.Text;
                if (cmPackType.SelectedIndex == 0)
                {
                    membersTable.Package_Type = "Annual";
                }

                else if (cmPackType.SelectedIndex == 1)
                {
                    membersTable.Package_Type = "Half-Year";
                }

                else if (cmPackType.SelectedIndex == 2)
                {
                    membersTable.Package_Type = "Monthly";
                }

                membersTable.Address = txtAddress.Text;
                membersTable.HealthCondition = textBoxHealth.Text;
                membersTable.PhoneNum = txtPhone.Text;
                membersTable.Email = txtEmail.Text;
                MemoryStream pic = new MemoryStream();
                picMember.Image.Save(pic, picMember.Image.RawFormat);
                membersTable.picture = pic.ToArray();
                membersTable.Dob = dateTimePicker1.Value;

                if (cmPackPax.SelectedIndex == 0)
                {
                    membersTable.Package_Pax = "Single";
                }

                else if (cmPackPax.SelectedIndex == 1)
                {
                    membersTable.Package_Pax = "Couple";
                }

                else if (cmPackPax.SelectedIndex == 2)
                {
                    membersTable.Package_Pax = "Familly";
                }

                membersTable.Package_Start_date = dateTimePickerStartdate.Value;

                membersTable.PackId = Convert.ToInt32(PackId.Text);
                //obj (membersTable inserted to our table)

                spaContext.Members.Add(membersTable);
                try
                {
                    spaContext.SaveChanges();
                    MessageBox.Show("New Row INseerted");

                }
                catch
                {
                    MessageBox.Show("Error", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }



            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (cmPackPax.SelectedIndex == -1
                                 || cmPackType.SelectedIndex == -1)
            {
                MessageBox.Show("Select Pack Type And Pack Pax First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    if (cmPackPax.SelectedIndex == 0 && cmPackType.SelectedIndex == 0)
                    {

                        SpaContext spaContext = new SpaContext();
                        dataGridView1.ReadOnly = true;
                        DataGridViewImageColumn picCol = new DataGridViewImageColumn();
                        dataGridView1.RowTemplate.Height = 80;
                        var temps = from t in spaContext.SingleAnnualPack
                                    select new { t.Id, PackAgeName = t.PackName, Service1 = t.Service1, Service2 = t.Service2, Service3 = t.Service3, Price = t.price };

                        dataGridView1.DataSource = temps.ToList();

                        dataGridView1.AllowUserToAddRows = false;

                    }
                    else if (cmPackPax.SelectedIndex == 0 && cmPackType.SelectedIndex == 1)
                    {

                        SpaContext spaContext = new SpaContext();
                        dataGridView1.ReadOnly = true;
                        DataGridViewImageColumn picCol = new DataGridViewImageColumn();
                        dataGridView1.RowTemplate.Height = 80;
                        var temps = from t in spaContext.SingleHalfYrPack
                                    select new { t.Id, PackAgeName = t.PackName, Service1 = t.Service1, Service2 = t.Service2, Service3 = t.Service3, Price = t.price };

                        dataGridView1.DataSource = temps.ToList();

                        dataGridView1.AllowUserToAddRows = false;

                    }

                    else if (cmPackPax.SelectedIndex == 0 && cmPackType.SelectedIndex == 2)
                    {

                        SpaContext spaContext = new SpaContext();
                        dataGridView1.ReadOnly = true;
                        DataGridViewImageColumn picCol = new DataGridViewImageColumn();
                        dataGridView1.RowTemplate.Height = 80;
                        var temps = from t in spaContext.SingleMonthlyPack
                                    select new { t.Id, PackAgeName = t.PackName, Service1 = t.Service1, Service2 = t.Service2, Service3 = t.Service3, Price = t.price };

                        dataGridView1.DataSource = temps.ToList();

                        dataGridView1.AllowUserToAddRows = false;

                    }

                    else if (cmPackPax.SelectedIndex == 1 && cmPackType.SelectedIndex == 0)
                    {

                        SpaContext spaContext = new SpaContext();
                        dataGridView1.ReadOnly = true;
                        DataGridViewImageColumn picCol = new DataGridViewImageColumn();
                        dataGridView1.RowTemplate.Height = 80;
                        var temps = from t in spaContext.CoupleAnnualPack
                                    select new { t.Id, PackAgeName = t.PackName, Service1 = t.Service1, Service2 = t.Service2, Service3 = t.Service3, Price = t.price };

                        dataGridView1.DataSource = temps.ToList();

                        dataGridView1.AllowUserToAddRows = false;

                    }

                    else if (cmPackPax.SelectedIndex == 1 && cmPackType.SelectedIndex == 1)
                    {

                        SpaContext spaContext = new SpaContext();
                        dataGridView1.ReadOnly = true;
                        DataGridViewImageColumn picCol = new DataGridViewImageColumn();
                        dataGridView1.RowTemplate.Height = 80;
                        var temps = from t in spaContext.CoupleHalfYrPack
                                    select new { t.Id, PackAgeName = t.PackName, Service1 = t.Service1, Service2 = t.Service2, Service3 = t.Service3, Price = t.price };

                        dataGridView1.DataSource = temps.ToList();

                        dataGridView1.AllowUserToAddRows = false;

                    }

                    else if (cmPackPax.SelectedIndex == 1 && cmPackType.SelectedIndex == 2)
                    {

                        SpaContext spaContext = new SpaContext();
                        dataGridView1.ReadOnly = true;
                        DataGridViewImageColumn picCol = new DataGridViewImageColumn();
                        dataGridView1.RowTemplate.Height = 80;
                        var temps = from t in spaContext.CoupleMonthlyPack
                                    select new { t.Id, PackAgeName = t.PackName, Service1 = t.Service1, Service2 = t.Service2, Service3 = t.Service3, Price = t.price };

                        dataGridView1.DataSource = temps.ToList();

                        dataGridView1.AllowUserToAddRows = false;

                    }



                    else if (cmPackPax.SelectedIndex == 2 && cmPackType.SelectedIndex == 0)
                    {

                        SpaContext spaContext = new SpaContext();
                        dataGridView1.ReadOnly = true;
                        DataGridViewImageColumn picCol = new DataGridViewImageColumn();
                        dataGridView1.RowTemplate.Height = 80;
                        var temps = from t in spaContext.GroupAnnualPack
                                    select new { t.Id, PackAgeName = t.PackName, Service1 = t.Service1, Service2 = t.Service2, Service3 = t.Service3, Price = t.price };

                        dataGridView1.DataSource = temps.ToList();

                        dataGridView1.AllowUserToAddRows = false;

                    }

                    else if (cmPackPax.SelectedIndex == 2 && cmPackType.SelectedIndex == 1)
                    {

                        SpaContext spaContext = new SpaContext();
                        dataGridView1.ReadOnly = true;
                        DataGridViewImageColumn picCol = new DataGridViewImageColumn();
                        dataGridView1.RowTemplate.Height = 80;
                        var temps = from t in spaContext.GroupHalfYrPack
                                    select new { t.Id, PackAgeName = t.PackName, Service1 = t.Service1, Service2 = t.Service2, Service3 = t.Service3, Price = t.price };

                        dataGridView1.DataSource = temps.ToList();

                        dataGridView1.AllowUserToAddRows = false;

                    }

                    else if (cmPackPax.SelectedIndex == 2 && cmPackType.SelectedIndex == 2)
                    {

                        SpaContext spaContext = new SpaContext();
                        dataGridView1.ReadOnly = true;
                        DataGridViewImageColumn picCol = new DataGridViewImageColumn();
                        dataGridView1.RowTemplate.Height = 80;
                        var temps = from t in spaContext.GroupMonthlyPack
                                    select new { t.Id, PackAgeName = t.PackName, Service1 = t.Service1, Service2 = t.Service2, Service3 = t.Service3, Price = t.price };

                        dataGridView1.DataSource = temps.ToList();

                        dataGridView1.AllowUserToAddRows = false;

                    }
                }
                catch
                {
                    MessageBox.Show("Error", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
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

        private void label16_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Reception reception = new Reception();
            reception.Show();
            this.Hide();
        }
    }
}
