using SDT621_PM04.Class;

namespace SDT621_PM04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcNetPay_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtContractorName.Text))
            {
                MessageBox.Show("Contractor Name is required.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!double.TryParse(txtHoursWorked.Text, out double hoursWorked) || hoursWorked < 0)
            {
                MessageBox.Show("Please enter a valid non-negative number for Hours Worked.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtNumDependents.Text, out int numDependents) || numDependents < 0)
            {
                MessageBox.Show("Please enter a valid non-negative integer for Number of Dependents.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            GrossPay grossPay = new GrossPay();
            int hourlyRate = 950;
            double grossPayValue = grossPay.CalculateGrossPay(hoursWorked, hourlyRate);
            txtGrossPay.Text = grossPayValue.ToString("C2");

            PAYE pAYE = new PAYE();
            double pAYEValue = pAYE.CalculatePAYE(grossPayValue);
            txtPAYEdeductions.Text = pAYEValue.ToString("C2");

            UIF uIF = new UIF();
            double uIFValue = uIF.CalculateUIF(grossPayValue);
            txtUIFdeductions.Text = uIFValue.ToString("C2");

            MemberShipFee membershipFee = new MemberShipFee();
            double membershipFeeValue = membershipFee.CalculateMemberShipFee(grossPayValue);
            txtMemberFee.Text = membershipFeeValue.ToString("C2");

            TotalDeductions totalDeductions = new TotalDeductions();
            double totalDeductionsValue = TotalDeductions.CalculateTotalDeductions(pAYEValue, uIFValue, membershipFeeValue);
            txtTotalDeductions.Text = totalDeductionsValue.ToString("C2");

            NetPay netPay = new NetPay();
            double netPayValue = netPay.CalculateNetPay(grossPayValue, pAYEValue, uIFValue, membershipFeeValue);
            txtNetPay.Text = netPayValue.ToString("C2");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtContractorName.Clear();
            txtHoursWorked.Clear();
            txtGrossPay.Clear();
            txtPAYEdeductions.Clear();
            txtUIFdeductions.Clear();
            txtMemberFee.Clear();
            txtTotalDeductions.Clear();
            txtNetPay.Clear();
            txtNumDependents.Clear();
            txtContractorName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
