
namespace Lab3CSharp
{
    public class ATriangle
    {
        protected int a;
        protected int b;
        protected int c;

        public ATriangle(int sideA, int sideB, int color)
        {
            a = sideA;
            b = sideB;
            c = color;
        }

        public void PrintSides()
        {
            Console.WriteLine($"Катет a: {a}, Катет b: {b}, Гіпотенуза: {Math.Round(CalculateHypotenuse(), 2)}");
        }

        public double CalculateHypotenuse()
        {
            return Math.Sqrt(a * a + b * b);
        }

        public double CalculatePerimeter()
        {
            return a + b + CalculateHypotenuse();
        }

        public double CalculateArea()
        {
            return 0.5 * a * b;
        }

        public bool IsIsosceles()
        {
            return a == b;
        }

        public int SideA
        {
            get => a;
            set => a = value;
        }

        public int SideB
        {
            get => b;
            set => b = value;
        }

        public int Color
        {
            get => c;
        }
    }
}