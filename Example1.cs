using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Timajo_IT202NS_LabExam2_Midterm
{
    public partial class Example1 : Form
    {
        int total_qty;
        double total_amount;

        public Example1()
        {
            InitializeComponent();
        }

        Variables variables = new Variables();
        Price_Item_Value price_discountamount_value = new Price_Item_Value();

        private void quantityTxtbox()
        {
            qtytxtbox.Text = "0";
            qtytxtbox.Focus();
        }

        private void foodradiobtn()
        {
            foodardbtn.Checked = false;
            foodbrdbtn.Checked = false;
        }

        private void GetPriceDiscountAmount()
        {
            pricetxtbox.Text = (price_discountamount_value.GetPriceItem());
            discounttxtbox.Text = (price_discountamount_value.GetDiscountAmount());
            variables.price = Convert.ToDouble(pricetxtbox.Text);
        }

        public void item_priceValue(string discount, string price)
        {
            discounttxtbox.Text = discount;
            pricetxtbox.Text = price;
        }

        private void foodardbtn_CheckedChanged(object sender, EventArgs e)
        {
            double price;

            foodbrdbtn.Checked = false;

            a_chickencheckbox.Checked = true;
            a_friescheckbox.Checked = true;
            a_cokecheckbox.Checked = true;
            a_sidecheckbox.Checked = true;
            a_specialcheckbox.Checked = true;

            b_halocheckbox.Checked = false;
            b_chickencheckbox.Checked = false;
            b_carbonaracheckbox.Checked = false;
            b_friescheckbox.Checked = false;
            b_hawaiiancheckbox.Checked = false;

            item_priceValue("200.00", "1,000.00");
            displaylistbox.Items.Add($"{foodardbtn.Text} \t{pricetxtbox.Text}");
            displaylistbox.Items.Add($"     Discount Amount: \t{discounttxtbox.Text}");
            quantityTxtbox();
        }

        private void foodbrdbtn_CheckedChanged(object sender, EventArgs e)
        {
            foodardbtn.Checked = false;

            a_chickencheckbox.Checked = false;
            a_friescheckbox.Checked = false;
            a_cokecheckbox.Checked = false;
            a_sidecheckbox.Checked = false;
            a_specialcheckbox.Checked = false;

            b_halocheckbox.Checked = true;
            b_chickencheckbox.Checked = true;
            b_carbonaracheckbox.Checked = true;
            b_friescheckbox.Checked = false;
            b_hawaiiancheckbox.Checked = false;

            item_priceValue("194.85", "1,299.00");
            displaylistbox.Items.Add($"{foodardbtn.Text} \t{pricetxtbox.Text}");
            displaylistbox.Items.Add($"     Discount Amount: \t{discounttxtbox.Text}");
            quantityTxtbox();
        }

        private void qtytxtbox_TextChanged(object sender, EventArgs e)
        {
            double price, discount_amount, discounted_amount;
            int qty;

            //price = Convert.ToDouble(pricetxtbox.Text);
            double.TryParse(pricetxtbox.Text, out price);
            //qty = Convert.ToInt32(qtytxtbox.Text);
            int.TryParse(qtytxtbox.Text, out qty);
            //discount_amount = Convert.ToDouble(discounttxtbox.Text);
            double.TryParse(discounttxtbox.Text, out discount_amount);
            discounted_amount = (price * qty) - discount_amount;

            total_qty += qty;
            totalqtytxtbox.Text = total_qty.ToString();
            total_amount += discounted_amount;
            totalbillstxtbox.Text = total_amount.ToString("n");
            discountedtxtbox.Text = discounted_amount.ToString("n");
        }

        private void CalculateBtn_Click(object sender, EventArgs e)
        {
            double cash_given, change, total_amountPaid;

            //total_amountPaid = Convert.ToDouble(totalbillstxtbox.Text);
            double.TryParse(totalbillstxtbox.Text, out total_amountPaid);

            //cash_given = Convert.ToDouble(cash_giventxtbox.Text);
            double.TryParse(cash_giventxtbox.Text, out cash_given);
            if (cash_giventxtbox.Text.Length == 0 || cash_given < total_amountPaid)
            {
                MessageBox.Show("Please verify amount provided.");
                cash_giventxtbox.Focus();
            }
            else
            {
                change = cash_given - total_amountPaid;
                changetxtbox.Text = change.ToString("n");

                displaylistbox.Items.Add("------------------------------------------");
                displaylistbox.Items.Add($"Total No. of Items: {totalqtytxtbox.Text}");
                displaylistbox.Items.Add($"Total Bills: {totalbillstxtbox.Text}");
                displaylistbox.Items.Add("------------------------------------------");
                displaylistbox.Items.Add($"Cash Given: {cash_giventxtbox.Text}");
                displaylistbox.Items.Add($"Change: {changetxtbox.Text}");
                displaylistbox.Items.Add("------------------------------------------");
                displaylistbox.Items.Add("");
            }
        }

        private void PrintBtn_Click(object sender, EventArgs e)
        {
            Example1_PrintFrm print = new Example1_PrintFrm();
            print.printdisplaylistbox.Items.AddRange(this.displaylistbox.Items);
            print.Show();
        }

        private void RemoveBtn_Click(object sender, EventArgs e)
        {
            try
            {
                displaylistbox.Items.RemoveAt(displaylistbox.SelectedIndex);
            }
            catch (Exception ArgumentOutOfRangeException)
            {
                MessageBox.Show("Please select an item to remove.");
            }
        }

        private void NewBtn_Click(object sender, EventArgs e)
        {
            foodradiobtn();
            
            pricetxtbox.Clear();
            qtytxtbox.Clear();

            foreach (CheckBox cb in this.Controls.OfType<CheckBox>())
            {
                if (cb is CheckBox)
                    cb.Checked = false;
            }

            displaylistbox.Items.Clear();
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "500.99");
            displaylistbox.Items.Add($"{checkBox1.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "550.00");
            displaylistbox.Items.Add($"{checkBox2.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            pricetxtbox.Text = "600.99";
            discounttxtbox.Text = "0.00";

            displaylistbox.Items.Add($"{checkBox3.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "700.50");
            displaylistbox.Items.Add($"{checkBox4.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "500.00");
            displaylistbox.Items.Add($"{checkBox5.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "750.00");
            displaylistbox.Items.Add($"{checkBox6.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "730.00");
            displaylistbox.Items.Add($"{checkBox7.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "850.00");
            displaylistbox.Items.Add($"{checkBox8.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox9_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "450.00");
            displaylistbox.Items.Add($"{checkBox9.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox10_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "650.40");
            displaylistbox.Items.Add($"{checkBox10.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox11_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "575.00");
            displaylistbox.Items.Add($"{checkBox11.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox12_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "825.00");
            displaylistbox.Items.Add($"{checkBox12.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox13_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "639.50");
            displaylistbox.Items.Add($"{checkBox13.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox14_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "715.60");
            displaylistbox.Items.Add($"{checkBox14.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox15_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "529.30");
            displaylistbox.Items.Add($"{checkBox15.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox16_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "760.00");
            displaylistbox.Items.Add($"{checkBox16.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox17_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "489.80");
            displaylistbox.Items.Add($"{checkBox17.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox18_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "910.00");
            displaylistbox.Items.Add($"{checkBox18.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox19_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "899.50");
            displaylistbox.Items.Add($"{checkBox19.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }

        private void checkBox20_CheckedChanged(object sender, EventArgs e)
        {
            item_priceValue("0.00", "670.00");
            displaylistbox.Items.Add($"{checkBox20.Text} \t{pricetxtbox.Text}");
            quantityTxtbox();
        }
    }
}
