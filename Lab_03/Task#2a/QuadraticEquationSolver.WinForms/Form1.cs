using QuadraticEquationSolver.Core;

namespace QuadraticEquationSolver.WinForms;

public partial class Form1 : Form
{
    private readonly QuadraticEquationCalculator _calculator;

    public Form1()
    {
        InitializeComponent();
        _calculator = new QuadraticEquationCalculator();
    }

    private void btnSolve_Click(object sender, EventArgs e)
    {
        try
        {
            // Kiểm tra và parse input
            if (!double.TryParse(txtA.Text, out double a))
            {
                MessageBox.Show("Vui lòng nhập hệ số a hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtA.Focus();
                return;
            }

            if (!double.TryParse(txtB.Text, out double b))
            {
                MessageBox.Show("Vui lòng nhập hệ số b hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtB.Focus();
                return;
            }

            if (!double.TryParse(txtC.Text, out double c))
            {
                MessageBox.Show("Vui lòng nhập hệ số c hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtC.Focus();
                return;
            }

            // Giải phương trình
            var result = _calculator.SolveEquation(a, b, c);

            // Hiển thị kết quả
            DisplayResult(a, b, c, result);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Đã xảy ra lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        txtA.Clear();
        txtB.Clear();
        txtC.Clear();
        txtResult.Clear();
        txtA.Focus();
    }

    private void DisplayResult(double a, double b, double c, QuadraticResult result)
    {
        var resultText = $"Phương trình: {FormatCoefficient(a, "x²")} {FormatCoefficient(b, "x", true)} {FormatConstant(c)} = 0\r\n\r\n";
        
        if (!_calculator.IsQuadraticEquation(a))
        {
            resultText += "Chú ý: Đây không phải phương trình bậc 2 (a = 0)\r\n\r\n";
        }
        else
        {
            double discriminant = _calculator.CalculateDiscriminant(a, b, c);
            resultText += $"Discriminant (Δ = b² - 4ac) = {discriminant:F2}\r\n\r\n";
        }

        resultText += result.Message;

        txtResult.Text = resultText;
    }

    private string FormatCoefficient(double coeff, string variable, bool isSecondTerm = false)
    {
        if (Math.Abs(coeff) < 1e-10)
        {
            return isSecondTerm ? "" : "0";
        }

        string sign = "";
        if (isSecondTerm)
        {
            sign = coeff > 0 ? "+ " : "- ";
            coeff = Math.Abs(coeff);
        }
        else if (coeff < 0)
        {
            sign = "-";
            coeff = Math.Abs(coeff);
        }

        if (Math.Abs(coeff - 1) < 1e-10)
        {
            return $"{sign}{variable}";
        }

        return $"{sign}{coeff:G}{variable}";
    }

    private string FormatConstant(double constant)
    {
        if (Math.Abs(constant) < 1e-10)
        {
            return "";
        }

        string sign = constant > 0 ? "+ " : "- ";
        return $"{sign}{Math.Abs(constant):G}";
    }
}
