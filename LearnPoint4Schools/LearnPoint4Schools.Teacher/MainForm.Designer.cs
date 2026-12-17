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
			pnlHeader = new Panel();
			lblClassroom = new Label();
			lblAppTitle = new Label();
			flpClassroom = new FlowLayoutPanel();
			label1 = new Label();
			pnlActions = new Panel();
			btnMessage = new Button();
			btnLock = new Button();
			btnView = new Button();
			btnDiscover = new Button();
			pnlStatus = new Panel();
			lblOnlineCount = new Label();
			lblStatus = new Label();
			pnlHeader.SuspendLayout();
			flpClassroom.SuspendLayout();
			pnlActions.SuspendLayout();
			pnlStatus.SuspendLayout();
			SuspendLayout();
			// 
			// pnlHeader
			// 
			pnlHeader.Controls.Add(lblClassroom);
			pnlHeader.Controls.Add(lblAppTitle);
			pnlHeader.Dock = DockStyle.Top;
			pnlHeader.Location = new Point(0, 0);
			pnlHeader.Name = "pnlHeader";
			pnlHeader.Size = new Size(1082, 70);
			pnlHeader.TabIndex = 4;
			// 
			// lblClassroom
			// 
			lblClassroom.AutoSize = true;
			lblClassroom.Location = new Point(741, 17);
			lblClassroom.Name = "lblClassroom";
			lblClassroom.Size = new Size(127, 20);
			lblClassroom.TabIndex = 1;
			lblClassroom.Text = "Classroom: LAB-A";
			// 
			// lblAppTitle
			// 
			lblAppTitle.AutoSize = true;
			lblAppTitle.Location = new Point(81, 17);
			lblAppTitle.Name = "lblAppTitle";
			lblAppTitle.Size = new Size(192, 20);
			lblAppTitle.TabIndex = 0;
			lblAppTitle.Text = "LearnPoint4Schools Teacher";
			// 
			// flpClassroom
			// 
			flpClassroom.Controls.Add(label1);
			flpClassroom.Location = new Point(0, 70);
			flpClassroom.Name = "flpClassroom";
			flpClassroom.Size = new Size(1082, 462);
			flpClassroom.TabIndex = 5;
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(3, 0);
			label1.Name = "label1";
			label1.Size = new Size(127, 20);
			label1.TabIndex = 0;
			label1.Text = "No computers yet";
			// 
			// pnlActions
			// 
			pnlActions.Controls.Add(btnMessage);
			pnlActions.Controls.Add(btnLock);
			pnlActions.Controls.Add(btnView);
			pnlActions.Controls.Add(btnDiscover);
			pnlActions.Dock = DockStyle.Bottom;
			pnlActions.Location = new Point(0, 531);
			pnlActions.Name = "pnlActions";
			pnlActions.Size = new Size(1082, 122);
			pnlActions.TabIndex = 1;
			// 
			// btnMessage
			// 
			btnMessage.Location = new Point(761, 22);
			btnMessage.Name = "btnMessage";
			btnMessage.Size = new Size(137, 31);
			btnMessage.TabIndex = 3;
			btnMessage.Text = "Message";
			btnMessage.UseVisualStyleBackColor = true;
			// 
			// btnLock
			// 
			btnLock.Location = new Point(557, 22);
			btnLock.Name = "btnLock";
			btnLock.Size = new Size(137, 31);
			btnLock.TabIndex = 2;
			btnLock.Text = "Lock";
			btnLock.UseVisualStyleBackColor = true;
			// 
			// btnView
			// 
			btnView.Location = new Point(353, 22);
			btnView.Name = "btnView";
			btnView.Size = new Size(137, 31);
			btnView.TabIndex = 1;
			btnView.Text = "View";
			btnView.UseVisualStyleBackColor = true;
			// 
			// btnDiscover
			// 
			btnDiscover.Location = new Point(149, 22);
			btnDiscover.Name = "btnDiscover";
			btnDiscover.Size = new Size(137, 31);
			btnDiscover.TabIndex = 0;
			btnDiscover.Text = "Discover";
			btnDiscover.UseVisualStyleBackColor = true;
			// 
			// pnlStatus
			// 
			pnlStatus.Controls.Add(lblOnlineCount);
			pnlStatus.Controls.Add(lblStatus);
			pnlStatus.Location = new Point(0, 601);
			pnlStatus.Name = "pnlStatus";
			pnlStatus.Size = new Size(1082, 47);
			pnlStatus.TabIndex = 6;
			// 
			// lblOnlineCount
			// 
			lblOnlineCount.AutoSize = true;
			lblOnlineCount.Location = new Point(965, 12);
			lblOnlineCount.Name = "lblOnlineCount";
			lblOnlineCount.Size = new Size(64, 20);
			lblOnlineCount.TabIndex = 1;
			lblOnlineCount.Text = "0 Online";
			// 
			// lblStatus
			// 
			lblStatus.AutoSize = true;
			lblStatus.Location = new Point(63, 12);
			lblStatus.Name = "lblStatus";
			lblStatus.Size = new Size(50, 20);
			lblStatus.TabIndex = 0;
			lblStatus.Text = "Ready";
			// 
			// MainForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(1082, 653);
			Controls.Add(pnlStatus);
			Controls.Add(flpClassroom);
			Controls.Add(pnlActions);
			Controls.Add(pnlHeader);
			MinimumSize = new Size(1000, 650);
			Name = "MainForm";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "LearnPoint4Schools Teacher";
			pnlHeader.ResumeLayout(false);
			pnlHeader.PerformLayout();
			flpClassroom.ResumeLayout(false);
			flpClassroom.PerformLayout();
			pnlActions.ResumeLayout(false);
			pnlStatus.ResumeLayout(false);
			pnlStatus.PerformLayout();
			ResumeLayout(false);
		}

		#endregion
		private Panel pnlHeader;
		private Label lblAppTitle;
		private Label lblClassroom;
		private FlowLayoutPanel flpClassroom;
		private Label label1;
		private Panel pnlActions;
		private Panel pnlStatus;
		private Label lblOnlineCount;
		private Label lblStatus;
		private Button button4;
		private Button button3;
		private Button button2;
		private Button btnDiscover;
		private Button btnLock;
		private Button btnView;
		private Button btnMessage;
	}
}
