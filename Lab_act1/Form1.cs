namespace Lab_act1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Record Saved Successfully!");
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                double basicRate;
                double basicHours;
                double honorarium;
                double otherIncome;

                double.TryParse(txtBasicRate.Text, out basicRate);
                double.TryParse(txtBasicHours.Text, out basicHours);
                double.TryParse(txtHonorariumTotal.Text, out honorarium);
                double.TryParse(txtOtherTotal.Text, out otherIncome);

                double basicTotal = basicRate * basicHours;
                txtBasicTotal.Text = basicTotal.ToString("N2");

                double grossIncome = basicTotal + honorarium + otherIncome;
                txtTotalDeductions.Text = grossIncome.ToString("N2");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error calculating values: " + ex.Message);
            }
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
        }
        private void btnNetIncome_Click(object sender, EventArgs e)
        {
            double sss, philhealth, tax;
            double sssLoan, pagibigLoan, facultyDeposit, facultyLoan, salaryLoan, otherLoan;
            double grossIncome;

            double.TryParse(txtSSS.Text, out sss);
            double.TryParse(txtPhilHealth.Text, out philhealth);
            double.TryParse(txtTax.Text, out tax);

            double.TryParse(txtSSSLoan.Text, out sssLoan);
            double.TryParse(txtPagibigLoan.Text, out pagibigLoan);
            double.TryParse(txtFacultyDeposit.Text, out facultyDeposit);
            double.TryParse(txtFacultyLoan.Text, out facultyLoan);
            double.TryParse(txtSalaryLoan.Text, out salaryLoan);
            double.TryParse(txtOtherLoan.Text, out otherLoan);

            double.TryParse(txtGrossIncome.Text, out grossIncome);

            double totalDeductions = sss + philhealth + tax +
            sssLoan + pagibigLoan + facultyDeposit +
            facultyLoan + salaryLoan + otherLoan;

            txtTotalDeductions.Text = totalDeductions.ToString("N2");

            double netIncome = grossIncome - totalDeductions;
            txtNetIncome.Text = netIncome.ToString("N2");

        }

        private void txtBasicRate_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                {
                    c.Text = "";
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
        }
            private void btnUpdate_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Record Updated Successfully!");
        }
    }
    }


