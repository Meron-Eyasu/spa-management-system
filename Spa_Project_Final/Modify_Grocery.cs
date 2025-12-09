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
    public partial class Modify_Grocery : Form
    {
        public Modify_Grocery()
        {
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (txtGroceryID.Text == ""
                 & txtGroceryName.Text == ""
                 & txtGroceryType.Text == ""
                & txtGroceryQuantity.Text == ""
               &txtGroceryPrice.Text == ""
            )
            {
                MessageBox.Show("Write First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                txtGroceryID.Text = "";
                txtGroceryName.Text = "";
                txtGroceryType.Text = "";
                txtGroceryQuantity.Text = "";
                txtGroceryPrice.Text = "";
                dateTimePicker1.Value = DateTime.Now;
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SpaContext spaContext = new SpaContext();
            dataGridView1.ReadOnly = true;
            DataGridViewImageColumn picCol = new DataGridViewImageColumn();
            dataGridView1.RowTemplate.Height = 80;
            var temps = from t in spaContext.TbGrocery
                        select new { Id = t.id, Type = t.Type, Name = t.Name, price = t.Price, Entry_date = t.EntryDate, Quantity = t.Quantity };

            dataGridView1.DataSource = temps.ToList();

            dataGridView1.AllowUserToAddRows = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtGroceryID.Text == ""
                  || txtGroceryName.Text == ""
                  || txtGroceryType.Text == ""
                  || txtGroceryQuantity.Text == ""
                  || txtGroceryPrice.Text == ""
             )
            {
                MessageBox.Show("Insert Value First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

                SpaContext spaContext = new SpaContext();
                var updateList = spaContext.TbGrocery.Find(dataGridView1.SelectedCells[0].Value);
                if (updateList != null)
                {
                    updateList.id = Convert.ToInt32(txtGroceryID.Text);
                    updateList.Type = txtGroceryType.Text;
                    updateList.Name = txtGroceryName.Text;
                    updateList.Price = Convert.ToDouble(txtGroceryPrice.Text);
                    updateList.EntryDate = dateTimePicker1.Value;
                    updateList.Quantity = Convert.ToInt32(txtGroceryQuantity.Text);
                    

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
                var updateList = spaContext.TbGrocery.Find(dataGridView1.SelectedCells[0].Value);
                if (updateList != null)
                {

                    spaContext.TbGrocery.Remove(updateList);
                    spaContext.SaveChanges();
                    MessageBox.Show(" Data Delated ");
                }
            }
            catch
            {
                MessageBox.Show("Select From The GridView First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
         
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void txtGroceryID_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtGroceryPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            GroceryHome groceryHome = new GroceryHome();
            groceryHome.Show();
            this.Hide();

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            txtGroceryID.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtGroceryName.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            txtGroceryQuantity.Text = dataGridView1.CurrentRow.Cells[5].Value.ToString();
            txtGroceryPrice.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();

            DateTime dt = DateTime.Parse(dataGridView1.CurrentRow.Cells[4].Value.ToString(), CultureInfo.InvariantCulture);
            dateTimePicker1.Value = dt;

            txtGroceryType.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();

        }
    }
}
