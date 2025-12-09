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
    public partial class SupplierHome : Form
    {
        public SupplierHome()
        {
            InitializeComponent();
        }

        private void SupplierHome_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add_Supplier  modify_Supplier = new Add_Supplier();
            modify_Supplier.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Modify_Supplier modify_Supplier = new Modify_Supplier();
            modify_Supplier.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Sales sales = new Sales();
            sales.Show();
            this.Hide();
        }
    }
}
