using Microsoft.VisualStudio.TestTools.UnitTesting;
using QuadraticEquationSolver.Core;
using System;

namespace QuadraticEquationSolver.Tests
{
    [TestClass]
    public class QuadraticEquationCalculatorTests
    {
        private QuadraticEquationCalculator _calculator;

        [TestInitialize]
        public void Setup()
        {
            _calculator = new QuadraticEquationCalculator();
        }

        #region Kiểm tra phương trình bậc 2 với hai nghiệm phân biệt (Δ > 0)

        [TestMethod]
        public void SolveEquation_TwoDistinctRealSolutions_ReturnsCorrectResults()
        {
            // Arrange: x² - 5x + 6 = 0 (nghiệm: x₁ = 3, x₂ = 2)
            double a = 1, b = -5, c = 6;

            // Act
            var result = _calculator.SolveEquation(a, b, c);

            // Assert
            Assert.AreEqual(QuadraticResultType.TwoRealSolutions, result.Type);
            Assert.IsTrue(Math.Abs(result.X1.Value - 3) < 1e-10);
            Assert.IsTrue(Math.Abs(result.X2.Value - 2) < 1e-10);
            Assert.IsTrue(result.HasSolutions);
        }

        [TestMethod]
        [DataRow(1, -3, 2, 2, 1)]           // x² - 3x + 2 = 0 (nghiệm: 2, 1)
        [DataRow(1, -7, 12, 4, 3)]          // x² - 7x + 12 = 0 (nghiệm: 4, 3)
        [DataRow(2, -8, 6, 3, 1)]           // 2x² - 8x + 6 = 0 (nghiệm: 3, 1)
        [DataRow(1, 0, -4, 2, -2)]          // x² - 4 = 0 (nghiệm: 2, -2)
        public void SolveEquation_TwoDistinctSolutions_DataDriven(double a, double b, double c, 
            double expectedX1, double expectedX2)
        {
            // Act
            var result = _calculator.SolveEquation(a, b, c);

            // Assert
            Assert.AreEqual(QuadraticResultType.TwoRealSolutions, result.Type);
            
            // Sắp xếp nghiệm theo thứ tự giảm dần
            double actualX1 = Math.Max(result.X1.Value, result.X2.Value);
            double actualX2 = Math.Min(result.X1.Value, result.X2.Value);
            
            Assert.IsTrue(Math.Abs(actualX1 - Math.Max(expectedX1, expectedX2)) < 1e-10);
            Assert.IsTrue(Math.Abs(actualX2 - Math.Min(expectedX1, expectedX2)) < 1e-10);
        }

        #endregion

        #region Kiểm tra phương trình bậc 2 với nghiệm kép (Δ = 0)

        [TestMethod]
        public void SolveEquation_OneRepeatedSolution_ReturnsCorrectResult()
        {
            // Arrange: x² - 4x + 4 = 0 (nghiệm kép: x = 2)
            double a = 1, b = -4, c = 4;

            // Act
            var result = _calculator.SolveEquation(a, b, c);

            // Assert
            Assert.AreEqual(QuadraticResultType.OneRepeatedSolution, result.Type);
            Assert.IsTrue(Math.Abs(result.X1.Value - 2) < 1e-10);
            Assert.IsTrue(Math.Abs(result.X2.Value - 2) < 1e-10);
            Assert.IsTrue(result.HasSolutions);
        }

        [TestMethod]
        [DataRow(1, -6, 9, 3)]              // x² - 6x + 9 = 0 (nghiệm kép: x = 3)
        [DataRow(4, -12, 9, 1.5)]           // 4x² - 12x + 9 = 0 (nghiệm kép: x = 1.5)
        [DataRow(1, 0, 0, 0)]               // x² = 0 (nghiệm kép: x = 0)
        [DataRow(9, -6, 1, 1.0/3.0)]        // 9x² - 6x + 1 = 0 (nghiệm kép: x = 1/3)
        public void SolveEquation_OneRepeatedSolution_DataDriven(double a, double b, double c, double expected)
        {
            // Act
            var result = _calculator.SolveEquation(a, b, c);

            // Assert
            Assert.AreEqual(QuadraticResultType.OneRepeatedSolution, result.Type);
            Assert.IsTrue(Math.Abs(result.X1.Value - expected) < 1e-10);
            Assert.IsTrue(Math.Abs(result.X2.Value - expected) < 1e-10);
        }

        #endregion

        #region Kiểm tra phương trình bậc 2 không có nghiệm thực (Δ < 0)

        [TestMethod]
        public void SolveEquation_NoRealSolutions_ReturnsCorrectType()
        {
            // Arrange: x² + x + 1 = 0 (Δ = 1 - 4 = -3 < 0)
            double a = 1, b = 1, c = 1;

            // Act
            var result = _calculator.SolveEquation(a, b, c);

            // Assert
            Assert.AreEqual(QuadraticResultType.NoRealSolutions, result.Type);
            Assert.IsNull(result.X1);
            Assert.IsNull(result.X2);
            Assert.IsFalse(result.HasSolutions);
        }

        [TestMethod]
        [DataRow(1, 0, 1)]                  // x² + 1 = 0
        [DataRow(2, 1, 1)]                  // 2x² + x + 1 = 0
        [DataRow(1, -2, 5)]                 // x² - 2x + 5 = 0
        [DataRow(3, 1, 2)]                  // 3x² + x + 2 = 0
        public void SolveEquation_NoRealSolutions_DataDriven(double a, double b, double c)
        {
            // Act
            var result = _calculator.SolveEquation(a, b, c);

            // Assert
            Assert.AreEqual(QuadraticResultType.NoRealSolutions, result.Type);
            Assert.IsNull(result.X1);
            Assert.IsNull(result.X2);
            Assert.IsFalse(result.HasSolutions);
        }

