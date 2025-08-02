using GeometryLib;

namespace GeometryApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine($"Square area: {Geometry.SquareArea(4)}");
            Console.WriteLine($"Rectangle area: {Geometry.RectangleArea(5, 6)}");
            Console.WriteLine($"Triangle area: {Geometry.TriangleArea(3, 7)}");
        }
    }
}
