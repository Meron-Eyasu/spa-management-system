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
    public partial class ProductHome : Form
    {
        public ProductHome()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add_Products add_Products = new Add_Products();
            add_Products.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Modify_Product modify_Product = new Modify_Product();
            modify_Product.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Sales productHome = new Sales();
            productHome.Show();
            this.Hide();
        }
    }
}
