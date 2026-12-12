using InventorySystem.App.Domain;

namespace InventorySystem.App.Service;

public class ReorderChecker
{
    private readonly IEnumerable<IReorderPolicy> _policies;

    public ReorderChecker(IEnumerable<IReorderPolicy> policies) => _policies = policies ;
    
    public bool NeedsReorder(Product product)
    {
        var policy = _policies.First(p => p.AppliesTo(product));
        return product.QuantityOnHand <= policy.GetReorderLevel();
    }

}