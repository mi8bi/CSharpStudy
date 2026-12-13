using System.Xml.Linq;

namespace CSharpStudy
{
    interface IPrintable
    {
        void Print();
    }

    class Item
    {
        internal string Name { get; init; }

        internal Item(string name)
        {
            Name = name;
        }
    }

    class Book : Item, IPrintable
    {
        internal int PageCount { get; private set; }

        internal Book(string name, int pageCount): base(name)
        {
            PageCount = pageCount;
        }

        public void Print()
        {
            Console.WriteLine($"本: {Name} (全 {PageCount} ページ)");
        }
    }

    class ExtentionProgram
    {
        //static void Main()
        //{
        //    Book book = new Book("book1", 100);
        //    book.Print();
        //}
    }
}
