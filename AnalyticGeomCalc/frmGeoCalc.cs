using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AnalyticGeomCalc
{
    public partial class GeoCalculator : Form
    {
        string selShape = "rectangle";
        string selCalculation = "area";

        public GeoCalculator()
        {
            InitializeComponent();
        }

        private void GeoCalculator_Load(object sender, EventArgs e)
        {
            rdoRectangle.Select();
            rdoArea.Select();
            rdoRectangle.Checked = true;
            rdoArea.Checked = true;

            txt1.Visible = false;
            txt2.Visible = false;
            txt3.Visible = false;
            txt4.Visible = false;
            txt5.Visible = false;
            lblAnswer.Text = "";

            picShape.ImageLocation = "..\\..\\..\\images\\rectangle.gif";
            lblEquations.Text = GetEquations();
            btnCalculate.Text = "&Рассчитать";
        }

        private void rdoShape_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoRectangle.Checked) selShape = "rectangle";
            if (rdoSquare.Checked) selShape = "square";
            if (rdoParallelogram.Checked) selShape = "parallelogram";
            if (rdoRhombus.Checked) selShape = "rhombus";
            if (rdoTriangle.Checked) selShape = "triangle";
            if (rdoTrapezoid.Checked) selShape = "trapezoid";
            if (rdoCircle.Checked) selShape = "circle";
            if (rdoPolygon.Checked) selShape = "polygon";
            picShape.ImageLocation = "..\\..\\..\\images\\" + selShape + ".gif";
            lblEquations.Text = GetEquations();
        }

        private void rdoPerimeter_CheckedChanged(object sender, EventArgs e)
        {
            selCalculation = rdoPerimeter.Text.ToLower();
        }

        private void rdoArea_CheckedChanged(object sender, EventArgs e)
        {
            selCalculation = rdoArea.Text.ToLower();
        }

        private void rdoAreaPerimeter_CheckedChanged(object sender, EventArgs e)
        {
            selCalculation = rdoAreaPerimeter.Text.ToLower();
        }

        private void rdoPercent_CheckedChanged(object sender, EventArgs e)
        {
            selCalculation = rdoPercent.Text.ToLower();
        }

        private void rdoModulus_CheckedChanged(object sender, EventArgs e)
        {
            selCalculation = rdoModulus.Text.ToLower();
        }

        private void calcBtn_Click(object sender, EventArgs e)
        {
            if (btnCalculate.Text.Equals("&Рассчитать"))
            {
                ShowBoxes();

                btnCalculate.Text = "&Ответ";
            }
            else if (btnCalculate.Text.Equals("&Ответ"))
            {
                Calculate(selShape, selCalculation);
            }
        }

        private void ShowBoxes()
        {
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            txt1.Visible = false;
            txt2.Visible = false;
            txt3.Visible = false;
            txt4.Visible = false;
            txt5.Visible = false;

            if (selCalculation != "remainder" && selCalculation != "percentage")
            {
                switch (selShape)
                {
                    case "rectangle":
                        {
                            label1.Visible = true;
                            label1.Text = "длина";
                            label2.Visible = true;
                            label2.Text = "ширина";
                            txt1.Visible = true;
                            txt2.Visible = true;
                            break;
                        }
                    case "square":
                        {
                            label1.Visible = true;
                            label1.Text = "сторона";
                            txt1.Visible = true;
                            break;
                        }
                    case "parallelogram":
                        {
                            label1.Visible = true;
                            label1.Text = "основание";
                            label2.Visible = true;
                            label2.Text = "смежная сторона";
                            label3.Visible = true;
                            label3.Text = "высота";
                            txt1.Visible = true;
                            txt2.Visible = true;
                            txt3.Visible = true;
                            break;
                        }
                    case "rhombus":
                        {
                            label1.Visible = true;
                            label1.Text = "сторона";
                            label2.Visible = true;
                            label2.Text = "высота";
                            txt1.Visible = true;
                            txt2.Visible = true;
                            break;
                        }
                    case "triangle":
                        {
                            label1.Visible = true;
                            label1.Text = "основание (сторона 1)";
                            label2.Visible = true;
                            label2.Text = "сторона 2";
                            label3.Visible = true;
                            label3.Text = "сторона 3";
                            label4.Visible = true;
                            label4.Text = "высота";
                            txt1.Visible = true;
                            txt2.Visible = true;
                            txt3.Visible = true;
                            txt4.Visible = true;
                            break;
                        }
                    case "trapezoid":
                        {
                            label1.Visible = true;
                            label1.Text = "длина верхнего основания";
                            label2.Visible = true;
                            label2.Text = "длина нижнего основания";
                            label3.Visible = true;
                            label3.Text = "боковая сторона 1";
                            label4.Visible = true;
                            label4.Text = "боковая сторона 2";
                            label5.Visible = true;
                            label5.Text = "высота";
                            txt1.Visible = true;
                            txt2.Visible = true;
                            txt3.Visible = true;
                            txt4.Visible = true;
                            txt5.Visible = true;
                            break;
                        }
                    case "circle":
                        {
                            label1.Visible = true;
                            label1.Text = "радиус";
                            txt1.Visible = true;
                            break;
                        }
                    case "polygon":
                        {
                            label1.Visible = true;
                            label1.Text = "количество сторон";
                            label2.Visible = true;
                            label2.Text = "длина одной стороны";
                            txt1.Visible = true;
                            txt2.Visible = true;
                            break;
                        }
                }
            }
            else if (selCalculation == "percentage")
            {
                label1.Visible = true;
                label1.Text = "Число";
                label2.Visible = true;
                label2.Text = "Общее число (100%)";
                txt1.Visible = true;
                txt2.Visible = true;
                lblAnswer.Text = "";
                picShape.ImageLocation = null;
            }
            else if (selCalculation == "remainder")
            {
                label1.Visible = true;
                label1.Text = "Делимое";
                label2.Visible = true;
                label2.Text = "Делитель";
                txt1.Visible = true;
                txt2.Visible = true;
                lblAnswer.Text = "";
                picShape.ImageLocation = null;
            }
        }

        private void Calculate(string shape, string calc)
        {
            try
            {
                if (calc.Equals("area"))
                {
                    lblAnswer.Text = GetArea(shape);
                }
                else if (calc.Equals("perimeter"))
                {
                    lblAnswer.Text = GetPerimeter(shape);
                }
                else if (calc.Equals("percentage"))
                {
                    lblAnswer.Text = GetPercent();
                }
                else if (calc.Equals("remainder"))
                {
                    lblAnswer.Text = GetModulus();
                }
                else
                {
                    lblAnswer.Text = GetArea(shape) + "\n" + GetPerimeter(shape);
                }
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Ошибка формата: В одно из полей, похоже, введено не число.",
                    "Ошибка!"
                    );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Произошла ошибка: \n" + ex.ToString(),
                    ex.GetType().ToString()
                    );
            }
        }

        private string GetArea(string shape)
        {
            double result = 0d;
            switch (shape)
            {
                case "rectangle":
                    {
                        double ht = double.Parse(txt1.Text);
                        double wd = double.Parse(txt2.Text);
                        double area = ht * wd;
                        result = area;
                        break;
                    }
                case "square":
                    {
                        double s = double.Parse(txt1.Text);
                        double area = s * s;
                        result = area;
                        break;
                    }
                case "parallelogram":
                    {
                        double b = double.Parse(txt1.Text);
                        double h = double.Parse(txt3.Text);
                        double area = b * h;
                        result = area;
                        break;
                    }
                case "rhombus":
                    {
                        double b = double.Parse(txt1.Text);
                        double h = double.Parse(txt2.Text);
                        double area = b * h;
                        result = area;
                        break;
                    }
                case "triangle":
                    {
                        double b = double.Parse(txt1.Text);
                        double h = double.Parse(txt4.Text);
                        double area = (b * h) / 2;
                        result = area;
                        break;
                    }
                case "trapezoid":
                    {
                        double t = double.Parse(txt1.Text);
                        double b = double.Parse(txt2.Text);
                        double h = double.Parse(txt5.Text);
                        double area = ((t + b) / 2) * h;
                        result = area;
                        break;
                    }
                case "circle":
                    {
                        double r = double.Parse(txt1.Text);
                        double area = (Math.PI * (r * r));
                        result = area;
                        break;
                    }
                case "polygon":
                    {
                        result = areaRegularPolygon();
                        break;
                    }
                default:
                    {
                        break;
                    }
            }

            return "Площадь: " + result.ToString("n4");
        }

        private string GetPerimeter(string shape)
        {
            string answer = "";
            switch (shape)
            {
                case "rectangle":
                    {
                        double ht = double.Parse(txt1.Text);
                        double wd = double.Parse(txt2.Text);
                        double perim = 2 * (ht + wd);
                        answer = "Периметр: " + perim.ToString("n4");
                        break;
                    }
                case "square":
                    {
                        double s = double.Parse(txt1.Text);
                        double perim = 4 * s;
                        answer = "Периметр: " + perim.ToString("n4");
                        break;
                    }
                case "parallelogram":
                    {
                        double b = double.Parse(txt1.Text);
                        double a = double.Parse(txt2.Text);
                        double perim = 2 * (b + a);
                        answer = "Периметр: " + perim.ToString("n4");
                        break;
                    }
                case "rhombus":
                    {
                        double b = double.Parse(txt1.Text);
                        double h = double.Parse(txt2.Text);
                        double perim = b * 4;
                        answer = "Периметр: " + perim.ToString("n4");
                        break;
                    }
                case "triangle":
                    {
                        double b = double.Parse(txt1.Text);
                        double a = double.Parse(txt2.Text);
                        double c = double.Parse(txt3.Text);
                        double perim = a + b + c;
                        answer = "Периметр: " + perim.ToString("n4");
                        break;
                    }
                case "trapezoid":
                    {
                        double t = double.Parse(txt1.Text);
                        double b = double.Parse(txt2.Text);
                        double a = double.Parse(txt3.Text);
                        double c = double.Parse(txt4.Text);
                        double perim = a + b + c + t;
                        answer = "Периметр: " + perim.ToString("n4");
                        break;
                    }
                case "circle":
                    {
                        double r = double.Parse(txt1.Text);
                        double perim = (Math.PI * (2 * r));
                        answer = "Периметр: " + perim.ToString("n4");
                        break;
                    }
                case "polygon":
                    {
                        int n = int.Parse(txt1.Text);
                        double s = double.Parse(txt2.Text);
                        double perim = n * s;
                        answer = "Периметр: " + perim.ToString("n4");
                        break;
                    }
                default:
                    {
                        break;
                    }
            }

            return answer;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            txt1.Visible = false;
            txt2.Visible = false;
            txt3.Visible = false;
            txt4.Visible = false;
            txt5.Visible = false;
            rdoRectangle.Select();
            rdoArea.Select();
            picShape.ImageLocation = "..\\..\\..\\images\\rectangle.gif";
            txt1.Text = "";
            txt2.Text = "";
            txt3.Text = "";
            txt4.Text = "";
            txt5.Text = "";
            lblAnswer.Text = "";
            btnCalculate.Text = "&Рассчитать";

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TextBoxChanged_TextChanged(object sender, EventArgs e)
        {
            TextBox whatChanged = (TextBox)sender;
            string textValue = whatChanged.Text;
            if (!(textValue == "" || ValidateInput(textValue)))
            {
                MessageBox.Show("Вы ввели недопустимое значение!", "Неверный ввод");
                whatChanged.Focus();
            }

        }

        private bool ValidateInput(string inputText)
        {
            double result;
            return double.TryParse(inputText, out result);
        }

        private string GetEquations()
        {
            Dictionary<string, string> shapeDict = new Dictionary<string, string>();
            shapeDict.Add("rectangle", ": l * w\nпериметр: 2 * (l + w)");
            shapeDict.Add("square", ": s * s\nпериметр: 4 * s");
            shapeDict.Add("parallelogram", ": b * h\nпериметр: 2 * (a + b)");
            shapeDict.Add("rhombus", ": b * h \nпериметр: 4 * b");
            shapeDict.Add("triangle", ": (b * h) / 2\nпериметр: a + b + c");
            shapeDict.Add("trapezoid", ": ((a + b) * h) / 2\nпериметр: a + b + c + d");
            shapeDict.Add("circle", ": π * r * r\nпериметр: 2 * π * r");
            shapeDict.Add("polygon", ": (n * l * l) / (4 * Math.tan(180/n)\nпериметр: s * n");

            return "Формула для " + "фигуры" + ":\n" + shapeDict[selShape];
        }

        private string GetModulus()
        {
            double operator1 = double.Parse(txt1.Text);
            double operator2 = double.Parse(txt2.Text);
            return "Остаток от деления " + operator1 + " на " + operator2 + " равен " +
                (operator1 % operator2).ToString("n4");
        }

        private string GetPercent()
        {
            double operator1 = double.Parse(txt1.Text);
            double operator2 = double.Parse(txt2.Text);
            double percent = operator1 / operator2;
            return operator1 + " составляет " + (percent).ToString("p2") + " от " + operator2;
        }

        private double areaRegularPolygon()
        {
            int numSides = int.Parse(txt1.Text);
            double lenSide = double.Parse(txt2.Text);

            double top = numSides * lenSide * lenSide;
            double bottom = 4 * Math.Tan(Math.PI / (double)numSides);
            return (top / bottom);
        }

        private bool IsInteger(string toTest)
        {
            int result;
            return int.TryParse(toTest, out result);
        }

    }
}