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
    public partial class Modify_Product : Form
    {
        public Modify_Product()
        {
            InitializeComponent();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtProductName.Text == ""
               || txtProductType.Text == ""
               || textBoxPId.Text == ""
               || textBoxPrice.Text == ""
              )
            {
                MessageBox.Show("Insert Value First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {

                SpaContext spaContext = new SpaContext();
                var updateList = spaContext.Tb1Product.Find(dataGridView1.SelectedCells[0].Value);
                if(updateList != null)
                {
                    updateList.Id = Convert.ToInt32(textBoxPId.Text);
                    updateList.Type = txtProductType.Text;
                    updateList.Name = txtProductName.Text;
                    updateList.price = Convert.ToDouble(textBoxPrice.Text);
                    updateList.Entry_date = dateTimePicker1.Value;
                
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
            var temps = from t in spaContext.Tb1Product
                        select new { Id = t.Id, Type = t.Type, Name = t.Name, price = t.price, Entry_date = t.Entry_date };

            dataGridView1.DataSource = temps.ToList();

            dataGridView1.AllowUserToAddRows = false;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                SpaContext spaContext = new SpaContext();
                var updateList = spaContext.Tb1Product.Find(dataGridView1.SelectedCells[0].Value);
                if (updateList != null)
                {
                    spaContext.Tb1Product.Remove(updateList);
                    spaContext.SaveChanges();
                    MessageBox.Show(" Data delated ");
                }
            }
           
            catch
            {
                MessageBox.Show("Select From The GridView First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            if (txtProductName.Text == ""
   || txtProductType.Text == ""
   || textBoxPId.Text == ""
   || textBoxPrice.Text == ""
  )
            {
                MessageBox.Show("Insert Value First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                txtProductName.Text = "";
                txtProductType.Text = "";
                textBoxPId.Text = "";
                textBoxPrice.Text = "";
                dateTimePicker1.Value = DateTime.Now;
            }
           
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            textBoxPId.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtProductType.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtProductName.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            textBoxPrice.Text = dataGridView1.CurrentRow.Cells[3].Value.ToString();
            DateTime dt = DateTime.Parse(dataGridView1.CurrentRow.Cells[4].Value.ToString(), CultureInfo.InvariantCulture);
            dateTimePicker1.Value = dt;

        }

        private void label7_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            ProductHome productHome = new ProductHome();
            productHome.Show();
            this.Hide();
        }
    }
}
