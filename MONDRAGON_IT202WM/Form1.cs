using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MONDRAGON_IT202WM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox13_TextChanged(object sender, EventArgs e)
        {

        }
        private void btnGrossIncome_Click(object sender, EventArgs e)
        {

            double basicRate = Convert.ToDouble(txtBasicRate.Text);
            double basicHours = Convert.ToDouble(txtBasicHours.Text);
            double basicIncome = basicRate * basicHours;
            txtBasicIncome.Text = basicIncome.ToString("F2");

            double honorRate = Convert.ToDouble(txtHonorRate.Text);
            double honorHours = Convert.ToDouble(txtHonorHours.Text);
            double honorIncome = honorRate * honorHours;
            txtHonorIncome.Text = honorIncome.ToString("F2");

            double otherRate = Convert.ToDouble(txtOtherRate.Text);
            double otherHours = Convert.ToDouble(txtOtherHours.Text);
            double otherIncome = otherRate * otherHours;
            txtOtherIncome.Text = otherIncome.ToString("F2");

            double grossIncome = basicIncome + honorIncome + otherIncome;
            txtGrossIncome.Text = grossIncome.ToString("F2");

            double sss = GetSSSContribution(grossIncome);
            txtSSS.Text = sss.ToString("F2");

            double philhealth = GetPhilHealthContribution(grossIncome);
            txtPhilHealth.Text = philhealth.ToString("F2");

            double pagibig = 200.00;
            txtPagibig.Text = pagibig.ToString("F2");

            double tax = GetWithholdingTax(grossIncome);
            txtTax.Text = tax.ToString("F2");
        }

        private double GetSSSContribution(double grossIncome)
        {
            if (grossIncome < 5250) return 250.00;
            else if (grossIncome < 5750) return 275.00;
            else if (grossIncome < 6250) return 300.00;
            else if (grossIncome < 6750) return 325.00;
            else if (grossIncome < 7250) return 350.00;
            else if (grossIncome < 7750) return 375.00;
            else if (grossIncome < 8250) return 400.00;
            else if (grossIncome < 8750) return 425.00;
            else if (grossIncome < 9250) return 450.00;
            else if (grossIncome < 9750) return 475.00;
            else if (grossIncome < 10250) return 500.00;
            else if (grossIncome < 10750) return 525.00;
            else if (grossIncome < 11250) return 550.00;
            else if (grossIncome < 11750) return 575.00;
            else if (grossIncome < 12250) return 600.00;
            else if (grossIncome < 12750) return 625.00;
            else if (grossIncome < 13250) return 650.00;
            else if (grossIncome < 13750) return 675.00;
            else if (grossIncome < 14250) return 700.00;
            else if (grossIncome < 14750) return 725.00;
            else if (grossIncome < 15250) return 750.00;
            else if (grossIncome < 15750) return 775.00;
            else if (grossIncome < 16250) return 800.00;
            else if (grossIncome < 16750) return 825.00;
            else if (grossIncome < 17250) return 850.00;
            else if (grossIncome < 17750) return 875.00;
            else if (grossIncome < 18250) return 900.00;
            else if (grossIncome < 18750) return 925.00;
            else if (grossIncome < 19250) return 950.00;
            else if (grossIncome < 19750) return 975.00;
            else if (grossIncome < 20250) return 1000.00;
            else return 1000.00;
        }

        private double GetPhilHealthContribution(double grossIncome)
        {
            double totalPremium;

            if (grossIncome <= 10000)
            {
                // Flat rate: total is P1000, employee pays half = P500
                totalPremium = 1000.00;
            }
            else if (grossIncome >= 100000)
            {
                // Cap: total is P10,000, employee pays half = P5,000
                totalPremium = 10000.00;
            }
            else
            {
                // 5% of gross income, employee pays half
                totalPremium = grossIncome * 0.05;
            }

            // Employee pays only HALF of the total premium
            return totalPremium / 2;
        }

        private double GetWithholdingTax(double monthlyIncome)
        {
            // Convert monthly to annual for tax computation
            double annualIncome = monthlyIncome * 12;
            double annualTax;

            if (annualIncome <= 250000)
            {
                // 0% - no tax
                annualTax = 0;
            }
            else if (annualIncome <= 400000)
            {
                // 15% of the excess over 250,000
                annualTax = (annualIncome - 250000) * 0.15;
            }
            else if (annualIncome <= 800000)
            {
                // P22,500 + 20% of the excess over 400,000
                annualTax = 22500 + (annualIncome - 400000) * 0.20;
            }
            else if (annualIncome <= 2000000)
            {
                // P102,500 + 25% of the excess over 800,000
                annualTax = 102500 + (annualIncome - 800000) * 0.25;
            }
            else if (annualIncome <= 8000000)
            {
                // P402,500 + 30% of the excess over 2,000,000
                annualTax = 402500 + (annualIncome - 2000000) * 0.30;
            }
            else
            {
                // P2,202,500 + 35% of the excess over 8,000,000
                annualTax = 2202500 + (annualIncome - 8000000) * 0.35;
            }

            // Return the MONTHLY tax amount
            return annualTax / 12;
        }

        private void btnNetIncome_Click(object sender, EventArgs e)
        {
            double grossIncome = Convert.ToDouble(txtGrossIncome.Text);

            // Regular Deductions
            double sss = Convert.ToDouble(txtSSS.Text);
            double philhealth = Convert.ToDouble(txtPhilHealth.Text);
            double pagibig = Convert.ToDouble(txtPagibig.Text);
            double tax = Convert.ToDouble(txtTax.Text);

            // Other Deductions 
            double sssLoan = txtSSSLoan.Text == "" ? 0 : Convert.ToDouble(txtSSSLoan.Text);
            double pagibigLoan = txtPagibigLoan.Text == "" ? 0 : Convert.ToDouble(txtPagibigLoan.Text);
            double savingsDeposit = txtSavingsDeposit.Text == "" ? 0 : Convert.ToDouble(txtSavingsDeposit.Text);
            double savingsLoan = txtSavingsLoan.Text == "" ? 0 : Convert.ToDouble(txtSavingsLoan.Text);
            double salaryLoan = txtSalaryLoan.Text == "" ? 0 : Convert.ToDouble(txtSalaryLoan.Text);
            double otherLoan = txtOtherLoan.Text == "" ? 0 : Convert.ToDouble(txtOtherLoan.Text);

            // Total all deductions together
            double totalDeductions = sss + philhealth + pagibig + tax +
            sssLoan + pagibigLoan + savingsDeposit +
            savingsLoan + salaryLoan + otherLoan;

            txtTotalDeductions.Text = totalDeductions.ToString("F2");

            // Net Income = Gross Income - Total Deductions
            double netIncome = grossIncome - totalDeductions;
            txtNetIncome.Text = netIncome.ToString("F2");
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is System.Windows.Forms.TextBox)
                {
                    c.Text = "";
                }
            }
        }

            private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtGrossIncome.Text == "" || txtNetIncome.Text == "")
            {
                MessageBox.Show("Please click GROSS INCOME and NET INCOME buttons first!",
                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string payslip = "";
            payslip += "=============================================\n";
            payslip += " MONDRAGON'S PAYROLL - PAYSLIP \n";
            payslip += "=============================================\n";
            payslip += "Company: Lyceum of the Philippines University Cavite\n";
            payslip += "Department: College of Engineering, Computer Studies and Architecture\n";
            payslip += "---------------------------------------------\n";
            payslip += "EMPLOYEE BASIC INFO\n";
            payslip += "---------------------------------------------\n";
            payslip += "Employee Number: ___________________\n";
            payslip += "Department: ___________________\n";
            payslip += "Firstname: ___________________\n";
            payslip += "Middle Name: ___________________\n";
            payslip += "Surname: ___________________\n";
            payslip += "Civil Status: ___________________\n";
            payslip += "Qualified Dept Status: ___________________\n";
            payslip += "Paydate: ___________________\n";
            payslip += "Employee Status: ___________________\n";
            payslip += "Designation: ___________________\n";
            payslip += "---------------------------------------------\n";
            payslip += "EARNINGS\n";
            payslip += "---------------------------------------------\n";
            payslip += "Basic Pay: " + txtBasicIncome.Text + "\n";
            payslip += "Honorarium: " + txtHonorIncome.Text + "\n";
            payslip += "Other Income: " + txtOtherIncome.Text + "\n";
            payslip += "Honorarium Adjustment: 0.00\n";
            payslip += "Substitution (LAB): 0.00\n";
            payslip += "Tardy: 0.00\n";
            payslip += "---------------------------------------------\n";
            payslip += "GROSS EARNINGS: " + txtGrossIncome.Text + "\n";
            payslip += "---------------------------------------------\n";
            payslip += "DEDUCTIONS\n";
            payslip += "---------------------------------------------\n";
            payslip += "Withholding Tax: " + txtTax.Text + "\n";
            payslip += "SSS Contribution: " + txtSSS.Text + "\n";
            payslip += "HDMF Contribution: " + txtPagibig.Text + "\n";
            payslip += "PhilHealth: " + txtPhilHealth.Text + "\n";
            payslip += "SSS WISP: 750.00\n";
            payslip += "---------------------------------------------\n";
            payslip += "OTHER DEDUCTIONS\n";
            payslip += "---------------------------------------------\n";
            payslip += "SSS Loan: " + txtSSSLoan.Text + "\n";
            payslip += "Pagibig Loan: " + txtPagibigLoan.Text + "\n";
            payslip += "Faculty Saving Deposit: " + txtSavingsDeposit.Text + "\n";
            payslip += "Faculty Saving Loan: " + txtSavingsLoan.Text + "\n";
            payslip += "Salary Loan: " + txtSalaryLoan.Text + "\n";
            payslip += "Other Loans: " + txtOtherLoan.Text + "\n";
            payslip += "---------------------------------------------\n";
            payslip += "TOTAL DEDUCTIONS: " + txtTotalDeductions.Text + "\n";
            payslip += "=============================================\n";
            payslip += "NET PAY: " + txtNetIncome.Text + "\n";
            payslip += "=============================================\n";

            MessageBox.Show(payslip, "Payslip Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        }
}
    