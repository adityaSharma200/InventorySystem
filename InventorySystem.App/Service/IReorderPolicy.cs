using InventorySystem.App.Domain;

namespace InventorySystem.App.Service;

public interface IReorderPolicy
{
    bool AppliesTo(Product product);
    int GetReorderLevel();
}

public class PerishableReorderPolicy : IReorderPolicy
{
    bool IReorderPolicy.AppliesTo(Product p) => p.Category == ProductCategory.Perishable;

    int IReorderPolicy.GetReorderLevel() => 50;
    
}

public class ElectronicsReorderPolicy : IReorderPolicy
{
    bool IReorderPolicy.AppliesTo(Product p) => p.Category == ProductCategory.Electronics;

    int IReorderPolicy.GetReorderLevel() => 20;
    
}

public class DefaultReorderPolicy : IReorderPolicy
{
    bool IReorderPolicy.AppliesTo(Product p) => true;

    int IReorderPolicy.GetReorderLevel() => 10;
    
}