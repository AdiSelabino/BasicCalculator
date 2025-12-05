using System;
using System.Windows.Forms;

namespace BasicCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double num1, num2, result = 0;
            string operation = cmbOperation.Text;

            if (!double.TryParse(txtNum1.Text, out num1) || !double.TryParse(txtNum2.Text, out num2))
            {
                MessageBox.Show("Please enter valid numbers.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            switch (operation)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "×":
                case "*":
                    result = num1 * num2;
                    break;
                case "÷":
                case "/":
                    if (num2 != 0)
                        result = num1 / num2;
                    else
                    {
                        MessageBox.Show("Cannot divide by zero.", "Math Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    break;
                default:
                    MessageBox.Show("Please select an operation.", "Operation Missing", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
            }

            lblResult.Text = "Result: " + result.ToString();
        }
    }
}
