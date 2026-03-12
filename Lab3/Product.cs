namespace Lab3CSharp
{
    public class Product : Detail
    {
        public double Price { get; set; }

        public Product(string name, double weight, double price) : base(name, weight)
        {
            Price = price;
        }

        public override void Show()
        {
            Console.WriteLine($"[Виріб] {Name}, Вага: {Weight} кг, Ціна: {Price}");
        }
    }
}