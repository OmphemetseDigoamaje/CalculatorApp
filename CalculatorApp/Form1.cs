using System;
using System.Windows.Forms;

namespace CalculatorApp
{
	public partial class Form1 : Form
	{
		double firstNumber = 0;
		string operation = "";
		bool operationPressed = false;

		public Form1()
		{
			InitializeComponent();
		}

		// NUMBER BUTTONS (0-9 and .)
		private void Number_Click(object sender, EventArgs e)
		{
			Button btn = (Button)sender;

			if (textBox1.Text == "0" || operationPressed)
				textBox1.Text = btn.Text;
			else
				textBox1.Text += btn.Text;

			operationPressed = false;
		}

		// OPERATOR BUTTONS (+ - * /)
		private void Operator_Click(object sender, EventArgs e)
		{
			Button btn = (Button)sender;

			firstNumber = Convert.ToDouble(textBox1.Text);
			operation = btn.Text;
			operationPressed = true;
		}

		// EQUALS BUTTON (=)
		private void Equals_Click(object sender, EventArgs e)
		{
			double secondNumber = Convert.ToDouble(textBox1.Text);
			double result = 0;

			switch (operation)
			{
				case "+":
					result = firstNumber + secondNumber;
					break;

				case "-":
					result = firstNumber - secondNumber;
					break;

				case "*":
					result = firstNumber * secondNumber;
					break;

				case "/":
					if (secondNumber != 0)
						result = firstNumber / secondNumber;
					else
					{
						MessageBox.Show("Cannot divide by zero");
						return;
					}
					break;

				default:
					return;
			}

			textBox1.Text = result.ToString();
			operation = "";
			operationPressed = true;
		}

		// CLEAR BUTTON
		private void Clear_Click(object sender, EventArgs e)
		{
			textBox1.Text = "0";
			firstNumber = 0;
			operation = "";
			operationPressed = false;
		}
	}
}