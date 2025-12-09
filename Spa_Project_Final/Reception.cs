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
    public partial class Reception : Form
    {
        public Reception()
        {
            InitializeComponent();
        }

      
       

        private void Reception_Load(object sender, EventArgs e)
        {

        }

        private void btnFoodAndDrinks_Click_1(object sender, EventArgs e)
        {
            Sell_Foods sellFoods = new Sell_Foods();
            sellFoods.Show();
            this.Hide();
        }

        private void btnMember_Click_1(object sender, EventArgs e)
        {
            Member member = new Member();
            member.Show();
            this.Hide();
        }

        private void btnNonMember_Click(object sender, EventArgs e)
        {
            NonMembers NonMember = new NonMembers();
            NonMember.Show();
            this.Hide();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ProductSell productSell = new ProductSell();
            productSell.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Member_Update member_Update = new Member_Update();
            member_Update.Show();
            this.Hide();
        }

        private void btnModifyNonMembers_Click(object sender, EventArgs e)
        {
            Non_Member_Update nmu = new Non_Member_Update();
            nmu.Show();
            this.Hide();
        }

        private void lblBooking_Click(object sender, EventArgs e)
        {

        }
    }
}
