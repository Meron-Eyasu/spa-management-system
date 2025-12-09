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
    public partial class GroceryHome : Form
    {
        public GroceryHome()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Add_Grocery add_Grocery = new Add_Grocery();
            add_Grocery.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Modify_Grocery modify_Grocery = new Modify_Grocery();
            modify_Grocery.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Sales s = new Sales();
            s.Show();
            this.Hide();
        }
    }
}
