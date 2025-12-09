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
    public partial class Add_Supplier : Form
    {
        public Add_Supplier()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtAddress.Text == ""
              || txtEmail.Text == ""
              || txtItem.Text == ""
              || txtPhone.Text == ""
               || txtSupplierID.Text == ""
              || txtSupplierName.Text == ""
               || txtExeprience.Text==""  )
            {
                MessageBox.Show(" Insert All Values", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            else
            {

                SpaContext spaContext = new SpaContext();
                tblSupplier membersTable = new tblSupplier();
                membersTable.Id = Convert.ToInt32(txtSupplierID.Text);
                membersTable.Item = txtItem.Text;
                membersTable.Name = txtSupplierName.Text;
                membersTable.Phone = txtPhone.Text;
                membersTable.Start_date = dateTimePicker1.Value;
                membersTable.Exeperience = txtExeprience.Text;
                membersTable.Email = txtEmail.Text;
                membersTable.Address = txtAddress.Text;
              
                //obj (membersTable inserted to our table)

                spaContext.Tb1Supplier.Add(membersTable);
                try
                {
                    spaContext.SaveChanges();
                    MessageBox.Show("New Row INseerted");

                }
                catch
                {
                    MessageBox.Show("erorr");
                }



            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSupplierID.Text = "";
            txtSupplierName.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
            txtExeprience.Text = "";
            txtItem.Text = "";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {

            SpaContext spaContext = new SpaContext();
            dataGridView1.ReadOnly = true;
            DataGridViewImageColumn picCol = new DataGridViewImageColumn();
            dataGridView1.RowTemplate.Height = 80;
            var temps = from t in spaContext.Tb1Supplier
                        select new { Id = t.Id, Name = t.Name, Number = t.Phone, Email = t.Email, Address = t.Address,Exp=t.Exeperience,Item=t.Item,StartDate=t.Start_date };

            dataGridView1.DataSource = temps.ToList();

            dataGridView1.AllowUserToAddRows = false;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            SupplierHome supplierHome = new SupplierHome();
            supplierHome.Show();
            this.Hide();
        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            txtSupplierID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtSupplierName.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtPhone.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtEmail.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            txtAddress.Text = dataGridView1.CurrentRow.Cells[4].Value.ToString();
            txtExeprience.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            txtItem.Text = dataGridView1.CurrentRow.Cells[6].Value.ToString();
            DateTime dt = DateTime.Parse(dataGridView1.CurrentRow.Cells[7].Value.ToString(), CultureInfo.InvariantCulture);
            dateTimePicker1.Value = dt;

        }

        private void label9_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
