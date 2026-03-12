
namespace Lab3CSharp
{
    public class Detail
    {
        public string Name { get; set; }
        public double Weight { get; set; }

        public Detail(string name, double weight)
        {
            Name = name;
            Weight = weight;
        }

        public virtual void Show()
        {
            Console.WriteLine($"[Деталь] {Name}, Вага: {Weight} кг");
        }
    }
}