using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace WinFormsLab
{
    public partial class InventoryForm : Form
    {
        private readonly DataSet inventory = new DataSet("Inventory");
        private readonly string databasePath;
        private ProductsRepository adapter;

        public InventoryForm() : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "WinFormsLab", "inventory.sqlite"))
        {
        }

        internal InventoryForm(string databasePath)
        {
            InitializeComponent();
            this.databasePath = databasePath;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            adapter = new ProductsRepository(databasePath);
            if (RunDatabaseAction(() =>
            {
                adapter.Initialize();
                var products = inventory.Tables.Add("Products");
                adapter.Fill(products);
                productsGrid.DataSource = products;
            }))
            {
                return;
            }

            addButton.Enabled = false;
            editButton.Enabled = false;
            deleteButton.Enabled = false;
            adjustButton.Enabled = false;
            refreshButton.Enabled = false;
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            using (var form = new ProductForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    RunDatabaseAction(() =>
                    {
                        adapter.Insert(form.ItemName);
                        RefreshProducts();
                    });
                }
            }
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            var row = SelectedProduct();
            if (row == null) return;
            var id = Convert.ToInt64(row["Id"]);
            using (var form = new ProductForm())
            {
                form.ItemName = Convert.ToString(row["Name"]);
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    RunDatabaseAction(() =>
                    {
                        if (!adapter.UpdateName(id, form.ItemName))
                            MessageBox.Show(this, "The product no longer exists.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        RefreshProducts();
                    });
                }
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            var row = SelectedProduct();
            if (row == null) return;
            var id = Convert.ToInt64(row["Id"]);
            var name = Convert.ToString(row["Name"]);
            if (MessageBox.Show(this, "Delete \"" + name + "\"?", "Inventory",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            RunDatabaseAction(() =>
            {
                if (!adapter.Delete(id))
                    MessageBox.Show(this, "The product no longer exists.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshProducts();
            });
        }

        private void adjustButton_Click(object sender, EventArgs e)
        {
            var row = SelectedProduct();
            if (row == null) return;
            var id = Convert.ToInt64(row["Id"]);
            var adjustment = decimal.ToInt32(adjustmentInput.Value);
            if (adjustment == 0)
            {
                MessageBox.Show(this, "Enter a non-zero adjustment.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            RunDatabaseAction(() =>
            {
                if (!adapter.AdjustQuantity(id, adjustment))
                    MessageBox.Show(this, "The product no longer exists, or the adjustment would put stock outside the allowed range.",
                        "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshProducts();
            });
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            RunDatabaseAction(RefreshProducts);
        }

        private DataRow SelectedProduct()
        {
            var selected = productsGrid.CurrentRow == null ? null : productsGrid.CurrentRow.DataBoundItem as DataRowView;
            if (selected != null) return selected.Row;
            MessageBox.Show(this, "Select a product first.", "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }

        private void RefreshProducts()
        {
            adapter.Fill(inventory.Tables["Products"]);
        }

        private bool RunDatabaseAction(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (SQLiteException ex)
            {
                ShowError(ex);
            }
            catch (IOException ex)
            {
                ShowError(ex);
            }
            catch (UnauthorizedAccessException ex)
            {
                ShowError(ex);
            }
            catch (DataException ex)
            {
                ShowError(ex);
            }
            return false;
        }

        private void ShowError(Exception ex)
        {
            MessageBox.Show(this, "Inventory could not be updated or loaded:\n" + ex.Message,
                "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
