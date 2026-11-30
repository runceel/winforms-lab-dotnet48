using System;
using System.Windows.Forms;

namespace WinFormsLab
{
    public partial class GreetingForm : Form
    {
        public GreetingForm()
        {
            InitializeComponent();
        }

        public string PersonName { get; set; }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            var name = (PersonName ?? string.Empty).Trim();
            greetingLabel.Text = name.Length == 0 ? "Hello!" : "Hello, " + name + "!";
        }
    }
}
