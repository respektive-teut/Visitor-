using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Visitor
{
    public class XmlExportVisitor : IVisitor
    {
        private StringBuilder xmlContent = new StringBuilder();

        public void Visit(Circle circle)
        {
            xmlContent.AppendLine($"<Circle Radius=\"{circle.Radius}\" />");
        }

        public void Visit(Rectangle rectangle)
        {
            xmlContent.AppendLine($"<Rectangle Width=\"{rectangle.Width}\" Height=\"{rectangle.Height}\" />");
        }

        public void Visit(Triangle triangle)
        {
            xmlContent.AppendLine($"<Triangle A=\"{triangle.A}\" B=\"{triangle.B}\" C=\"{triangle.C}\" />");
        }

        public string GetXml()
        {
            return "<Shapes>\n" + xmlContent.ToString() + "</Shapes>";
        }
    }
}
