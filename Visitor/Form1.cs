using System;
using System.Windows.Forms;
using System.IO;

namespace Visitor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            comboBoxShape.Items.Add("Circle");
            comboBoxShape.Items.Add("Rectangle");
            comboBoxShape.Items.Add("Triangle");
            comboBoxShape.SelectedIndex = 0;
        }

        private IShape CreateShape()
        {
            if (comboBoxShape.SelectedItem.ToString() == "Circle")
            {
                return new Circle
                {
                    Radius = double.Parse(textBox1.Text)
                };
            }

            if (comboBoxShape.SelectedItem.ToString() == "Rectangle")
            {
                return new Rectangle
                {
                    Width = double.Parse(textBox1.Text),
                    Height = double.Parse(textBox2.Text)
                };
            }

            if (comboBoxShape.SelectedItem.ToString() == "Triangle")
            {
                return new Triangle
                {
                    A = double.Parse(textBox1.Text),
                    B = double.Parse(textBox2.Text),
                    C = double.Parse(textBox3.Text)
                };
            }

            return null;
        }

        private void buttonXml_Click(object sender, EventArgs e)
        {
            IShape shape = CreateShape();

            XmlExportVisitor visitor = new XmlExportVisitor();
            shape.Accept(visitor);

            textBoxResult.Text = visitor.GetXml();
        }

        private void buttonArea_Click(object sender, EventArgs e)
        {
            IShape shape = CreateShape();

            AreaVisitor visitor = new AreaVisitor();
            shape.Accept(visitor);

            textBoxResult.Text = "Площа: " + visitor.GetResult().ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            IShape shape = CreateShape();

            XmlExportVisitor visitor = new XmlExportVisitor();
            shape.Accept(visitor);

            string xml = visitor.GetXml();

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "XML файли (*.xml)|*.xml";
            saveFileDialog.Title = "Зберегти XML файл";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(saveFileDialog.FileName, xml);
                MessageBox.Show("Файл успішно збережено!", "Успіх");
            }
        }

        private void comboBoxShape_SelectedIndexChanged(object sender, EventArgs e)
        {
            string shape = comboBoxShape.SelectedItem.ToString();

            textBox1.Visible = false;
            textBox2.Visible = false;
            textBox3.Visible = false;

            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;

            if (shape == "Circle")
            {
                label2.Text = "Радіус";
                label2.Visible = true;
                textBox1.Visible = true;
            }

            if (shape == "Rectangle")
            {
                label2.Text = "Ширина";
                label3.Text = "Висота";

                label2.Visible = true;
                label3.Visible = true;

                textBox1.Visible = true;
                textBox2.Visible = true;
            }

            if (shape == "Triangle")
            {
                label2.Text = "Сторона A";
                label3.Text = "Сторона B";
                label4.Text = "Сторона C";

                label2.Visible = true;
                label3.Visible = true;
                label4.Visible = true;

                textBox1.Visible = true;
                textBox2.Visible = true;
                textBox3.Visible = true;
            }
        }
    }
}
