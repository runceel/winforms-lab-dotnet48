namespace WinFormsLab
{
    partial class InventoryForm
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
            this.productsGrid = new System.Windows.Forms.DataGridView();
            this.actionsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.addButton = new System.Windows.Forms.Button();
            this.editButton = new System.Windows.Forms.Button();
            this.deleteButton = new System.Windows.Forms.Button();
            this.refreshButton = new System.Windows.Forms.Button();
            this.adjustmentLabel = new System.Windows.Forms.Label();
            this.adjustmentInput = new System.Windows.Forms.NumericUpDown();
            this.adjustButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.layoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.productsGrid)).BeginInit();
            this.actionsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.adjustmentInput)).BeginInit();
            this.SuspendLayout();
            //
            // layoutPanel
            //
            this.layoutPanel.ColumnCount = 1;
            this.layoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPanel.Controls.Add(this.productsGrid, 0, 0);
            this.layoutPanel.Controls.Add(this.actionsPanel, 0, 1);
            this.layoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutPanel.Name = "layoutPanel";
            this.layoutPanel.Padding = new System.Windows.Forms.Padding(12);
            this.layoutPanel.RowCount = 2;
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            //
            // productsGrid
            //
            this.productsGrid.AllowUserToAddRows = false;
            this.productsGrid.AllowUserToDeleteRows = false;
            this.productsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.productsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.productsGrid.MultiSelect = false;
            this.productsGrid.Name = "productsGrid";
            this.productsGrid.ReadOnly = true;
            this.productsGrid.RowHeadersVisible = false;
            this.productsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.productsGrid.TabIndex = 0;
            this.productsGrid.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.productsGrid_DataBindingComplete);
            //
            // actionsPanel
            //
            this.actionsPanel.AutoSize = true;
            this.actionsPanel.Controls.Add(this.addButton);
            this.actionsPanel.Controls.Add(this.editButton);
            this.actionsPanel.Controls.Add(this.deleteButton);
            this.actionsPanel.Controls.Add(this.refreshButton);
            this.actionsPanel.Controls.Add(this.adjustmentLabel);
            this.actionsPanel.Controls.Add(this.adjustmentInput);
            this.actionsPanel.Controls.Add(this.adjustButton);
            this.actionsPanel.Controls.Add(this.closeButton);
            this.actionsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actionsPanel.Name = "actionsPanel";
            this.actionsPanel.TabIndex = 1;
            //
            // addButton
            //
            this.addButton.AutoSize = true;
            this.addButton.Name = "addButton";
            this.addButton.TabIndex = 0;
            this.addButton.Text = "追加";
            this.addButton.UseVisualStyleBackColor = true;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            //
            // editButton
            //
            this.editButton.AutoSize = true;
            this.editButton.Name = "editButton";
            this.editButton.TabIndex = 1;
            this.editButton.Text = "編集";
            this.editButton.UseVisualStyleBackColor = true;
            this.editButton.Click += new System.EventHandler(this.editButton_Click);
            //
            // deleteButton
            //
            this.deleteButton.AutoSize = true;
            this.deleteButton.Name = "deleteButton";
            this.deleteButton.TabIndex = 2;
            this.deleteButton.Text = "削除";
            this.deleteButton.UseVisualStyleBackColor = true;
            this.deleteButton.Click += new System.EventHandler(this.deleteButton_Click);
            //
            // refreshButton
            //
            this.refreshButton.AutoSize = true;
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.TabIndex = 3;
            this.refreshButton.Text = "更新";
            this.refreshButton.UseVisualStyleBackColor = true;
            this.refreshButton.Click += new System.EventHandler(this.refreshButton_Click);
            //
            // adjustmentLabel
            //
            this.adjustmentLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.adjustmentLabel.AutoSize = true;
            this.adjustmentLabel.Name = "adjustmentLabel";
            this.adjustmentLabel.TabIndex = 4;
            this.adjustmentLabel.Text = "調整数（＋／－）：";
            //
            // adjustmentInput
            //
            this.adjustmentInput.AccessibleName = "在庫調整数";
            this.adjustmentInput.Maximum = 2147483647;
            this.adjustmentInput.Minimum = -2147483647;
            this.adjustmentInput.Name = "adjustmentInput";
            this.adjustmentInput.Size = new System.Drawing.Size(110, 20);
            this.adjustmentInput.TabIndex = 5;
            this.adjustmentInput.Value = 1;
            //
            // adjustButton
            //
            this.adjustButton.AutoSize = true;
            this.adjustButton.Name = "adjustButton";
            this.adjustButton.TabIndex = 6;
            this.adjustButton.Text = "在庫を調整";
            this.adjustButton.UseVisualStyleBackColor = true;
            this.adjustButton.Click += new System.EventHandler(this.adjustButton_Click);
            //
            // closeButton
            //
            this.closeButton.AutoSize = true;
            this.closeButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.closeButton.Name = "closeButton";
            this.closeButton.TabIndex = 7;
            this.closeButton.Text = "閉じる";
            this.closeButton.UseVisualStyleBackColor = true;
            //
            // InventoryForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.closeButton;
            this.ClientSize = new System.Drawing.Size(760, 420);
            this.Controls.Add(this.layoutPanel);
            this.MinimumSize = new System.Drawing.Size(450, 300);
            this.Name = "InventoryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "在庫管理";
            this.layoutPanel.ResumeLayout(false);
            this.layoutPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.productsGrid)).EndInit();
            this.actionsPanel.ResumeLayout(false);
            this.actionsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.adjustmentInput)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel layoutPanel;
        private System.Windows.Forms.DataGridView productsGrid;
        private System.Windows.Forms.FlowLayoutPanel actionsPanel;
        private System.Windows.Forms.Button addButton;
        private System.Windows.Forms.Button editButton;
        private System.Windows.Forms.Button deleteButton;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Label adjustmentLabel;
        private System.Windows.Forms.NumericUpDown adjustmentInput;
        private System.Windows.Forms.Button adjustButton;
        private System.Windows.Forms.Button closeButton;
    }
}
