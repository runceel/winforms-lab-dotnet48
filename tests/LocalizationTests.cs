using System;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

public static class LocalizationTests
{
    public static void Run(Assembly application, string databasePath)
    {
        using (var main = (Form)Activator.CreateInstance(application.GetType("WinFormsLab.MainForm", true)))
        {
            Assert(main.Text == "WinForms サンプル", "Main window title");
            Assert(Find(main, "inventoryButton").Text == "在庫管理を開く", "Inventory button");
        }

        var greetingType = application.GetType("WinFormsLab.GreetingForm", true);
        using (var greeting = (Form)Activator.CreateInstance(greetingType))
        {
            greetingType.GetProperty("PersonName").SetValue(greeting, "太郎");
            greeting.Show();
            Application.DoEvents();
            Assert(Find(greeting, "greetingLabel").Text == "太郎さん、こんにちは！", "Named greeting");
            greeting.Close();
        }
        using (var greeting = (Form)Activator.CreateInstance(greetingType))
        {
            greeting.Show();
            Application.DoEvents();
            Assert(Find(greeting, "greetingLabel").Text == "こんにちは！", "Empty greeting");
            greeting.Close();
        }

        using (var product = (Form)Activator.CreateInstance(application.GetType("WinFormsLab.ProductForm", true)))
        {
            Assert(product.Text == "商品", "Product dialog title");
            Assert(Find(product, "nameLabel").Text == "商品名：", "Product name label");
            Assert(Find(product, "cancelButton").Text == "キャンセル", "Cancel button");
        }

        var ctor = application.GetType("WinFormsLab.InventoryForm", true).GetConstructor(
            BindingFlags.Instance | BindingFlags.NonPublic, null, new[] { typeof(string) }, null);
        using (var inventory = (Form)ctor.Invoke(new object[] { databasePath }))
        {
            inventory.Show();
            Application.DoEvents();
            Assert(inventory.Text == "在庫管理", "Inventory title");
            Assert(Find(inventory, "addButton").Text == "追加", "Add button");
            var grid = (DataGridView)Find(inventory, "productsGrid");
            Assert(grid.Columns["Id"].HeaderText == "商品 ID", "ID header");
            Assert(grid.Columns["Name"].HeaderText == "商品名", "Name header");
            Assert(grid.Columns["Quantity"].HeaderText == "在庫数", "Quantity header");
            inventory.Close();
        }
    }

    private static Control Find(Control parent, string name)
    {
        return parent.Controls.Find(name, true).Single();
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
