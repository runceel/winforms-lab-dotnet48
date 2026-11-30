namespace WinFormsLab
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.layoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.showGreetingButton = new System.Windows.Forms.Button();
            this.inventoryButton = new System.Windows.Forms.Button();
            this.layoutPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // layoutPanel
            //
            this.layoutPanel.AutoSize = true;
            this.layoutPanel.ColumnCount = 1;
            this.layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPanel.Controls.Add(this.nameLabel, 0, 0);
            this.layoutPanel.Controls.Add(this.nameTextBox, 0, 1);
            this.layoutPanel.Controls.Add(this.showGreetingButton, 0, 2);
            this.layoutPanel.Controls.Add(this.inventoryButton, 0, 3);
            this.layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutPanel.Name = "layoutPanel";
            this.layoutPanel.Padding = new System.Windows.Forms.Padding(16);
            this.layoutPanel.RowCount = 4;
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.layoutPanel.TabIndex = 0;
            //
            // nameLabel
            //
            this.nameLabel.AutoSize = true;
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Text = "Name:";
            this.nameLabel.TabIndex = 0;
            //
            // nameTextBox
            //
            this.nameTextBox.Dock = System.Windows.Forms.DockStyle.Top;
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.TabIndex = 1;
            //
            // showGreetingButton
            //
            this.showGreetingButton.AutoSize = true;
            this.showGreetingButton.Name = "showGreetingButton";
            this.showGreetingButton.Text = "Show greeting";
            this.showGreetingButton.TabIndex = 2;
            this.showGreetingButton.UseVisualStyleBackColor = true;
            this.showGreetingButton.Click += new System.EventHandler(this.showGreetingButton_Click);
            //
            // inventoryButton
            //
            this.inventoryButton.AutoSize = true;
            this.inventoryButton.Name = "inventoryButton";
            this.inventoryButton.Text = "Open inventory";
            this.inventoryButton.TabIndex = 3;
            this.inventoryButton.UseVisualStyleBackColor = true;
            this.inventoryButton.Click += new System.EventHandler(this.inventoryButton_Click);
            //
            // MainForm
            //
            this.AcceptButton = this.showGreetingButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 200);
            this.Controls.Add(this.layoutPanel);
            this.MinimumSize = new System.Drawing.Size(300, 180);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WinForms sample";
            this.layoutPanel.ResumeLayout(false);
            this.layoutPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TableLayoutPanel layoutPanel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.Button showGreetingButton;
        private System.Windows.Forms.Button inventoryButton;
    }
}
