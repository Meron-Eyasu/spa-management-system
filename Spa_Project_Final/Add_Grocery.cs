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
    public partial class Add_Grocery : Form
    {
        public Add_Grocery()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtGroceryID.Text == ""
                  || txtGroceryName.Text == ""
                  || txtGroceryType.Text == ""
                  || txtGroceryQuantity.Text == ""
                  || txtGroceryPrice.Text == ""
                
                 )
            {
                MessageBox.Show(" Insert All Values", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

                SpaContext spaContext = new SpaContext();
                Grocery membersTable = new Grocery();
                membersTable.id = Convert.ToInt32(txtGroceryID.Text);
                membersTable.Type = txtGroceryType.Text;
                membersTable.Name = txtGroceryName.Text;
                membersTable.Price = Convert.ToDouble(txtGroceryPrice.Text);
                membersTable.EntryDate = dateTimePicker1.Value;
                membersTable.Quantity = Convert.ToInt32(txtGroceryQuantity.Text);

                //obj (membersTable inserted to our table)

                spaContext.TbGrocery.Add(membersTable);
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
            if (txtGroceryID.Text == ""
                 || txtGroceryName.Text == ""
                 || txtGroceryType.Text == ""
                 || txtGroceryQuantity.Text == ""
                 || txtGroceryPrice.Text == ""

                )
            {
                MessageBox.Show(" Insert  Values First", "Invalid Data", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else {

                txtGroceryID.Text = "";
                txtGroceryName.Text = "";
                txtGroceryType.Text = "";
                txtGroceryQuantity.Text = "";
                txtGroceryPrice.Text = "";
                dateTimePicker1.Value = DateTime.Today;
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SpaContext spaContext = new SpaContext();
            dataGridView1.ReadOnly = true;
            DataGridViewImageColumn picCol = new DataGridViewImageColumn();
            dataGridView1.RowTemplate.Height = 80;
            var temps = from t in spaContext.TbGrocery
                        select new { Id = t.id, Type = t.Type, Name = t.Name, price = t.Price, Entry_date = t.EntryDate,Quantity=t.Quantity };

            dataGridView1.DataSource = temps.ToList();

            dataGridView1.AllowUserToAddRows = false;
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtGroceryPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtGroceryQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void txtGroceryID_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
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

        private void btnBack_Click(object sender, EventArgs e)
        {
            GroceryHome groceryHome = new GroceryHome();
            groceryHome.Show();
            this.Hide();
        }
    }
}
