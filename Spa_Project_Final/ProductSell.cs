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
    public partial class ProductSell : Form
    {
        public ProductSell()
        {
            InitializeComponent();
        }
        double LavenderOilp = 180.0, RosemaryOilp = 180.0, MintOilp = 200.0, BodySerump = 150.0, SheerMistp = 120.0, GlowyMistp = 150.0, FruityMistp = 140.0, MoistCreamp = 150.0, PoreExractorp = 180.0, Diffusorp = 200.0, Microneedlep = 110, SPF50p = 120, CoffeeScrubp = 80.0, GreenTeaScrubp = 70.0;
        double LavenderOiltp, RosemaryOiltp, MintOiltp, BodySerumtp, SheerMisttp, GlowyMisttp, FruityMisttp, MoistCreamtp, PoreExractortp, Diffusortp, Microneedletp, SPF50tp, CoffeeScrubtp, GreenTeaScrubtp, tax, subtotal;

        private void printBtn_Click(object sender, EventArgs e)
        {
            Reception re = new Reception();
            re.Show();
            this.Hide();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void puddingCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (puddingCheck.Checked == true)
            {
                puddingTextbox.Enabled = true;
            }
            if (puddingCheck.Checked == false)
            {
                puddingTextbox.Enabled = false;
                puddingTextbox.Text = "0";
            }
        }

        private void icecreamCheck_CheckedChanged_1(object sender, EventArgs e)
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

        private void dougnautCheck_CheckedChanged_1(object sender, EventArgs e)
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

        private void chocoShakeCheck_CheckedChanged_1(object sender, EventArgs e)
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

        private void dewCheck_CheckedChanged_1(object sender, EventArgs e)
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

        private void cokeCheck_CheckedChanged_1(object sender, EventArgs e)
        {
            if (cokeCheck.Checked == true)
            {
                cokeTextbox.Enabled = true;
            }
            if (cokeCheck.Checked == false)
            {
                cokeTextbox.Enabled = false;
                cokeTextbox.Text = "0";
            }
        }

        private void swarmaCHeck_CheckedChanged_1(object sender, EventArgs e)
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

        private void noodlesCheck_CheckedChanged_1(object sender, EventArgs e)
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

        private void pastaCheck_CheckedChanged_1(object sender, EventArgs e)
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

        private void pizzaCheck_CheckedChanged_1(object sender, EventArgs e)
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

        private void burgerCheck_CheckedChanged_1(object sender, EventArgs e)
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

        private void friesCheck_CheckedChanged_1(object sender, EventArgs e)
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

        private void friesTextbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void addBtn_Click(object sender, EventArgs e)
        {
            var dt1 = DateTime.Now;
            string dates = dt1.ToString("dddd, dd MMMM yyyy");
            LavenderOiltp = LavenderOilp * Convert.ToDouble(friesTextbox.Text);
            RosemaryOiltp = RosemaryOilp * Convert.ToDouble(burgerTextbox.Text);
            MintOiltp = MintOilp * Convert.ToDouble(pizzaTextbox.Text);
            BodySerumtp = BodySerump * Convert.ToDouble(pastaTextbox.Text);
            SheerMisttp = SheerMistp * Convert.ToDouble(noodlesTextbox.Text);
            GlowyMisttp = GlowyMistp * Convert.ToDouble(swarmaTextbox.Text);
            FruityMisttp = FruityMistp * Convert.ToDouble(meatballTextbox.Text);
            MoistCreamtp = MoistCreamp * Convert.ToDouble(cokeTextbox.Text);
            PoreExractortp = PoreExractorp * Convert.ToDouble(dewTextbox.Text);
            Diffusortp = Diffusorp * Convert.ToDouble(chocoshakeTextbox.Text);
            Microneedletp = Microneedlep * Convert.ToDouble(mintshakeTextbox.Text);
            SPF50tp = SPF50p * Convert.ToDouble(dougnautTextbox.Text);
            CoffeeScrubtp = CoffeeScrubp * Convert.ToDouble(icecreamTexbox.Text);
            GreenTeaScrubtp = GreenTeaScrubtp * Convert.ToDouble(puddingTextbox.Text);
            receiptTextbox.Clear();
            receiptTextbox.AppendText(Environment.NewLine);
            receiptTextbox.AppendText("\t\t\t\tSo pure spa & skincare" + Environment.NewLine);
            receiptTextbox.AppendText("\t\t\t\t*****************" + Environment.NewLine);
            receiptTextbox.AppendText("\t\t\t" + dates + "\t" + Datelbl.Text + Environment.NewLine);
            receiptTextbox.AppendText(Environment.NewLine);
            receiptTextbox.AppendText(Environment.NewLine);
            int count = 0;
            if (friesCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".Lavender Oil:" + LavenderOiltp + " Br" + Environment.NewLine);
                subtotal = subtotal + LavenderOiltp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (burgerCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  Rosemary Oil" + RosemaryOiltp + " Br" + Environment.NewLine);
                subtotal = subtotal + RosemaryOiltp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + "  RosemaryOil";
            }
            if (pizzaCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  Mint Oil :" + MintOiltp + " Br" + Environment.NewLine);
                subtotal = subtotal + MintOiltp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (pastaCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  Pasta:" + BodySerumtp + " Br" + Environment.NewLine);
                subtotal = subtotal + BodySerumtp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (noodlesCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ". SheerMist:" + SheerMisttp + " Br" + Environment.NewLine);
                subtotal = subtotal + SheerMisttp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (swarmaCHeck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  Glowy Mist:" + GlowyMisttp + " Br" + Environment.NewLine);
                subtotal = subtotal + GlowyMisttp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (meatballCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ". Fruity Mist:" + FruityMisttp + " Br" + Environment.NewLine);
                subtotal = subtotal + FruityMisttp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + "Birr";
            }
            if (cokeCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  moisturising cream" + MoistCreamtp + " Br" + Environment.NewLine);
                subtotal = subtotal + MoistCreamtp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (dewCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  Pore Extractor:" + PoreExractortp + " Br" + Environment.NewLine);
                subtotal = subtotal + PoreExractortp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (chocoShakeCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".   Diffusor:" + Diffusortp + " Br" + Environment.NewLine);
                subtotal = subtotal + Diffusortp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + "Birr";
            }
            if (mintShakeCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  Micro needle:" + Microneedlep + " Br" + Environment.NewLine);
                subtotal = subtotal + Microneedlep;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (dougnautCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".  SPF 50:" + SPF50tp + " Br" + Environment.NewLine);
                subtotal = subtotal + SPF50tp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (icecreamCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".   Coffee Scrub:" + CoffeeScrubtp + " Br" + Environment.NewLine);
                subtotal = subtotal + CoffeeScrubtp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }
            if (puddingCheck.Checked == true)
            {
                count++;
                receiptTextbox.AppendText("\t" + Convert.ToString(count) + ".   Green Tea Scrub:" + GreenTeaScrubtp + " Br" + Environment.NewLine);
                subtotal = subtotal + GreenTeaScrubtp;
                subTotallbl.Text = "" + Convert.ToString(subtotal) + " Birr";
            }

            tax = subtotal * 0.10;
            subtotal = subtotal + tax;
            vatlbl.Text = Convert.ToString(tax) + " Birr";
            totallbl.Text = Convert.ToString(subtotal) + " Birr";
            receiptTextbox.AppendText(Environment.NewLine);
            receiptTextbox.AppendText(Environment.NewLine);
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


        private void resetBtn_Click(object sender, EventArgs e)
        {
            friesCheck.Checked = false;
            burgerCheck.Checked = false;
            pizzaCheck.Checked = false;
            pastaCheck.Checked = false;
            noodlesCheck.Checked = false;
            swarmaCHeck.Checked = false;
            meatballCheck.Checked = false;
            cokeCheck.Checked = false;
            dewCheck.Checked = false;
            chocoShakeCheck.Checked = false;
            mintShakeCheck.Checked = false;
            dougnautCheck.Checked = false;
            icecreamCheck.Checked = false;
            puddingCheck.Checked = false;
            receiptTextbox.Clear();
            subTotallbl.Text = "";
            vatlbl.Text = "";
            totallbl.Text = "";
        
        }
    }
}
