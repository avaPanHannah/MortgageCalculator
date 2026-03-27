namespace MortgageCalculator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            lblHousePrice = new Label();
            txtHousePrice = new TextBox();
            rbDownPaymentPercent = new RadioButton();
            rbDownPaymentAmount = new RadioButton();
            txtDownPayment = new TextBox();
            lblInterestRate = new Label();
            txtInterestRate = new TextBox();
            lblLoanTerm = new Label();
            cmbLoanTerm = new ComboBox();
            lblGracePeriod = new Label();
            txtGracePeriod = new TextBox();
            btnCalculate = new Button();
            grpResults = new GroupBox();
            lblTotalLoanAmount = new Label();
            lblMonthlyPayment = new Label();
            lblFirstPeriodInterest = new Label();
            lblFirstPeriodPrincipal = new Label();
            lblTotalInterestPaid = new Label();
            lblTotalPaymentAmount = new Label();
            grpResults.SuspendLayout();
            SuspendLayout();
            // 
            // lblHousePrice
            // 
            lblHousePrice.AutoSize = true;
            lblHousePrice.Location = new Point(29, 34);
            lblHousePrice.Name = "lblHousePrice";
            lblHousePrice.Size = new Size(102, 19);
            lblHousePrice.TabIndex = 0;
            lblHousePrice.Text = "房屋總價 (元):";
            // 
            // txtHousePrice
            // 
            txtHousePrice.Location = new Point(178, 30);
            txtHousePrice.Name = "txtHousePrice";
            txtHousePrice.Size = new Size(148, 27);
            txtHousePrice.TabIndex = 1;
            // 
            // rbDownPaymentPercent
            // 
            rbDownPaymentPercent.AutoSize = true;
            rbDownPaymentPercent.Checked = true;
            rbDownPaymentPercent.Location = new Point(29, 78);
            rbDownPaymentPercent.Name = "rbDownPaymentPercent";
            rbDownPaymentPercent.Size = new Size(130, 23);
            rbDownPaymentPercent.TabIndex = 2;
            rbDownPaymentPercent.TabStop = true;
            rbDownPaymentPercent.Text = "自備款比例 (%)";
            rbDownPaymentPercent.CheckedChanged += rbDownPaymentPercent_CheckedChanged;
            // 
            // rbDownPaymentAmount
            // 
            rbDownPaymentAmount.AutoSize = true;
            rbDownPaymentAmount.Location = new Point(29, 112);
            rbDownPaymentAmount.Name = "rbDownPaymentAmount";
            rbDownPaymentAmount.Size = new Size(131, 23);
            rbDownPaymentAmount.TabIndex = 3;
            rbDownPaymentAmount.Text = "自備款金額 (元)";
            rbDownPaymentAmount.CheckedChanged += rbDownPaymentAmount_CheckedChanged;
            // 
            // txtDownPayment
            // 
            txtDownPayment.Location = new Point(178, 89);
            txtDownPayment.Name = "txtDownPayment";
            txtDownPayment.Size = new Size(148, 27);
            txtDownPayment.TabIndex = 4;
            txtDownPayment.Text = "20";
            // 
            // lblInterestRate
            // 
            lblInterestRate.AutoSize = true;
            lblInterestRate.Location = new Point(29, 156);
            lblInterestRate.Name = "lblInterestRate";
            lblInterestRate.Size = new Size(150, 19);
            lblInterestRate.TabIndex = 5;
            lblInterestRate.Text = "貸款利率 (年利率 %):";
            // 
            // txtInterestRate
            // 
            txtInterestRate.Location = new Point(178, 153);
            txtInterestRate.Name = "txtInterestRate";
            txtInterestRate.Size = new Size(148, 27);
            txtInterestRate.TabIndex = 6;
            txtInterestRate.Text = "2.15";
            // 
            // lblLoanTerm
            // 
            lblLoanTerm.AutoSize = true;
            lblLoanTerm.Location = new Point(29, 201);
            lblLoanTerm.Name = "lblLoanTerm";
            lblLoanTerm.Size = new Size(102, 19);
            lblLoanTerm.TabIndex = 7;
            lblLoanTerm.Text = "貸款年限 (年):";
            // 
            // cmbLoanTerm
            // 
            cmbLoanTerm.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLoanTerm.FormattingEnabled = true;
            cmbLoanTerm.Items.AddRange(new object[] { "10", "15", "20", "30", "40" });
            cmbLoanTerm.Location = new Point(178, 198);
            cmbLoanTerm.Name = "cmbLoanTerm";
            cmbLoanTerm.Size = new Size(148, 27);
            cmbLoanTerm.TabIndex = 8;
            // 
            // lblGracePeriod
            // 
            lblGracePeriod.AutoSize = true;
            lblGracePeriod.Location = new Point(29, 246);
            lblGracePeriod.Name = "lblGracePeriod";
            lblGracePeriod.Size = new Size(125, 19);
            lblGracePeriod.TabIndex = 9;
            lblGracePeriod.Text = "寬限期 (年, 選填):";
            // 
            // txtGracePeriod
            // 
            txtGracePeriod.Location = new Point(178, 243);
            txtGracePeriod.Name = "txtGracePeriod";
            txtGracePeriod.Size = new Size(148, 27);
            txtGracePeriod.TabIndex = 10;
            txtGracePeriod.Text = "0";
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = SystemColors.GradientActiveCaption;
            btnCalculate.Location = new Point(29, 291);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(295, 50);
            btnCalculate.TabIndex = 11;
            btnCalculate.Text = "開始試算";
            btnCalculate.UseVisualStyleBackColor = false;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // grpResults
            // 
            grpResults.Controls.Add(lblTotalLoanAmount);
            grpResults.Controls.Add(lblMonthlyPayment);
            grpResults.Controls.Add(lblFirstPeriodInterest);
            grpResults.Controls.Add(lblFirstPeriodPrincipal);
            grpResults.Controls.Add(lblTotalInterestPaid);
            grpResults.Controls.Add(lblTotalPaymentAmount);
            grpResults.Location = new Point(29, 358);
            grpResults.Name = "grpResults";
            grpResults.Size = new Size(354, 224);
            grpResults.TabIndex = 12;
            grpResults.TabStop = false;
            grpResults.Text = "試算結果";
            // 
            // lblTotalLoanAmount
            // 
            lblTotalLoanAmount.AutoSize = true;
            lblTotalLoanAmount.Location = new Point(20, 34);
            lblTotalLoanAmount.Name = "lblTotalLoanAmount";
            lblTotalLoanAmount.Size = new Size(88, 19);
            lblTotalLoanAmount.TabIndex = 0;
            lblTotalLoanAmount.Text = "貸款總金額:";
            // 
            // lblMonthlyPayment
            // 
            lblMonthlyPayment.AutoSize = true;
            lblMonthlyPayment.Location = new Point(20, 61);
            lblMonthlyPayment.Name = "lblMonthlyPayment";
            lblMonthlyPayment.Size = new Size(103, 19);
            lblMonthlyPayment.TabIndex = 1;
            lblMonthlyPayment.Text = "每月應繳金額:";
            // 
            // lblFirstPeriodInterest
            // 
            lblFirstPeriodInterest.AutoSize = true;
            lblFirstPeriodInterest.Location = new Point(20, 89);
            lblFirstPeriodInterest.Name = "lblFirstPeriodInterest";
            lblFirstPeriodInterest.Size = new Size(73, 19);
            lblFirstPeriodInterest.TabIndex = 2;
            lblFirstPeriodInterest.Text = "首期利息:";
            // 
            // lblFirstPeriodPrincipal
            // 
            lblFirstPeriodPrincipal.AutoSize = true;
            lblFirstPeriodPrincipal.Location = new Point(20, 117);
            lblFirstPeriodPrincipal.Name = "lblFirstPeriodPrincipal";
            lblFirstPeriodPrincipal.Size = new Size(73, 19);
            lblFirstPeriodPrincipal.TabIndex = 3;
            lblFirstPeriodPrincipal.Text = "首期本金:";
            // 
            // lblTotalInterestPaid
            // 
            lblTotalInterestPaid.AutoSize = true;
            lblTotalInterestPaid.Location = new Point(20, 145);
            lblTotalInterestPaid.Name = "lblTotalInterestPaid";
            lblTotalInterestPaid.Size = new Size(88, 19);
            lblTotalInterestPaid.TabIndex = 4;
            lblTotalInterestPaid.Text = "總利息支出:";
            // 
            // lblTotalPaymentAmount
            // 
            lblTotalPaymentAmount.AutoSize = true;
            lblTotalPaymentAmount.Location = new Point(20, 173);
            lblTotalPaymentAmount.Name = "lblTotalPaymentAmount";
            lblTotalPaymentAmount.Size = new Size(88, 19);
            lblTotalPaymentAmount.TabIndex = 5;
            lblTotalPaymentAmount.Text = "總還款金額:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            BackColor = Color.OldLace;
            ClientSize = new Size(423, 615);
            Controls.Add(grpResults);
            Controls.Add(btnCalculate);
            Controls.Add(txtGracePeriod);
            Controls.Add(lblGracePeriod);
            Controls.Add(cmbLoanTerm);
            Controls.Add(lblLoanTerm);
            Controls.Add(txtInterestRate);
            Controls.Add(lblInterestRate);
            Controls.Add(txtDownPayment);
            Controls.Add(rbDownPaymentAmount);
            Controls.Add(rbDownPaymentPercent);
            Controls.Add(txtHousePrice);
            Controls.Add(lblHousePrice);
            Font = new Font("微軟正黑體", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 136);
            ForeColor = Color.Black;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "個人房貸試算器";
            grpResults.ResumeLayout(false);
            grpResults.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblHousePrice;
        private System.Windows.Forms.TextBox txtHousePrice;
        private System.Windows.Forms.RadioButton rbDownPaymentPercent;
        private System.Windows.Forms.RadioButton rbDownPaymentAmount;
        private System.Windows.Forms.TextBox txtDownPayment;
        private System.Windows.Forms.Label lblInterestRate;
        private System.Windows.Forms.TextBox txtInterestRate;
        private System.Windows.Forms.Label lblLoanTerm;
        private System.Windows.Forms.ComboBox cmbLoanTerm;
        private System.Windows.Forms.Label lblGracePeriod;
        private System.Windows.Forms.TextBox txtGracePeriod;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.GroupBox grpResults;
        private System.Windows.Forms.Label lblTotalLoanAmount;
        private System.Windows.Forms.Label lblMonthlyPayment;
        private System.Windows.Forms.Label lblFirstPeriodInterest;
        private System.Windows.Forms.Label lblFirstPeriodPrincipal;
        private System.Windows.Forms.Label lblTotalInterestPaid;
        private System.Windows.Forms.Label lblTotalPaymentAmount;
    }
}
