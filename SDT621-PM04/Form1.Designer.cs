namespace SDT621_PM04
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            txtContractorName = new TextBox();
            txtHoursWorked = new TextBox();
            txtNumDependents = new TextBox();
            txtGrossPay = new TextBox();
            txtPAYEdeductions = new TextBox();
            txtUIFdeductions = new TextBox();
            txtMemberFee = new TextBox();
            txtTotalDeductions = new TextBox();
            txtNetPay = new TextBox();
            btnCalcNetPay = new Button();
            btnReset = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(121, 9);
            label1.Name = "label1";
            label1.Size = new Size(294, 32);
            label1.TabIndex = 0;
            label1.Text = "Mzansi Tech Contractors";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(121, 82);
            label2.Name = "label2";
            label2.Size = new Size(102, 15);
            label2.TabIndex = 1;
            label2.Text = "Contractor Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(121, 129);
            label3.Name = "label3";
            label3.Size = new Size(86, 15);
            label3.TabIndex = 2;
            label3.Text = "Hours Worked:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.White;
            label4.Location = new Point(121, 177);
            label4.Name = "label4";
            label4.Size = new Size(134, 15);
            label4.TabIndex = 3;
            label4.Text = "Number of Dependents:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.White;
            label5.Location = new Point(455, 82);
            label5.Name = "label5";
            label5.Size = new Size(61, 15);
            label5.TabIndex = 4;
            label5.Text = "Gross Pay:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.White;
            label6.Location = new Point(455, 129);
            label6.Name = "label6";
            label6.Size = new Size(94, 15);
            label6.TabIndex = 5;
            label6.Text = "PAYE Deduction:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.White;
            label7.Location = new Point(455, 177);
            label7.Name = "label7";
            label7.Size = new Size(91, 15);
            label7.TabIndex = 6;
            label7.Text = "UIF Dedcuction:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.White;
            label8.Location = new Point(455, 223);
            label8.Name = "label8";
            label8.Size = new Size(98, 15);
            label8.TabIndex = 7;
            label8.Text = "Membership Fee:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.White;
            label9.Location = new Point(455, 269);
            label9.Name = "label9";
            label9.Size = new Size(99, 15);
            label9.TabIndex = 8;
            label9.Text = "Total Deductions:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.ForeColor = Color.White;
            label10.Location = new Point(455, 310);
            label10.Name = "label10";
            label10.Size = new Size(51, 15);
            label10.TabIndex = 9;
            label10.Text = "Net Pay:";
            // 
            // txtContractorName
            // 
            txtContractorName.BorderStyle = BorderStyle.FixedSingle;
            txtContractorName.Location = new Point(258, 74);
            txtContractorName.Name = "txtContractorName";
            txtContractorName.Size = new Size(100, 23);
            txtContractorName.TabIndex = 10;
            // 
            // txtHoursWorked
            // 
            txtHoursWorked.BorderStyle = BorderStyle.FixedSingle;
            txtHoursWorked.Location = new Point(258, 121);
            txtHoursWorked.Name = "txtHoursWorked";
            txtHoursWorked.Size = new Size(100, 23);
            txtHoursWorked.TabIndex = 11;
            // 
            // txtNumDependents
            // 
            txtNumDependents.BorderStyle = BorderStyle.FixedSingle;
            txtNumDependents.Location = new Point(258, 169);
            txtNumDependents.Name = "txtNumDependents";
            txtNumDependents.Size = new Size(100, 23);
            txtNumDependents.TabIndex = 12;
            // 
            // txtGrossPay
            // 
            txtGrossPay.BorderStyle = BorderStyle.FixedSingle;
            txtGrossPay.Location = new Point(555, 74);
            txtGrossPay.Name = "txtGrossPay";
            txtGrossPay.Size = new Size(100, 23);
            txtGrossPay.TabIndex = 13;
            // 
            // txtPAYEdeductions
            // 
            txtPAYEdeductions.BorderStyle = BorderStyle.FixedSingle;
            txtPAYEdeductions.Location = new Point(555, 121);
            txtPAYEdeductions.Name = "txtPAYEdeductions";
            txtPAYEdeductions.Size = new Size(100, 23);
            txtPAYEdeductions.TabIndex = 14;
            // 
            // txtUIFdeductions
            // 
            txtUIFdeductions.BorderStyle = BorderStyle.FixedSingle;
            txtUIFdeductions.Location = new Point(555, 169);
            txtUIFdeductions.Name = "txtUIFdeductions";
            txtUIFdeductions.Size = new Size(100, 23);
            txtUIFdeductions.TabIndex = 15;
            // 
            // txtMemberFee
            // 
            txtMemberFee.BorderStyle = BorderStyle.FixedSingle;
            txtMemberFee.Location = new Point(555, 215);
            txtMemberFee.Name = "txtMemberFee";
            txtMemberFee.Size = new Size(100, 23);
            txtMemberFee.TabIndex = 16;
            // 
            // txtTotalDeductions
            // 
            txtTotalDeductions.BorderStyle = BorderStyle.FixedSingle;
            txtTotalDeductions.Location = new Point(555, 261);
            txtTotalDeductions.Name = "txtTotalDeductions";
            txtTotalDeductions.Size = new Size(100, 23);
            txtTotalDeductions.TabIndex = 17;
            // 
            // txtNetPay
            // 
            txtNetPay.BorderStyle = BorderStyle.FixedSingle;
            txtNetPay.Location = new Point(555, 302);
            txtNetPay.Name = "txtNetPay";
            txtNetPay.Size = new Size(100, 23);
            txtNetPay.TabIndex = 18;
            // 
            // btnCalcNetPay
            // 
            btnCalcNetPay.Location = new Point(121, 215);
            btnCalcNetPay.Name = "btnCalcNetPay";
            btnCalcNetPay.Size = new Size(237, 44);
            btnCalcNetPay.TabIndex = 19;
            btnCalcNetPay.Text = "Calculate Net Pay";
            btnCalcNetPay.UseVisualStyleBackColor = true;
            btnCalcNetPay.Click += btnCalcNetPay_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(121, 281);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(89, 31);
            btnReset.TabIndex = 20;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(269, 281);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(89, 33);
            btnExit.TabIndex = 21;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(btnReset);
            Controls.Add(btnCalcNetPay);
            Controls.Add(txtNetPay);
            Controls.Add(txtTotalDeductions);
            Controls.Add(txtMemberFee);
            Controls.Add(txtUIFdeductions);
            Controls.Add(txtPAYEdeductions);
            Controls.Add(txtGrossPay);
            Controls.Add(txtNumDependents);
            Controls.Add(txtHoursWorked);
            Controls.Add(txtContractorName);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox txtContractorName;
        private TextBox txtHoursWorked;
        private TextBox txtNumDependents;
        private TextBox txtGrossPay;
        private TextBox txtPAYEdeductions;
        private TextBox txtUIFdeductions;
        private TextBox txtMemberFee;
        private TextBox txtTotalDeductions;
        private TextBox txtNetPay;
        private Button btnCalcNetPay;
        private Button btnReset;
        private Button btnExit;
    }
}
