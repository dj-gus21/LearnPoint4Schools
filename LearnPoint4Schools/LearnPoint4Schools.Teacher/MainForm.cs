namespace LearnPoint4Schools.Teacher
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}

		private void btnWelcome_Click(object sender, EventArgs e)
		{
			lblStatus.Text="Κατάσταση: Το LearnPointSchools ξεκίνησε!";

			MessageBox.Show(
			"Καλωσήρθες στο LearnPoint4Schools!",
			"Πρώτη εκτέλεση",
			MessageBoxButtons.OK,
			MessageBoxIcon.Information);
			

		}
	}
}
