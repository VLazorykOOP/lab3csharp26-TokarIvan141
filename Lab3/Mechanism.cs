
namespace Lab3CSharp
{
    public class Mechanism : Detail
    {
        public string Type { get; set; }

        public Mechanism(string name, double weight, string type) : base(name, weight)
        {
            Type = type;
        }

        public override void Show()
        {
            Console.WriteLine($"[Механізм] {Name}, Вага: {Weight} кг, Тип: {Type}");
        }
    }
}