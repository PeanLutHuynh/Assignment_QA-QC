using System;

namespace QuadraticEquationSolver.Core
{
    /// <summary>
    /// Kết quả giải phương trình bậc 2
    /// </summary>
    public class QuadraticResult
    {
        public QuadraticResultType Type { get; set; }
        public double? X1 { get; set; }
        public double? X2 { get; set; }
        public string Message { get; set; } = string.Empty;
        
        public bool HasSolutions => Type == QuadraticResultType.TwoRealSolutions || 
                                   Type == QuadraticResultType.OneRepeatedSolution;
    }

    /// <summary>
    /// Loại kết quả của phương trình bậc 2
    /// </summary>
    public enum QuadraticResultType
    {
        NotQuadratic,           // Không phải phương trình bậc 2 (a = 0)
        TwoRealSolutions,       // Hai nghiệm thực phân biệt (Δ > 0)
        OneRepeatedSolution,    // Một nghiệm kép (Δ = 0)
        NoRealSolutions,        // Không có nghiệm thực (Δ < 0)
        LinearEquation,         // Phương trình bậc nhất (a = 0, b ≠ 0)
        NoSolution,             // Vô nghiệm (a = 0, b = 0, c ≠ 0)
        InfiniteSolutions       // Vô số nghiệm (a = 0, b = 0, c = 0)
    }
}