        #endregion

        #region Kiểm tra trường hợp a = 0 (phương trình tuyến tính)

        [TestMethod]
        public void SolveEquation_LinearEquation_ReturnsCorrectResult()
        {
            // Arrange: 0x² + 2x + 4 = 0 => 2x + 4 = 0 => x = -2
            double a = 0, b = 2, c = 4;

            // Act
            var result = _calculator.SolveEquation(a, b, c);

            // Assert
            Assert.AreEqual(QuadraticResultType.LinearEquation, result.Type);
            Assert.IsTrue(Math.Abs(result.X1.Value - (-2)) < 1e-10);
        }

        [TestMethod]
        [DataRow(0, 3, -6, 2)]              // 3x - 6 = 0 => x = 2
        [DataRow(0, -4, 8, 2)]              // -4x + 8 = 0 => x = 2
        [DataRow(0, 5, 0, 0)]               // 5x = 0 => x = 0
        [DataRow(0, -1, 7, 7)]              // -x + 7 = 0 => x = 7
        public void SolveEquation_LinearEquation_DataDriven(double a, double b, double c, double expected)
        {
            // Act
            var result = _calculator.SolveEquation(a, b, c);

            // Assert
            Assert.AreEqual(QuadraticResultType.LinearEquation, result.Type);
            Assert.IsTrue(Math.Abs(result.X1.Value - expected) < 1e-10);
        }

        #endregion

        #region Kiểm tra trường hợp đặc biệt (a = 0, b = 0)

        [TestMethod]
        public void SolveEquation_NoSolution_ReturnsCorrectType()
        {
            // Arrange: 0x² + 0x + 5 = 0 => 5 = 0 (vô lý)
            double a = 0, b = 0, c = 5;

            // Act
            var result = _calculator.SolveEquation(a, b, c);

            // Assert
            Assert.AreEqual(QuadraticResultType.NoSolution, result.Type);
            Assert.IsNull(result.X1);
            Assert.IsNull(result.X2);
            Assert.IsFalse(result.HasSolutions);
        }

        [TestMethod]
        public void SolveEquation_InfiniteSolutions_ReturnsCorrectType()
        {
            // Arrange: 0x² + 0x + 0 = 0 => 0 = 0 (đúng với mọi x)
            double a = 0, b = 0, c = 0;

            // Act
            var result = _calculator.SolveEquation(a, b, c);

            // Assert
            Assert.AreEqual(QuadraticResultType.InfiniteSolutions, result.Type);
            Assert.IsNull(result.X1);
            Assert.IsNull(result.X2);
            Assert.IsFalse(result.HasSolutions);
        }

        #endregion

        #region Kiểm tra các phương thức tiện ích

        [TestMethod]
        [DataRow(1, -5, 6, 1)]              // Δ = 25 - 24 = 1
        [DataRow(1, -4, 4, 0)]              // Δ = 16 - 16 = 0
        [DataRow(1, 1, 1, -3)]              // Δ = 1 - 4 = -3
        [DataRow(2, -8, 6, 16)]             // Δ = 64 - 48 = 16
        public void CalculateDiscriminant_ReturnsCorrectValue(double a, double b, double c, double expected)
        {
            // Act
            var discriminant = _calculator.CalculateDiscriminant(a, b, c);

            // Assert
            Assert.IsTrue(Math.Abs(discriminant - expected) < 1e-10);
        }

        [TestMethod]
        [DataRow(1, true)]
        [DataRow(-1, true)]
        [DataRow(0.0001, true)]
        [DataRow(0, false)]
        [DataRow(1e-11, false)]
        public void IsQuadraticEquation_ReturnsCorrectValue(double a, bool expected)
        {
            // Act
            var result = _calculator.IsQuadraticEquation(a);

            // Assert
            Assert.AreEqual(expected, result);
        }

        #endregion

        #region Kiểm tra các trường hợp số âm và số thập phân

        [TestMethod]
        public void SolveEquation_NegativeCoefficients_ReturnsCorrectResults()
        {
            // Arrange: -x² + 3x + 4 = 0 => x² - 3x - 4 = 0 (nghiệm: x₁ = 4, x₂ = -1)
            double a = -1, b = 3, c = 4;

            // Act
            var result = _calculator.SolveEquation(a, b, c);

            // Assert
            Assert.AreEqual(QuadraticResultType.TwoRealSolutions, result.Type);
            
            double actualX1 = Math.Max(result.X1.Value, result.X2.Value);
            double actualX2 = Math.Min(result.X1.Value, result.X2.Value);
            
            Assert.IsTrue(Math.Abs(actualX1 - 4) < 1e-10);
            Assert.IsTrue(Math.Abs(actualX2 - (-1)) < 1e-10);
        }

        [TestMethod]
        public void SolveEquation_DecimalCoefficients_ReturnsCorrectResults()
        {
            // Arrange: 0.5x² - 1.5x + 1 = 0 => x² - 3x + 2 = 0 (nghiệm: x₁ = 2, x₂ = 1)
            double a = 0.5, b = -1.5, c = 1;

            // Act
            var result = _calculator.SolveEquation(a, b, c);

            // Assert
            Assert.AreEqual(QuadraticResultType.TwoRealSolutions, result.Type);
            
            double actualX1 = Math.Max(result.X1.Value, result.X2.Value);
            double actualX2 = Math.Min(result.X1.Value, result.X2.Value);
            
            Assert.IsTrue(Math.Abs(actualX1 - 2) < 1e-10);
            Assert.IsTrue(Math.Abs(actualX2 - 1) < 1e-10);
        }

        #endregion
    }
}
