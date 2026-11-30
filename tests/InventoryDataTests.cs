namespace WinFormsLab
{
    public static class InventoryDataTests
    {
        public static void Run(string databasePath)
        {
            var adapter = new ProductsRepository(databasePath);
            adapter.Initialize();
            var dataSet = new System.Data.DataSet("Inventory");
            var products = dataSet.Tables.Add("Products");
            adapter.Fill(products);
            Assert(products.Rows.Count == 0, "A new inventory should be empty.");

            adapter.Insert("Widget'; DROP TABLE Products; --");
            adapter.Fill(products);
            Assert(products.Rows.Count == 1, "The product should be inserted.");
            var id = System.Convert.ToInt64(products.Rows[0]["Id"]);
            Assert((string)products.Rows[0]["Name"] == "Widget'; DROP TABLE Products; --", "The name should be stored as data.");
            Assert(System.Convert.ToInt64(products.Rows[0]["Quantity"]) == 0, "New stock should be zero.");
            Assert(adapter.AdjustQuantity(id, 5), "Increasing stock should succeed.");
            Assert(!adapter.AdjustQuantity(id, -6), "Stock must not become negative.");
            Assert(adapter.UpdateName(id, "Updated product"), "Renaming should succeed.");

            var reopened = new ProductsRepository(databasePath);
            reopened.Initialize();
            reopened.Fill(products);
            Assert(products.Rows.Count == 1, "The product should persist.");
            Assert((string)products.Rows[0]["Name"] == "Updated product", "The name should persist.");
            Assert(System.Convert.ToInt64(products.Rows[0]["Quantity"]) == 5, "Stock should persist after a rejected adjustment.");
            Assert(!adapter.AdjustQuantity(id, int.MaxValue), "Stock must not overflow.");
            Assert(adapter.AdjustQuantity(id, -5), "Reducing stock to zero should succeed.");
            Assert(adapter.Delete(id), "Deletion should succeed.");
            Assert(!adapter.Delete(id), "Deleting a missing product should be reported.");
            Assert(!adapter.UpdateName(id, "Missing"), "Editing a missing product should be reported.");
            Assert(!adapter.AdjustQuantity(id, 1), "Adjusting a missing product should be reported.");
            reopened.Fill(products);
            Assert(products.Rows.Count == 0, "Deletion should persist.");
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition) throw new System.InvalidOperationException(message);
        }
    }
}
