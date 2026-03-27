using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Visitor
{
    public class AreaVisitor : IVisitor
    {
        private double totalArea = 0;

        public void Visit(Circle circle)
        {
            totalArea = Math.PI * circle.Radius * circle.Radius;
        }

        public void Visit(Rectangle rectangle)
        {
            totalArea = rectangle.Width * rectangle.Height;
        }

        public void Visit(Triangle triangle)
        {
            double p = (triangle.A + triangle.B + triangle.C) / 2;
            totalArea = Math.Sqrt(p * (p - triangle.A) * (p - triangle.B) * (p - triangle.C));
        }

        public double GetResult()
        {
            return totalArea;
        }
    }
}
