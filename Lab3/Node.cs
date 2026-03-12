
namespace Lab3CSharp
{
    public class Node : Detail
    {
        public int ElementCount { get; set; }

        public Node(string name, double weight, int elementCount) : base(name, weight)
        {
            ElementCount = elementCount;
        }

        public override void Show()
        {
            Console.WriteLine($"[Вузол] {Name}, Вага: {Weight} кг, Елементів: {ElementCount}");
        }
    }
}