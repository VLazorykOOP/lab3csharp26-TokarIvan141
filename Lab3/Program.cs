using System.Text;

namespace Lab3CSharp
{
    public class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("=== Меню (Лабораторна 3) ===");
                Console.WriteLine("1 - Завдання 1 (Трикутники)");
                Console.WriteLine("2 - Завдання 2 (Ієрархія деталей)");
                Console.WriteLine("0 - Вихід");
                Console.Write("Вибір: ");

                string choice = Console.ReadLine()!;
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        RunTask1();
                        break;
                    case "2":
                        RunTask2();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Помилка вибору.\n");
                        break;
                }
            }
        }

        private static void RunTask1()
        {
            Console.Write("Кількість трикутників: ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0) return;

            ATriangle[] triangles = new ATriangle[n];
            Random rand = new Random();

            for (int i = 0; i < n; i++)
                triangles[i] = new ATriangle(rand.Next(1, 10), rand.Next(1, 10), rand.Next(1, 255));

            int isoCount = 0;
            foreach (var t in triangles)
            {
                t.PrintSides();
                Console.WriteLine($"P: {Math.Round(t.CalculatePerimeter(), 2)}, S: {Math.Round(t.CalculateArea(), 2)}");
                if (t.IsIsosceles()) isoCount++;
            }
            Console.WriteLine($"Рівнобедрених: {isoCount}\n");
        }

        private static void RunTask2()
        {
            Detail[] inventory = new Detail[]
            {
                new Detail("Гвинт", 0.01),
                new Node("Опора", 2.5, 4),
                new Mechanism("Двигун", 45.0, "ДВЗ"),
                new Product("Автомобіль", 1200.0, 500000),
                new Detail("Шайба", 0.005)
            };

            var sorted = inventory.OrderBy(d => d.Weight).ToArray();

            foreach (var item in sorted) item.Show();
            Console.WriteLine();
        }
    }
}