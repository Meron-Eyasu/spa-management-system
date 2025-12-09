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
    public partial class Add_Products : Form
    {
        public Add_Products()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtProductName.Text==""
                ||txtProductType.Text==""
                || textBoxPId.Text==""
                || textBoxPrice.Text==""
               )
            {
                MessageBox.Show("Insert all Values");
            }
            else
            {

                SpaContext spaContext = new SpaContext();
                tblProduct membersTable = new tblProduct();
                membersTable.Id = Convert.ToInt32(textBoxPId.Text);
                membersTable.Type = txtProductType.Text;
                membersTable.Name = txtProductName.Text;
                membersTable.price = Convert.ToDouble(textBoxPrice.Text);
                membersTable.Entry_date = dateTimePicker1.Value;

                //obj (membersTable inserted to our table)

                spaContext.Tb1Product.Add(membersTable);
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

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SpaContext spaContext = new SpaContext();
            dataGridView1.ReadOnly = true;
            DataGridViewImageColumn picCol = new DataGridViewImageColumn();
            dataGridView1.RowTemplate.Height = 80;
            var temps = from t in spaContext.Tb1Product
                        select new { Id=t.Id, Type = t.Type, Name = t.Name, price = t.price, Entry_date = t.Entry_date };

            dataGridView1.DataSource = temps.ToList();

            dataGridView1.AllowUserToAddRows = false;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (txtProductName.Text == ""
                 || txtProductType.Text == ""
                 || textBoxPId.Text == ""
                 || textBoxPrice.Text == ""
                )
            {
                MessageBox.Show("Enter all Data First", "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void label6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            textBoxPId.Text = dataGridView1.CurrentRow.Cells[0].Value.ToString();
            txtProductType.Text = dataGridView1.CurrentRow.Cells[1].Value.ToString();
            txtProductName.Text = dataGridView1.CurrentRow.Cells[2].Value.ToString();
            textBoxPrice.Text= dataGridView1.CurrentRow.Cells[3].Value.ToString();

            DateTime dt = DateTime.Parse(dataGridView1.CurrentRow.Cells[4].Value.ToString(), CultureInfo.InvariantCulture);
            dateTimePicker1.Value = dt;


        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            ProductHome productHome = new ProductHome();
            productHome.Show();
            this.Hide();
        }
    }
}
