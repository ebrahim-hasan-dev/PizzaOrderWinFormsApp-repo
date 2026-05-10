using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;



namespace PizzaOrderProject
{
    public partial class PizzaOrder : Form
    {
        public PizzaOrder()
        {
            InitializeComponent();
            Reset();
        }

        List<ushort> lstTotalPricesOfPizza = new List<ushort>();

        void ResetAllCheckBoxes()
        {
            cbExtraChees.Checked = false;
            cbMushrooms.Checked = false;
            cbOlives.Checked = false;
            cbOnion.Checked = false;
            cbTomatoes.Checked = false;
            cbGreenPeppers.Checked = false;
        }

        bool IsAllCheckBoxesFalse()
        {
            return !cbExtraChees.Checked && !cbMushrooms.Checked && !cbOlives.Checked && !cbTomatoes.Checked && !cbGreenPeppers.Checked && !cbOnion.Checked;
        }

        void CostOfToppings()
        {
            if (cbOnion.Checked)
                AddCostToLabelPrice();
            if (cbOlives.Checked)
                AddCostToLabelPrice();
            if (cbTomatoes.Checked)
                AddCostToLabelPrice();
            if (cbGreenPeppers.Checked)
                AddCostToLabelPrice();
            if (cbExtraChees.Checked)
                AddCostToLabelPrice();
            if (cbMushrooms.Checked)
                AddCostToLabelPrice();
        }

        void CostOfThickCrust()
        {
            if (rbThickCrust.Checked)
            {
                lPrice.Text = (byte.Parse(lPrice.Text) + 10).ToString();
            }
        }

        void HandelAllRadioButton_CheckedChangedHelPer(RadioButton radioButton)
        {
            if (radioButton.Text == "Small")
                lPrice.Text = "30";
            else if (radioButton.Text == "Meduim")
                lPrice.Text = "40";
            else
                lPrice.Text = "50";
        }

        private void HandelAllRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;

            if (radioButton.Checked)
            {
                lResultOfSize.Text = radioButton.Text;

                HandelAllRadioButton_CheckedChangedHelPer(radioButton);

                CostOfToppings();
                CostOfThickCrust();
            }
        }

        void HandelAppendToLabelResultOfToppings(string Topping)
        {
            if (lResultOfToppings.Text == "No Toppings")
            {
                lResultOfToppings.Text = Topping;
            }
            else
            {
                lResultOfToppings.Text += ", " + Topping;
            }
        }

        void HandelDeleteFromLabelResultOfToppings(string Topping)
        {
            lResultOfToppings.Text = lResultOfToppings.Text.Replace(", " + Topping, "");

            lResultOfToppings.Text = lResultOfToppings.Text.Replace(Topping + ',', "");

            lResultOfToppings.Text = lResultOfToppings.Text.Replace(Topping, "");

            if (IsAllCheckBoxesFalse())
                lResultOfToppings.Text = "No Toppings";
        }

        void AddCostToLabelPrice()
        {
            byte.TryParse(lPrice.Text, out byte result);

            if (result != 0)
            {
                result += 5;

                lPrice.Text = result.ToString();
            }
        }

        void SubtractCostfromLabelPrice()
        {
            byte.TryParse(lPrice.Text, out byte result);

            if (result != 0)
            {
                result -= 5;

                lPrice.Text = result.ToString();
            }
        }

        private void HandelAllCheckBoxes_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox checkBox = (CheckBox)sender;

            if (checkBox.Checked)
            {
                HandelAppendToLabelResultOfToppings(checkBox.Text);
                AddCostToLabelPrice();
            }
            else
            {
                HandelDeleteFromLabelResultOfToppings(checkBox.Text);
                SubtractCostfromLabelPrice();
            }
        }

        private void rbThickCrust_CheckedChanged(object sender, EventArgs e)
        {
            if (rbThickCrust.Checked)
            {
                lResultofCrustType.Text = rbThickCrust.Text;
                lPrice.Text = (byte.Parse(lPrice.Text) + 10).ToString();
            }
            else
            {
                lPrice.Text = (byte.Parse(lPrice.Text) - 10).ToString();
                lResultofCrustType.Text = rbThinCrust.Text;
            }
        }

        private void HandelRadioButtonEatINOrTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;

            if (radioButton.Checked)
                lResultOfWhereToEat.Text = radioButton.Text;
        }

        void Reset()
        {
            ResetAllCheckBoxes();
            rbSmall.Checked = true;
            rbTakeOut.Checked = true;
            rbThinCrust.Checked = true;
            gbWhereToEat.Enabled = true;
            gbCrustType.Enabled = true;
            gpSize.Enabled = true;
            gpToppings.Enabled = true;
            bOrderPizza.Enabled = true;

            lstTotalPricesOfPizza.Clear();

            lResultOfTotalPrice.Text = "0";

            lNumberOfPizza.Text = "0";
        }

        private void bResetForm_Click(object sender, EventArgs e)
        {
            Reset();
        }

        ushort GetTotalPrice()
        {
            ushort TotalPrice = 0;

            for (short i = 0; i < lstTotalPricesOfPizza.Count; i++)
            {
                TotalPrice += lstTotalPricesOfPizza[i];
            }

            return TotalPrice;
        }

        private void bOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                gbWhereToEat.Enabled = false;
                gbCrustType.Enabled = false;
                gpSize.Enabled = false;
                gpToppings.Enabled = false;
                bOrderPizza.Enabled = false;

                lResultOfTotalPrice.Text = GetTotalPrice().ToString();

                MessageBox.Show($"Order Placed Successfully\n\n" +
                     $"Total Price = {lResultOfTotalPrice.Text}\nNumber Of Pizza = {lstTotalPricesOfPizza.Count}"
                     , "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void bAdd_Click(object sender, EventArgs e)
        {
            lstTotalPricesOfPizza.Add(ushort.Parse(lPrice.Text));
            lNumberOfPizza.Text = lstTotalPricesOfPizza.Count.ToString();
            lResultOfTotalPrice.Text = GetTotalPrice().ToString();
        }

        private void bAddSamePizza_Click(object sender, EventArgs e)
        {
            AddSamePizzaWithCertainNumber pizza = new AddSamePizzaWithCertainNumber(lResultOfTotalPrice, short.Parse(lPrice.Text));
            pizza.Show();
        }
    }
}
