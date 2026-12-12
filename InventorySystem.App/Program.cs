using InventorySystem.App.Domain;
using InventorySystem.App.Service;

var checker = new ReorderChecker(new IReorderPolicy[]
{
    new PerishableReorderPolicy(),
    new ElectronicsReorderPolicy(),
    new DefaultReorderPolicy()
});

var products = new List<Product>
{
    new("MILK-001", "Milk 1L", ProductCategory.Perishable, 80),
    new("LAP-014", "Laptop Charger", ProductCategory.Electronics, 25),
    new("PEN-100", "Ball Pen", ProductCategory.General, 12)
};

void PrintStatus()
{
    foreach (var p in products)
    {
        var flag = checker.NeedsReorder(p) ? "REORDER" : "OK";
        Console.WriteLine($"{p.Sku,-10} {p.Name,-16} Qty: {p.QuantityOnHand,4}  [{flag}]");
    }
    Console.WriteLine();
}

PrintStatus();

products[0].Issue(40);      // Milk 80 -> 40, ab reorder level (50) ke neeche
products[1].Received(10);    // Charger 25 -> 35
PrintStatus();

try { products[2].Issue(100); }
catch (InvalidOperationException ex) { Console.WriteLine($"Blocked: {ex.Message}"); }