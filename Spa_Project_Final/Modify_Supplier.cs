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
    public partial class Modify_Supplier : Form
    {
        public Modify_Supplier()
        {
            InitializeComponent();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtAddress.Text == ""
               || txtEmail.Text == ""
               || txtExeprience.Text == ""
               || txtItem.Text == ""
               || txtPhone.Text == ""
               || txtSupplierName.Text == ""
               || txtSupplierID.Text == ""
              )
            {
                MessageBox.Show("Insert all Values");
            }
            else
            {

                SpaContext spaContext = new SpaContext();
                var updateList = spaContext.Tb1Supplier.Find(dataGridView1.SelectedCells[0].Value);
                if (updateList != null)
                {
                    updateList.Id = Convert.ToInt32(txtSupplierID.Text);
                    updateList.Name = txtSupplierName.Text;
                    updateList.Phone = txtPhone.Text;
                    updateList.Address = txtAddress.Text;
                    updateList.Email = txtEmail.Text;
                    updateList.Item = txtItem.Text;
                    updateList.Exeperience = txtExeprience.Text;
                    updateList.Start_date = dateTimePicker1.Value;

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
            var temps = from t in spaContext.Tb1Supplier
                        select new { Id = t.Id, Name = t.Name, Number = t.Phone, Email = t.Email, Address = t.Address, Exp = t.Exeperience, Item = t.Item };

            dataGridView1.DataSource = temps.ToList();

            dataGridView1.AllowUserToAddRows = false;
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

        private void btnDelate_Click(object sender, EventArgs e)
        {
            SpaContext spaContext = new SpaContext();
            var updateList = spaContext.Tb1Supplier.Find(dataGridView1.SelectedCells[0].Value);
            if (updateList != null)
            {

                spaContext.Tb1Supplier.Remove(updateList);
                spaContext.SaveChanges();
                MessageBox.Show(" Data Delated ");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            SupplierHome supplierHome = new SupplierHome();
            supplierHome.Show();
            this.Hide();
        }
    }
}
