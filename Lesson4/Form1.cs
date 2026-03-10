using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lesson4
{
    public partial class Form1 : Form
    {
        private decimal lastGross = 0;
        private decimal lastDeductions = 0;
        private decimal lastNet = 0;

        public Form1()
        {
            InitializeComponent();
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
        }

        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void gBoxOthDeduc_Enter(object sender, EventArgs e) { }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtBoxSSS.Text = "0.00";
            txtBoxPhilhealth.Text = "0.00";
            txtBoxPagibig.Text = "0.00";
            txtBoxSSSLoan.Text = "0.00";
            txtBoxPAGIBIGLoan.Text = "0.00";
            txtBoxPagibigContr.Text = "0.00";
            txtBoxFamSavingsLoan.Text = "0.00";
            txtBoxSalaryLoan.Text = "0.00";

            txtBoxGrossIncome.Text = "0.00";
            txtBoxDeductions.Text = "0.00";
            txtBoxNetIncome.Text = "0.00";

            cboBoxOthers.Items.Add("Uniform Fee");
            cboBoxOthers.Items.Add("Miscellaneous Fee");
            cboBoxOthers.Items.Add("Insurance");
            cboBoxOthers.Items.Add("Late Fee");
            cboBoxOthers.Items.Add("Other");

            cboBoxOthers.SelectedIndex = 0;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        pictureBox1.Image = Image.FromFile(ofd.FileName);
                        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                        txtBoxPictureName.Text = Path.GetFileName(ofd.FileName);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading image:\n" + ex.Message,
                    "Image Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal SafeParse(TextBox txt)
        {
            if (string.IsNullOrWhiteSpace(txt.Text)) return 0;
            if (decimal.TryParse(txt.Text, out decimal result))
            {
                if (result < 0) { txt.Text = "0.00"; return 0; }
                return result;
            }
            txt.Text = "0.00";
            return 0;
        }

        private decimal ComputeIncome(TextBox rateBox, TextBox hoursBox)
        {
            return SafeParse(rateBox) * SafeParse(hoursBox);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBoxEmpNum.Text) ||
                string.IsNullOrWhiteSpace(txtBoxFname.Text) ||
                string.IsNullOrWhiteSpace(txtBoxLname.Text))
            {
                MessageBox.Show("Employee Number, First Name, and Surname are required.",
                    "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal basicPay = ComputeIncome(txtBoxRateprhr1, txtBoxHoursCutoff1);
            txtBoxIncomeperCutoff.Text = basicPay.ToString("0.00");

            decimal honorarium = ComputeIncome(txtBoxRateperhr2, txtBoxHoursCutoff2);
            txtBoxHonrPayTotal.Text = honorarium.ToString("0.00");

            decimal otherIncome = ComputeIncome(txtBoxRateperhr3, txtBoxHourscutoff3);
            txtBoxOthIncomePay.Text = otherIncome.ToString("0.00");

            decimal gross = basicPay + honorarium + otherIncome;
            txtBoxGrossIncome.Text = gross.ToString("0.00");

            decimal sss = SafeParse(txtBoxSSS);
            decimal philhealth = SafeParse(txtBoxPhilhealth);
            decimal pagibig = SafeParse(txtBoxPagibig);
            decimal tax = 0.00m;
            decimal sssLoan = SafeParse(txtBoxSSSLoan);
            decimal pagibigLoan = SafeParse(txtBoxPAGIBIGLoan);
            decimal pagibigContr = SafeParse(txtBoxPagibigContr);
            decimal facultyLoan = SafeParse(txtBoxFamSavingsLoan);
            decimal salaryLoan = SafeParse(txtBoxSalaryLoan);

            decimal others = SafeParse(txtBoxDeductions);

            decimal totalDeductions = sss + philhealth + pagibig + sssLoan +
                                      pagibigLoan + pagibigContr + facultyLoan +
                                      salaryLoan + others + tax;

            txtBoxDeductions.Text = totalDeductions.ToString("0.00");

            decimal net = gross - totalDeductions;
            if (net < 0) net = 0;
            txtBoxNetIncome.Text = net.ToString("0.00");

            lastGross = gross;
            lastDeductions = totalDeductions;
            lastNet = net;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox txt) txt.Text = "";
            }

            txtBoxGrossIncome.Text = "0.00";
            txtBoxNetIncome.Text = "0.00";
            txtBoxDeductions.Text = "0.00";
            txtBoxPictureName.Text = "";
            pictureBox1.Image = null;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtBoxIncomeperCutoff.Text = "0.00";
            txtBoxHonrPayTotal.Text = "0.00";
            txtBoxOthIncomePay.Text = "0.00";
            txtBoxGrossIncome.Text = "0.00";
            txtBoxDeductions.Text = "0.00";
            txtBoxNetIncome.Text = "0.00";
        }

        private void btnPrintPayslip_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Printing payslip...\n(This is a placeholder only.)",
                "Print Payslip", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnPayslipDetails_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                $"Employee: {txtBoxFname.Text} {txtBoxLname.Text}\n" +
                $"Gross Income: {txtBoxGrossIncome.Text}\n" +
                $"Deductions: {txtBoxDeductions.Text}\n" +
                $"Net Income: {txtBoxNetIncome.Text}",
                "Payslip Details",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}