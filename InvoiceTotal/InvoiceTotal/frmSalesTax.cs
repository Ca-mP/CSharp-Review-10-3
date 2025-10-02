using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InvoiceTotal
{
    public partial class frmSalesTax : Form
    {

        Decimal salesTax = 0.0m;
        public frmSalesTax()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            Tag = salesTax;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string inputText = txtTaxPercent.Text;
            if ((isPresent(inputText) == true) && (IsDecimal(inputText) == true) && (IsWithinRange(inputText, 0, 10)))
            {
                salesTax = Decimal.Parse(txtTaxPercent.Text);
                Tag = salesTax;
                DialogResult = DialogResult.OK;
            }
        }

        private bool isPresent(string value)
        {
            if (value != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool IsDecimal(string value)
        {
            if (Decimal.TryParse(value, out decimal result) == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool IsWithinRange(string value, decimal min, decimal max)
        {
            Decimal valueDecimal;
            if (Decimal.TryParse(value, out decimal result) == true)
            {
                valueDecimal = Decimal.Parse(value);
            }
            else
            {
                return false;
            }

            if ((valueDecimal > min) && (valueDecimal < max))
            {
                return true;
            }
            return false;

        }
    }
}
