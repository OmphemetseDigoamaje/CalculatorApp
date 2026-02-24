namespace CalculatorApp
{
	partial class Form1
	{
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.TextBox textBox1;
		private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
				components.Dispose();

			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
			this.SuspendLayout();

			// 
			// tableLayoutPanel1
			// 
			this.tableLayoutPanel1.ColumnCount = 4;
			this.tableLayoutPanel1.RowCount = 6;
			this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;

			for (int i = 0; i < 4; i++)
				this.tableLayoutPanel1.ColumnStyles.Add(
					new System.Windows.Forms.ColumnStyle(
						System.Windows.Forms.SizeType.Percent, 25F));

			for (int i = 0; i < 6; i++)
				this.tableLayoutPanel1.RowStyles.Add(
					new System.Windows.Forms.RowStyle(
						System.Windows.Forms.SizeType.Percent, 16F));

			// 
			// textBox1
			// 
			this.textBox1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.textBox1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
			this.textBox1.ReadOnly = true;
			this.textBox1.Text = "0";
			this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
			this.tableLayoutPanel1.SetColumnSpan(this.textBox1, 4);
			this.tableLayoutPanel1.Controls.Add(this.textBox1, 0, 0);

			// Add Buttons
			AddButton("C", 0, 1, Clear_Click);
			AddButton("CE", 1, 1, Clear_Click);
			AddButton("%", 2, 1, null);
			AddButton("/", 3, 1, Operator_Click);

			AddButton("7", 0, 2, Number_Click);
			AddButton("8", 1, 2, Number_Click);
			AddButton("9", 2, 2, Number_Click);
			AddButton("*", 3, 2, Operator_Click);

			AddButton("4", 0, 3, Number_Click);
			AddButton("5", 1, 3, Number_Click);
			AddButton("6", 2, 3, Number_Click);
			AddButton("-", 3, 3, Operator_Click);

			AddButton("1", 0, 4, Number_Click);
			AddButton("2", 1, 4, Number_Click);
			AddButton("3", 2, 4, Number_Click);
			AddButton("+", 3, 4, Operator_Click);

			AddButton("0", 0, 5, Number_Click);
			AddButton(".", 2, 5, Number_Click);
			AddButton("=", 3, 5, Equals_Click);

			this.tableLayoutPanel1.SetColumnSpan(
				this.tableLayoutPanel1.GetControlFromPosition(0, 5), 2);

			// 
			// Form1
			// 
			this.ClientSize = new System.Drawing.Size(300, 400);
			this.Controls.Add(this.tableLayoutPanel1);
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Calculator";

			this.ResumeLayout(false);
		}

		private void AddButton(string text, int col, int row, System.EventHandler handler)
		{
			System.Windows.Forms.Button btn = new System.Windows.Forms.Button();
			btn.Text = text;
			btn.Dock = System.Windows.Forms.DockStyle.Fill;
			btn.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);

			if (handler != null)
				btn.Click += handler;

			this.tableLayoutPanel1.Controls.Add(btn, col, row);
		}
	}
}