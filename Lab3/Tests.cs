using Xunit;

namespace Lab3CSharp.Tests
{
    public class Lab3Tests
    {
        [Theory]
        [InlineData(3, 4, 6.0)]
        [InlineData(5, 5, 12.5)]
        public void ATriangle_CalculateArea_ReturnsCorrectValue(int a, int b, double expected)
        {
            var triangle = new ATriangle(a, b, 1);
            Assert.Equal(expected, triangle.CalculateArea(), 2);
        }

        [Theory]
        [InlineData(3, 4, 12.0)]
        public void ATriangle_CalculatePerimeter_ReturnsCorrectValue(int a, int b, double expected)
        {
            var triangle = new ATriangle(a, b, 1);
            Assert.Equal(expected, triangle.CalculatePerimeter(), 2);
        }

        [Theory]
        [InlineData(5, 5, true)]
        [InlineData(3, 4, false)]
        public void ATriangle_IsIsosceles_ReturnsCorrectStatus(int a, int b, bool expected)
        {
            var triangle = new ATriangle(a, b, 1);
            Assert.Equal(expected, triangle.IsIsosceles());
        }

        [Fact]
        public void Hierarchy_Polymorphism_WorksCorrectly()
        {
            Detail[] items = new Detail[]
            {
                new Node("TestNode", 10.0, 5),
                new Mechanism("TestMech", 50.0, "TypeA")
            };

            Assert.IsType<Node>(items[0]);
            Assert.IsType<Mechanism>(items[1]);
            Assert.Equal(10.0, items[0].Weight);
            Assert.Equal(50.0, items[1].Weight);
        }

        [Fact]
        public void Sorting_ByWeight_ReturnsOrderedArray()
        {
            Detail[] inventory = new Detail[]
            {
                new Detail("Heavy", 100.0),
                new Detail("Light", 1.0),
                new Detail("Medium", 50.0)
            };

            var sorted = inventory.OrderBy(d => d.Weight).ToArray();

            Assert.Equal(1.0, sorted[0].Weight);
            Assert.Equal(50.0, sorted[1].Weight);
            Assert.Equal(100.0, sorted[2].Weight);
        }

        [Fact]
        public void ATriangle_ColorProperty_IsReadOnly()
        {
            var triangle = new ATriangle(3, 4, 255);
            Assert.Equal(255, triangle.Color);

            var property = typeof(ATriangle).GetProperty("Color");
            Assert.False(property.CanWrite);
        }
    }
}