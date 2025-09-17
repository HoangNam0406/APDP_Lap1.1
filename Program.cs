namespace Lap1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Book book = new Book("C# Programing", 29.99m, 10, "Jonh Doe");
            book.SellCopy();
            book.OrderCopies(5);
            Console.WriteLine(book.ToString());
            Magazine magazine = new Magazine("Tech Monthly", 5.99m, 20, 15, 42);
            magazine.SellCopy();
            magazine.AdjustQty(10);
            magazine.RecNewIssue();
            Console.WriteLine(magazine.ToString());
        }
    }
}
