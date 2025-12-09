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
    public partial class Sell_Foods : Form
    {
        double CucumberSandwichp = 80.0, CheeseandWheatcrackerp = 150.0, DicedVeggiewithDippingp = 200.0, VeggieWrap = 180.0, PastaSaladp = 120.0, CucumberSaladp = 90.0;
        double StrawberryJuicep = 40.0, AvocadoJuicep = 35.0, VeggieWrapp = 67.0, VanillaCoffeeShakep = 25.0, MintavocadoShakep = 50.0, BeetShakep = 30.0, BottledWaterp = 20.0;
        double CucumberSandwichtp, CheeseandWheatcrackertp, DicedVeggiewithDippingtp, VeggieWraptp, PastaSaladtp, CucumberSaladtp, StrawberryJuicetp, AvocadoJuicetp, VanillaCoffeeShaketp, MintavocadoShaketp, BeetShaketp, BottledWatertp, tax, total;

        private void swarmaCHeck_CheckedChanged(object sender, EventArgs e)
        {
            if (swarmaCHeck.Checked == true)
            {
                swarmaTextbox.Enabled = true;
            }
            if (swarmaCHeck.Checked == false)
            {
                swarmaTextbox.Enabled = false;
                swarmaTextbox.Text = "0";
            }
        }

        private void noodlesCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (noodlesCheck.Checked == true)
            {
                noodlesTextbox.Enabled = true;
            }
            if (noodlesCheck.Checked == false)
            {
                noodlesTextbox.Enabled = false;
                noodlesTextbox.Text = "0";
            }
        }

        private void pastaCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (pastaCheck.Checked == true)
            {
                pastaTextbox.Enabled = true;
            }
            if (pastaCheck.Checked == false)
            {
                pastaTextbox.Enabled = false;
                pastaTextbox.Text = "0";
            }
        }

        private void pizzaCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (pizzaCheck.Checked == true)
            {
                pizzaTextbox.Enabled = true;
            }
            if (pizzaCheck.Checked == false)
            {
                pizzaTextbox.Enabled = false;
                pizzaTextbox.Text = "0";
            }
        }

        private void cokeCheck_CheckedChanged(object sender, EventArgs e)
        {
            if(cokeCheck.Checked == true)
            {
                cokeTextbox.Enabled = true;
            }
            if (cokeCheck.Checked == false)
            {
                cokeTextbox.Enabled = false;
                cokeTextbox.Text = "0";
            }
        }

        private void dewCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (dewCheck.Checked == true)
            {
                dewTextbox.Enabled = true;
            }
            if (dewCheck.Checked == false)
            {
                dewTextbox.Enabled = false;
                dewTextbox.Text = "0";
            }
        }

        private void chocoShakeCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (chocoShakeCheck.Checked == true)
            {
                chocoshakeTextbox.Enabled = true;
            }
            if (chocoShakeCheck.Checked == false)
            {
                chocoshakeTextbox.Enabled = false;
                chocoshakeTextbox.Text = "0";
            }
        }

        private void mintShakeCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (mintShakeCheck.Checked == true)
            {
                mintshakeTextbox.Enabled = true;
            }
            if (mintShakeCheck.Checked == false)
            {
                mintshakeTextbox.Enabled = false;
                mintshakeTextbox.Text = "0";
            }
        }

        private void dougnautCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (dougnautCheck.Checked == true)
            {
                dougnautTextbox.Enabled = true;
            }
            if (dougnautCheck.Checked == false)
            {
                dougnautTextbox.Enabled = false;
                dougnautTextbox.Text = "0";
            }
        }

        private void icecreamCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (icecreamCheck.Checked == true)
            {
                icecreamTexbox.Enabled = true;
            }
            if (icecreamCheck.Checked == false)
            {
                icecreamTexbox.Enabled = false;
                icecreamTexbox.Text = "0";
            }
        }

        private void burgerCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (burgerCheck.Checked == true)
            {
                burgerTextbox.Enabled = true;
            }
            if (burgerCheck.Checked == false)
            {
                burgerTextbox.Enabled = false;
                burgerTextbox.Text = "0";
            }
        }

        private void friesCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (friesCheck.Checked == true)
            {
                friesTextbox.Enabled = true;
            }
            if (friesCheck.Checked == false)
            {
                friesTextbox.Enabled = false;
                friesTextbox.Text = "0";
            }
        }

        public Sell_Foods()
        {
            InitializeComponent();
        }

        private void resetBtn_Click(object sender, EventArgs e)
        {
            friesCheck.Checked = false;
            burgerCheck.Checked = false;
            pizzaCheck.Checked = false;
            pastaCheck.Checked = false;
            noodlesCheck.Checked = false;
            swarmaCHeck.Checked = false;
            cokeCheck.Checked = false;
            dewCheck.Checked = false;
            chocoShakeCheck.Checked = false;
            mintShakeCheck.Checked = false;
            dougnautCheck.Checked = false;
            icecreamCheck.Checked = false;
            receiptTextbox.Clear();
            subTotallbl.Text="";
            vatlbl.Text = "";
            totallbl.Text = "";
        }

        private void subTotallbl_Click(object sender, EventArgs e)
        {

        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void printBtn_Click(object sender, EventArgs e)
        {
            Reception re = new Reception();
            re.Show();
            this.Hide();
                
            
        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
           // e.Graphics.DrawString(receiptTextbox.Text + " Subtotal: " + subTotallbl.Text + "; VAT: " + vatlbl.Text + "; Total: " + totallbl.Text, new Font("Century Gothic", 17, FontStyle.Regular), Brushes.Blue, new Point(130));
        }
        private void addBtn_Click(object sender, EventArgs e)
        {
            var dt1 = DateTime.Now;
            string dates = dt1.ToString("dddd, dd MMMM yyyy");
            CucumberSandwichtp = CucumberSandwichp * Convert.ToDouble(friesTextbox.Text);
            CheeseandWheatcrackertp = CheeseandWheatcrackerp * Convert.ToDouble(burgerTextbox.Text);
            DicedVeggiewithDippingtp = DicedVeggiewithDippingp * Convert.ToDouble(pizzaTextbox.Text);
            VeggieWraptp = VeggieWrapp * Convert.ToDouble(pastaTextbox.Text);
            PastaSaladtp = PastaSaladp * Convert.ToDouble(noodlesTextbox.Text);
            CucumberSaladtp = CucumberSaladp * Convert.ToDouble(swarmaTextbox.Text);
            StrawberryJuicetp = StrawberryJuicep * Convert.ToDouble(cokeTextbox.Text);
            AvocadoJuicetp = AvocadoJuicep * Convert.ToDouble(dewTextbox.Text);
            VanillaCoffeeShaketp = VanillaCoffeeShakep * Convert.ToDouble(chocoshakeTextbox.Text);
            MintavocadoShaketp = MintavocadoShakep * Convert.ToDouble(mintshakeTextbox.Text);
            BeetShaketp = BeetShakep * Convert.ToDouble(dougnautTextbox.Text);
            BottledWatertp = BottledWaterp * Convert.ToDouble(icecreamTexbox.Text);
            receiptTextbox.Clear();
            receiptTextbox.AppendText(Environment.NewLine);
            receiptTextbox.AppendText("\t\t\t\tSo Pure's Spa Food menu" + Environment.NewLine);
            receiptTextbox.AppendText("\t\t\t\t*****************" + Environment.NewLine);
            receiptTextbox.AppendText("\t\t\t" + dates + "\t" + Datelbl.Text + Environment.NewLine);
            receiptTextbox.AppendText(Environment.NewLine);
            receiptTextbox.AppendText(Environment.NewLine);
            int count = 0;
            Double subtotal = 0;
            if (friesCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + "Cucumber Sandwich:" + CucumberSandwichtp + " Br" + Environment.NewLine);
                subtotal = subtotal + CucumberSandwichtp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (burgerCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ". Cheese and Wheatcracker:" + CheeseandWheatcrackertp + " Br" + Environment.NewLine);
                subtotal = subtotal + CheeseandWheatcrackertp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (pizzaCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".DicedVeggie with Dipping:" + DicedVeggiewithDippingtp + " Br" + Environment.NewLine);
                subtotal = subtotal + DicedVeggiewithDippingtp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (pastaCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  Veggie wrap:" + VeggieWraptp + " Br" + Environment.NewLine);
                subtotal = subtotal + VeggieWraptp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (noodlesCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  Pasta Salad:" + PastaSaladtp + " Br" + Environment.NewLine);
                subtotal = subtotal + PastaSaladtp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (swarmaCHeck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  Cucumber Salad:" + CucumberSaladtp + " Br" + Environment.NewLine);
                subtotal = subtotal + CucumberSaladtp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (cokeCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  Strawberry Juice:" + StrawberryJuicetp + " Br" + Environment.NewLine);
                subtotal = subtotal + StrawberryJuicetp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (dewCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  Avocado Juice:" + AvocadoJuicetp + " Br" + Environment.NewLine);
                subtotal = subtotal + AvocadoJuicetp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (chocoShakeCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  Vanilla CoffeeShake:" + VanillaCoffeeShaketp + " Br" + Environment.NewLine);
                subtotal = subtotal + VanillaCoffeeShaketp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (mintShakeCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  Mint avocado Shake:" + MintavocadoShaketp + " Br" + Environment.NewLine);
                subtotal = subtotal + MintavocadoShaketp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (dougnautCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  Beet Shake:" + BeetShaketp + " Br" + Environment.NewLine);
                subtotal = subtotal + BeetShaketp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (icecreamCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  Bottled Water:" + BottledWatertp + " Br" + Environment.NewLine);
                subtotal = subtotal + BottledWatertp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            tax = subtotal * 0.10;
            total = subtotal + tax;
            vatlbl.Text = Convert.ToString(tax) + " tak";
            totallbl.Text = Convert.ToString(total) + " Birr";
            receiptTextbox.AppendText(Environment.NewLine);
            receiptTextbox.AppendText(Environment.NewLine);
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void vatlbl_Click(object sender, EventArgs e)
        {

        }

        private void Datelbl_Click(object sender, EventArgs e)
        {

        }

        private void totallbl_Click(object sender, EventArgs e)
        {

        }

        private void receiptTextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        //private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        //{

        //}

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label37_Click(object sender, EventArgs e)
        {

        }

        private void label36_Click(object sender, EventArgs e)
        {

        }

        private void label30_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox16_Click(object sender, EventArgs e)
        {
            Datelbl.Text = DateTime.Now.ToLongTimeString();
            timer1.Start();
            var dt1 = DateTime.Now;
            string dates = dt1.ToString("dddd, dd MMMM yyyy");
            label1.Text = dates;
        }
    }
}
