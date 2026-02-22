using laba_3;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace laba_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbOperation.Items.AddRange(new object[] { "+", "-", "*", "/" });
            cmbOperation.SelectedIndex = 0;

            rbComplex.CheckedChanged += (s, e) => UpdateHints();
            rbRational.CheckedChanged += (s, e) => UpdateHints();
            btnCalculate.Click += BtnCalculate_Click;

            rbComplex.Checked = true;
            UpdateHints();
        }

        // Натискання кнопки в полі редагування 
        private void textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextBox currentTextBox = (TextBox)sender;

            // Дозволяємо цифри
            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))
            {
                return;
            }

            // Обробка знака "мінус"
            if (e.KeyChar == '-')
            {
                // Мінус можна поставити тільки на початку (індекс 0) 
                // і тільки якщо його ще немає в полі
                if (currentTextBox.SelectionStart == 0 && !currentTextBox.Text.Contains("-"))
                {
                    return;
                }
                else
                {
                    e.Handled = true;
                    return;
                }
            }

            if (e.KeyChar == '.')
            {
                // крапку замінимо комою
                e.KeyChar = ',';
            }

            if (e.KeyChar == ',')
            {
                // Кому не можна ставити перед цифрами, якщо там уже є мінус 
                // або якщо поле порожнє
                if (currentTextBox.Text.IndexOf(',') != -1 || currentTextBox.SelectionStart == 0 ||
                   (currentTextBox.SelectionStart == 1 && currentTextBox.Text.StartsWith("-")))
                {
                    e.Handled = true;
                }
                return;
            }

            if (Char.IsControl(e.KeyChar))
            {
                if (e.KeyChar == (char)Keys.Enter)
                    btnCalculate.Focus();
                return;
            }

            // інші символи заборонені
            e.Handled = true;
        }

        private void clearBtn_Click(object sender, EventArgs e)
        {
            txtA1.Clear();
            txtA2.Clear();
            txtB1.Clear();
            txtB2.Clear();
            lblResult.Text = "";
        }

        void UpdateHints()
        {
            lblHintA.Text = rbComplex.Checked ? "дійсна частина" : "чисельник";
            lblHintB.Text = rbComplex.Checked ? "уявна частина" : "знаменник";

            txtA1.Clear(); txtA2.Clear();
            txtB1.Clear(); txtB2.Clear();
            lblResult.Text = "";
        }

        void BtnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtA1.Text == "" || txtA2.Text == "" || txtB1.Text == "" || txtB2.Text == "")
                {
                    MessageBox.Show("напиши щось");
                    return;
                }

                string operation = cmbOperation.SelectedItem.ToString();
                string resultText = "";

                if (rbComplex.Checked)
                {
                    // комплексні числа
                    double a1 = double.Parse(txtA1.Text);
                    double a2 = double.Parse(txtA2.Text);
                    double b1 = double.Parse(txtB1.Text);
                    double b2 = double.Parse(txtB2.Text);

                    Complex a = new Complex(a1, a2);
                    Complex b = new Complex(b1, b2);
                    Complex result = null;

                    // форматування чисел з дужками
                    string aStr = FormatComplex(a1, a2);
                    string bStr = FormatComplex(b1, b2);

                    switch (operation)
                    {
                        case "+":
                            result = (Complex)a.Add(b);
                            resultText = $"({aStr}) + ({bStr}) = {result}";
                            break;
                        case "-":
                            result = (Complex)a.Subtract(b);
                            resultText = $"({aStr}) - ({bStr}) = {result}";
                            break;
                        case "*":
                            result = (Complex)a.Multiply(b);
                            resultText = $"({aStr}) * ({bStr}) = {result}";
                            break;
                        case "/":
                            result = (Complex)a.Divide(b);
                            resultText = $"({aStr}) / ({bStr}) = {result}";
                            break;
                    }
                }
                else
                {
                    // раціональні дроби
                    int a1 = int.Parse(txtA1.Text);
                    int a2 = int.Parse(txtA2.Text);
                    int b1 = int.Parse(txtB1.Text);
                    int b2 = int.Parse(txtB2.Text);

                    if (a2 == 0 || b2 == 0)
                    {
                        MessageBox.Show("знаменник не може бути 0");
                        return;
                    }

                    Rational a = new Rational(a1, a2);
                    Rational b = new Rational(b1, b2);
                    Rational result = null;

                    // форматування дробів з дужками
                    string aStr = $"{a1}/{a2}";
                    string bStr = $"{b1}/{b2}";

                    switch (operation)
                    {
                        case "+":
                            result = (Rational)a.Add(b);
                            resultText = $"({aStr}) + ({bStr}) = {result}";
                            break;
                        case "-":
                            result = (Rational)a.Subtract(b);
                            resultText = $"({aStr}) - ({bStr}) = {result}";
                            break;
                        case "*":
                            result = (Rational)a.Multiply(b);
                            resultText = $"({aStr}) * ({bStr}) = {result}";
                            break;
                        case "/":
                            result = (Rational)a.Divide(b);
                            resultText = $"({aStr}) / ({bStr}) = {result}";
                            break;
                    }

                    // додаємо десяткове значення
                    double decimalValue = (double)result.Numerator / result.Denominator;
                    resultText += $" = {decimalValue:F3}";
                }

                lblResult.Text = resultText;
            }
            catch
            {
                MessageBox.Show("напиши нормальні числа");
            }
        }

        // допоміжний метод для форматування комплексних чисел
        string FormatComplex(double real, double imag)
        {
            if (imag == 0)
                return real.ToString();
            if (real == 0)
                return $"{imag}i";
            if (imag < 0)
                return $"{real}{imag}i";
            return $"{real}+{imag}i";
        }
    }
}