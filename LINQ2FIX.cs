namespace CSharpStudy.LINQ
{
    internal class Product
    {
        // required 修飾子、完璧です！
        internal required string Name { get; init; }
        internal int Price { get; init; }

        // IComparableの実装は不要になります
    }

    internal class LINQ2
    {
        public static void Run()
        {
            List<Product> products = new List<Product>
            {
                new Product{Name = "りんご", Price = 150 },
                new Product{Name = "バナナ", Price = 100 },
                new Product{Name = "メロン", Price = 1200 },
                new Product{Name = "みかん", Price = 80 },
                new Product{Name = "スイカ", Price = 800 },
            };

            // ★ ここがポイント：Price を基準に降順ソートを指定する
            var filtered = products
                .Where(p => p.Price >= 200)
                .OrderByDescending(p => p.Price); // p.Price を渡すだけ！

            foreach (var product in filtered)
            {
                Console.WriteLine($"名前: {product.Name} , 価格: {product.Price}");
            }
        }
    }
}