using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryLib
{
    public class Geometry
    {
        public static double SquareArea(double side) => side * side;
        public static double RectangleArea(double width, double height) => width * height;
        public static double TriangleArea(double tBase, double height) => 0.5 * tBase * height;
    }
}
