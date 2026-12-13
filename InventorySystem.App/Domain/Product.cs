using System.Xml.Linq;

namespace InventorySystem.App.Domain;

public enum ProductCategory{ General,Perishable,Electronics, Pharmaceutical }

public class Product
{
    public string Sku {get;}
    public string Name {get; private set;}
    public ProductCategory Category {get;}
    public int QuantityOnHand {get; private set;}

    public Product(string Sku,string name,ProductCategory Category,int initialQuantity = 0)
    {
        if(string.IsNullOrWhiteSpace(Sku))
            throw new ArgumentException("SKU required",nameof(Sku));
        if(string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name required",nameof(name));
        if(initialQuantity < 0)
            throw new ArgumentOutOfRangeException(nameof(initialQuantity));

        this.Sku = Sku;   
        this.Name = name; 
        this.Category = Category;
        this.QuantityOnHand = initialQuantity;
    }

    public void Received(int quantity)
    {
        if(quantity <= 0)
        throw new ArgumentOutOfRangeException(nameof(quantity),"Quantity must be positive.");

        this.QuantityOnHand += quantity;
    }

    public void Issue(int quantity)
    {
        if(quantity <= 0)
        throw new ArgumentOutOfRangeException(nameof(quantity),"Quantity must be positive.");

        if(quantity >  this.QuantityOnHand)
        throw new InvalidOperationException($"Insufficient stock for {Sku}. Available: {QuantityOnHand}, requested: {quantity}.");

       this.QuantityOnHand -= quantity;
    }

    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Name required", nameof(newName));

        this.Name = newName; 
    }

}
