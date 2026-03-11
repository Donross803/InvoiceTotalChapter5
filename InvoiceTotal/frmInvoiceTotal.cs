namespace InvoiceTotal
{
    public partial class frmInvoiceTotal : Form
    {
        public frmInvoiceTotal()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal subtotal = Convert.ToDecimal(txtSubtotal.Text);
            string customerType = txtCustomerType.Text;
            char custType = string.IsNullOrEmpty(customerType) ? ' ' : char.ToUpper(customerType[0]);
            decimal discountPercent = 0m;

            // Original if-else logic (modified for customer types)
            /*
            if (custType == 'R')
            {
                if (subtotal >= 500m)
                    discountPercent = 0.30m;
                else if (subtotal >= 250m)
                    discountPercent = 0.25m;
                else if (subtotal >= 100m)
                    discountPercent = 0.10m;
                else
                    discountPercent = 0.00m;
            }
            else if (custType == 'C')
            {
                discountPercent = 0.20m;
            }
            else if (custType == 'T')
            {
                if (subtotal >= 500m)
                    discountPercent = 0.50m;
                else
                    discountPercent = 0.40m;
            }
            else
            {
                discountPercent = 0.10m;
            }
            */

            // Switch statement version (equivalent behavior)
            /*
            switch (custType)
            {
                case 'R':
                    if (subtotal >= 500m)
                        discountPercent = 0.30m;
                    else if (subtotal >= 250m)
                        discountPercent = 0.25m;
                    else if (subtotal >= 100m)
                        discountPercent = 0.10m;
                    else
                        discountPercent = 0.00m;
                    break;
                case 'C':
                    discountPercent = 0.20m;
                    break;
                case 'T':
                    if (subtotal >= 500m)
                        discountPercent = 0.50m;
                    else
                        discountPercent = 0.40m;
                    break;
                default:
                    discountPercent = 0.10m;
                    break;
            }
            */

            // Final: use a switch expression to set the base discount (per instructions)
            discountPercent = custType switch
            {
                'R' => 0.30m,
                'C' => 0.20m,
                'T' => 0.50m,
                _ => 0.10m
            };

            decimal discountAmt = subtotal * discountPercent;
            decimal invoiceTotal = subtotal - discountAmt;

            txtDiscountPct.Text = discountPercent.ToString("p1");
            txtDiscountAmt.Text = discountAmt.ToString("c");
            txtTotal.Text = invoiceTotal.ToString("c");

            txtSubtotal.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}