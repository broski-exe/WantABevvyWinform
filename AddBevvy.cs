using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WantABevvyWinform
{
    public partial class AddBevvy : Form
    {
        public AddBevvy()
        {
            InitializeComponent();
        }

        private void AddBevvy_Load(object sender, EventArgs e)
        {

            comboRoast.DataSource = Enum.GetValues(typeof(Roasttype));
            comboBean.DataSource = Enum.GetValues(typeof(BeanType));
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            if (txtBrand.Text != string.Empty && txtName.Text != string.Empty && txtWeight.Text != string.Empty && txtAmount.Text != string.Empty && txtPrice.Text != string.Empty)
            {
                var newBeverage = new Coffee();
                newBeverage.Roasttype = (Roasttype)(comboRoast.SelectedIndex+1);
                newBeverage.BeanType = (BeanType)(comboBean.SelectedIndex+1);
                newBeverage.Brand = txtBrand.Text;
                newBeverage.Name = txtName.Text;
                newBeverage.WeightInOZ = double.Parse(txtWeight.Text);
                newBeverage.Amount = double.Parse(txtAmount.Text);
                newBeverage.Price = double.Parse(txtPrice.Text);
                BevData.CoffeeBev.Add(newBeverage);
                MessageBox.Show("New Coffee added to records!");
            }

        }

       
    }
}
