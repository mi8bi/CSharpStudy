namespace CSharpStudy.LINQ
{
    //internal class Product : IComparable<Product>
    //{
    //    internal required string Name { get; init; }
    //    internal int Price { get; init; }

    //    public int CompareTo(Product? other)
    //    {
    //        if (other == null) return 1;

    //        return other.Price.CompareTo(Price);
    //    }
    //}
    //internal class LINQ2
    //{
    //    static void Main()
    //    {
    //        List<Product> products = new List<Product>
    //        {
    //            new Product{Name = "りんご", Price = 150 },
    //            new Product{Name = "バナナ", Price = 100 },
    //            new Product{Name = "メロン", Price = 1200 },
    //            new Product{Name = "みかん", Price = 80 },
    //            new Product{Name = "スイカ", Price = 800 },
    //        };

    //        var filterd = products
    //            .Where(product => product.Price >= 200)
    //            .OrderByDescending(product => product);

    //        foreach(var product in filterd)
    //        {
    //            Console.WriteLine($"名前: {product.Name} , 価格: {product.Price}");
    //        }
    //    }
    //}
}
