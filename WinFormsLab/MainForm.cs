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

        private void inventoryButton_Click(object sender, EventArgs e)
        {
            using (var inventoryForm = new InventoryForm())
            {
                inventoryForm.ShowDialog(this);
            }
        }
    }
}
