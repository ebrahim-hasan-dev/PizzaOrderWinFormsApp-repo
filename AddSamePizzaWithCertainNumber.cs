using System;
using System.Windows.Forms;



namespace PizzaOrderProject
{
    public partial class AddSamePizzaWithCertainNumber : Form
    {
        Label _TotalPrice;
        short _Price;

        public AddSamePizzaWithCertainNumber(Label TotalPrice, short price)
        {
            InitializeComponent();

            _TotalPrice = TotalPrice;
            _Price = price;
        }

        private void bOk_Click(object sender, EventArgs e)
        {
            _TotalPrice.Text = (_Price * numericUpDown1.Value).ToString();

            MessageBox.Show($"Successfull\n\nTotal Price = {_TotalPrice.Text}\n" +
                $"Number Of Pizza = {numericUpDown1.Value}"
                , "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            this.Close();
        }
    }
}
