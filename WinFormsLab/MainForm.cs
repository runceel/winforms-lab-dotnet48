using System;
using System.Windows.Forms;

namespace WinFormsLab
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void showGreetingButton_Click(object sender, EventArgs e)
        {
            using (var greetingForm = new GreetingForm())
            {
                greetingForm.PersonName = nameTextBox.Text;
                greetingForm.ShowDialog(this);
            }
        }
    }
}
