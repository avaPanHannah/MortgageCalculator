using System;
using System.Drawing;
using System.Windows.Forms;

namespace MortgageCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void rbDownPaymentPercent_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDownPaymentPercent.Checked)
            {
                txtDownPayment.Text = "20";
            }
        }

        private void rbDownPaymentAmount_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDownPaymentAmount.Checked)
            {
                txtDownPayment.Text = "0";
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate House Price
                if (!decimal.TryParse(txtHousePrice.Text, out decimal housePrice) || housePrice <= 0)
                {
                    MessageBox.Show("請輸入有效的「房屋總價」(必須大於 0)。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate Down Payment
                if (!decimal.TryParse(txtDownPayment.Text, out decimal downPaymentInput) || downPaymentInput < 0)
                {
                    MessageBox.Show("請輸入有效的「自備款」(不可小於 0)。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal loanAmount = housePrice;
                if (rbDownPaymentPercent.Checked)
                {
                    if (downPaymentInput >= 100)
                    {
                        MessageBox.Show("自備款比例不可大於等於 100%。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    loanAmount = housePrice * (1 - (downPaymentInput / 100m));
                }
                else
                {
                    if (downPaymentInput >= housePrice)
                    {
                        MessageBox.Show("自備款金額不可大於等於房屋總價。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    loanAmount = housePrice - downPaymentInput;
                }

                // Validate Interest Rate
                if (!decimal.TryParse(txtInterestRate.Text, out decimal annualInterestRate) || annualInterestRate < 0)
                {
                    MessageBox.Show("請輸入有效的「貸款利率」(不可小於 0)。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int loanTermYears = int.Parse(cmbLoanTerm.SelectedItem.ToString());
                int totalMonths = loanTermYears * 12;

                // Validate Grace Period
                int gracePeriodYears = 0;
                if (!string.IsNullOrWhiteSpace(txtGracePeriod.Text))
                {
                    if (!int.TryParse(txtGracePeriod.Text, out gracePeriodYears) || gracePeriodYears < 0)
                    {
                        MessageBox.Show("寬限期請輸入有效的「整數年」(不可小於 0)。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                if (gracePeriodYears >= loanTermYears)
                {
                    MessageBox.Show("寬限期不可大於或等於貸款總年限。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal monthlyInterestRate = (annualInterestRate / 100m) / 12m;
                int gracePeriodMonths = gracePeriodYears * 12;
                int amortizedMonths = totalMonths - gracePeriodMonths;

                decimal monthlyPaymentAfterGrace = 0;
                decimal firstPeriodInterest = 0;
                decimal firstPeriodPrincipal = 0;
                decimal totalInterest = 0;

                // Formula calculations
                if (monthlyInterestRate == 0)
                {
                    // Zero interest edge case
                    monthlyPaymentAfterGrace = loanAmount / amortizedMonths;
                    firstPeriodInterest = 0;
                    firstPeriodPrincipal = gracePeriodMonths > 0 ? 0 : monthlyPaymentAfterGrace;
                    totalInterest = 0;
                }
                else
                {
                    // Normal interest calculation
                    firstPeriodInterest = loanAmount * monthlyInterestRate;

                    decimal R = monthlyInterestRate;
                    decimal mathPow = (decimal)Math.Pow((double)(1 + R), amortizedMonths);
                    monthlyPaymentAfterGrace = loanAmount * (R * mathPow) / (mathPow - 1);

                    if (gracePeriodMonths > 0)
                    {
                        firstPeriodPrincipal = 0;
                        totalInterest += firstPeriodInterest * gracePeriodMonths; 

                        decimal totalPaidAfterGrace = monthlyPaymentAfterGrace * amortizedMonths;
                        decimal interestAfterGrace = totalPaidAfterGrace - loanAmount;
                        totalInterest += interestAfterGrace;
                    }
                    else
                    {
                        firstPeriodPrincipal = monthlyPaymentAfterGrace - firstPeriodInterest;
                        totalInterest = (monthlyPaymentAfterGrace * amortizedMonths) - loanAmount;
                    }
                }

                decimal totalPaymentAmount = loanAmount + totalInterest;

                // UI Updates formatting
                lblTotalLoanAmount.Text = $"貸款總金額: {loanAmount:N2} 元";

                if (gracePeriodMonths > 0)
                {
                    lblMonthlyPayment.Text = $"每月應繳金額: 寬限期內 {firstPeriodInterest:N2} 元 / 其後 {monthlyPaymentAfterGrace:N2} 元";
                }
                else
                {
                    lblMonthlyPayment.Text = $"每月應繳金額: {monthlyPaymentAfterGrace:N2} 元";
                }

                lblFirstPeriodInterest.Text = $"首期利息: {firstPeriodInterest:N2} 元";
                lblFirstPeriodPrincipal.Text = $"首期本金: {firstPeriodPrincipal:N2} 元";
                lblTotalInterestPaid.Text = $"總利息支出: {totalInterest:N2} 元";
                lblTotalPaymentAmount.Text = $"總還款金額: {totalPaymentAmount:N2} 元";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"發生非預期錯誤: {ex.Message}", "應用程式錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
