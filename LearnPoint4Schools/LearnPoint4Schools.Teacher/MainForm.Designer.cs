namespace LearnPoint4Schools.Teacher
{
	partial class MainForm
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
			lblTitle = new Label();
			lblSubtitle = new Label();
			btnWelcome = new Button();
			lblStatus = new Label();
			SuspendLayout();
			// 
			// lblTitle
			// 
			lblTitle.AutoSize = true;
			lblTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 161);
			lblTitle.Location = new Point(302, 38);
			lblTitle.Name = "lblTitle";
			lblTitle.Size = new Size(335, 46);
			lblTitle.TabIndex = 0;
			lblTitle.Text = "LearnPoint4Schools";
			// 
			// lblSubtitle
			// 
			lblSubtitle.AutoSize = true;
			lblSubtitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 161);
			lblSubtitle.Location = new Point(367, 94);
			lblSubtitle.Name = "lblSubtitle";
			lblSubtitle.Size = new Size(186, 31);
			lblSubtitle.TabIndex = 1;
			lblSubtitle.Text = "Teacher Console";
			// 
			// btnWelcome
			// 
			btnWelcome.BackColor = Color.Red;
			btnWelcome.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 161);
			btnWelcome.ForeColor = SystemColors.ButtonHighlight;
			btnWelcome.Location = new Point(307, 191);
			btnWelcome.Name = "btnWelcome";
			btnWelcome.Size = new Size(330, 102);
			btnWelcome.TabIndex = 2;
			btnWelcome.Text = "Ξεκινάμε!";
			btnWelcome.UseVisualStyleBackColor = false;
			btnWelcome.Click += btnWelcome_Click;
			// 
			// lblStatus
			// 
			lblStatus.AutoSize = true;
			lblStatus.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 161);
			lblStatus.Location = new Point(367, 426);
			lblStatus.Name = "lblStatus";
			lblStatus.Size = new Size(181, 25);
			lblStatus.TabIndex = 3;
			lblStatus.Text = "Κατάσταση: Έτοιμο";
			// 
			// MainForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(982, 603);
			Controls.Add(lblStatus);
			Controls.Add(btnWelcome);
			Controls.Add(lblSubtitle);
			Controls.Add(lblTitle);
			MinimumSize = new Size(1000, 650);
			Name = "MainForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "LearnPoint4Schools - Teacher Console";
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label lblTitle;
		private Label lblSubtitle;
		private Button btnWelcome;
		private Label lblStatus;
	}
}
