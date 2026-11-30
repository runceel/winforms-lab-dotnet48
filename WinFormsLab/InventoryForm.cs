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
                            MessageBox.Show(this, "商品が存在しません。", "在庫管理", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            if (MessageBox.Show(this, "「" + name + "」を削除しますか？", "在庫管理",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            RunDatabaseAction(() =>
            {
                if (!adapter.Delete(id))
                    MessageBox.Show(this, "商品が存在しません。", "在庫管理", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MessageBox.Show(this, "0 以外の調整数を入力してください。", "在庫管理", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            RunDatabaseAction(() =>
            {
                if (!adapter.AdjustQuantity(id, adjustment))
                    MessageBox.Show(this, "商品が存在しないか、調整後の在庫数が許容範囲外です。",
                        "在庫管理", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                RefreshProducts();
            });
        }

        private void refreshButton_Click(object sender, EventArgs e)
        {
            RunDatabaseAction(RefreshProducts);
        }

        private void productsGrid_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (productsGrid.Columns.Contains("Id")) productsGrid.Columns["Id"].HeaderText = "商品 ID";
            if (productsGrid.Columns.Contains("Name")) productsGrid.Columns["Name"].HeaderText = "商品名";
            if (productsGrid.Columns.Contains("Quantity")) productsGrid.Columns["Quantity"].HeaderText = "在庫数";
        }

        private DataRow SelectedProduct()
        {
            var selected = productsGrid.CurrentRow == null ? null : productsGrid.CurrentRow.DataBoundItem as DataRowView;
            if (selected != null) return selected.Row;
            MessageBox.Show(this, "商品を選択してください。", "在庫管理", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            MessageBox.Show(this, "在庫の読み込みまたは更新に失敗しました。\n" + ex.Message,
                "在庫管理", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
