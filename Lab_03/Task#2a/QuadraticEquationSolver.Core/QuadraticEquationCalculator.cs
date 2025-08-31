using System;

namespace QuadraticEquationSolver.Core
{
    /// <summary>
    /// Class để giải phương trình bậc 2: ax² + bx + c = 0
    /// </summary>
    public class QuadraticEquationCalculator
    {
        /// <summary>
        /// Giải phương trình bậc 2: ax² + bx + c = 0
        /// </summary>
        /// <param name="a">Hệ số của x²</param>
        /// <param name="b">Hệ số của x</param>
        /// <param name="c">Hệ số tự do</param>
        /// <returns>Kết quả giải phương trình</returns>
        public QuadraticResult SolveEquation(double a, double b, double c)
        {
            var result = new QuadraticResult();

            // Trường hợp a = 0: không phải phương trình bậc 2
            if (Math.Abs(a) < 1e-10) // Sử dụng epsilon để so sánh số thực
            {
                return SolveLinearCase(b, c);
            }

            // Tính discriminant (Δ = b² - 4ac)
            double discriminant = b * b - 4 * a * c;

            if (discriminant > 0)
            {
                // Hai nghiệm thực phân biệt
                double sqrtDiscriminant = Math.Sqrt(discriminant);
                result.Type = QuadraticResultType.TwoRealSolutions;
                result.X1 = (-b + sqrtDiscriminant) / (2 * a);
                result.X2 = (-b - sqrtDiscriminant) / (2 * a);
                result.Message = $"Phương trình có hai nghiệm phân biệt: x₁ = {result.X1:F2}, x₂ = {result.X2:F2}";
            }
            else if (Math.Abs(discriminant) < 1e-10)
            {
                // Một nghiệm kép
                result.Type = QuadraticResultType.OneRepeatedSolution;
                result.X1 = -b / (2 * a);
                result.X2 = result.X1;
                result.Message = $"Phương trình có nghiệm kép: x = {result.X1:F2}";
            }
            else
            {
                // Không có nghiệm thực
                result.Type = QuadraticResultType.NoRealSolutions;
                result.Message = "Phương trình vô nghiệm trong tập số thực";
            }

            return result;
        }

        /// <summary>
        /// Xử lý trường hợp a = 0 (phương trình tuyến tính hoặc không có nghiệm)
        /// </summary>
        private QuadraticResult SolveLinearCase(double b, double c)
        {
            var result = new QuadraticResult();

            if (Math.Abs(b) < 1e-10)
            {
                if (Math.Abs(c) < 1e-10)
                {
                    // 0 = 0: vô số nghiệm
                    result.Type = QuadraticResultType.InfiniteSolutions;
                    result.Message = "Phương trình có vô số nghiệm";
                }
                else
                {
                    // c = 0 với c ≠ 0: vô nghiệm
                    result.Type = QuadraticResultType.NoSolution;
                    result.Message = "Phương trình vô nghiệm";
                }
            }
            else
            {
                // bx + c = 0: phương trình bậc nhất
                result.Type = QuadraticResultType.LinearEquation;
                result.X1 = -c / b;
                result.Message = $"Đây là phương trình bậc nhất với nghiệm x = {result.X1:F2}";
            }

            return result;
        }

        /// <summary>
        /// Tính discriminant của phương trình bậc 2
        /// </summary>
        public double CalculateDiscriminant(double a, double b, double c)
        {
            return b * b - 4 * a * c;
        }

        /// <summary>
        /// Kiểm tra xem có phải phương trình bậc 2 hay không
        /// </summary>
        public bool IsQuadraticEquation(double a)
        {
            return Math.Abs(a) >= 1e-10;
        }
    }
}
