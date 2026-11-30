using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace WinFormsLab
{
    public partial class ProductForm : Form
    {
        public ProductForm()
        {
            InitializeComponent();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ItemName
        {
            get { return nameTextBox.Text.Trim(); }
            set { nameTextBox.Text = value; }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (ItemName.Length == 0)
            {
                MessageBox.Show(this, "商品名を入力してください。", "商品", MessageBoxButtons.OK, MessageBoxIcon.Information);
                nameTextBox.Focus();
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
